using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Service;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace DalilAcademy.Infra.Service
{
    public class PayPalPaymentGateway : IPaymentGateway
    {
        private readonly HttpClient _httpClient;
        private readonly PayPalSettings _settings;

        public PayPalPaymentGateway(
            HttpClient httpClient,
            IOptions<PayPalSettings> options)
        {
            _httpClient = httpClient;
            _settings = options.Value;
        }

        private async Task<string> GetAccessTokenAsync()
        {
            string credentials = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(
                    $"{_settings.ClientId}:{_settings.ClientSecret}"));

            using var request = new HttpRequestMessage(
                HttpMethod.Post, "/v1/oauth2/token");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Basic", credentials);

            request.Content = new StringContent(
                "grant_type=client_credentials",
                Encoding.UTF8,
                "application/x-www-form-urlencoded");

            using var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content
                .ReadFromJsonAsync<JsonElement>();

            return result.GetProperty("access_token").GetString()!;
        }

        public async Task<(string OrderId, string ApprovalUrl)>
            CreateOrderAsync(decimal amount)
        {
            string token = await GetAccessTokenAsync();

            using var request = new HttpRequestMessage(
                HttpMethod.Post, "/v2/checkout/orders");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var orderData = new
            {
                intent = "CAPTURE",
                purchase_units = new[]
                {
                    new
                    {
                        amount = new
                        {
                            currency_code = "USD",
                            value = amount.ToString(
                                "F2", CultureInfo.InvariantCulture)
                        }
                    }
                },
                application_context = new
                {
                    return_url = _settings.ReturnUrl,
                    cancel_url = _settings.ReturnUrl
                }
            };

            request.Content = JsonContent.Create(orderData);

            using var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content
                .ReadFromJsonAsync<JsonElement>();

            string orderId = result.GetProperty("id").GetString()!;

            string approvalUrl = "";

            foreach (var link in result.GetProperty("links").EnumerateArray())
            {
                if (link.GetProperty("rel").GetString() == "approve")
                {
                    approvalUrl = link.GetProperty("href").GetString()!;
                    break;
                }
            }

            if (string.IsNullOrEmpty(approvalUrl))
            {
                throw new PaymentFailedException(
                    "PayPal did not return an approval URL.");
            }

            return (orderId, approvalUrl);
        }

        public async Task<bool> CaptureOrderAsync(string orderId)
        {
            string token = await GetAccessTokenAsync();

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"/v2/checkout/orders/{Uri.EscapeDataString(orderId)}/capture");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            request.Headers.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            request.Content = new StringContent(
                "{}",
                Encoding.UTF8,
                "application/json");

            using var response = await _httpClient.SendAsync(request);
            if ((int)response.StatusCode >= 500)
            {
                response.EnsureSuccessStatusCode();
            }
            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var body = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(body);

            return doc.RootElement.TryGetProperty("status", out var status)
                   && status.GetString() == "COMPLETED";
        }
    }
}