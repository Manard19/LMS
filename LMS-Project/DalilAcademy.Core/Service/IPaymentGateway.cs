using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Service
{
    public interface IPaymentGateway
    {
        Task<(string OrderId, string ApprovalUrl)> CreateOrderAsync(decimal amount);

        Task<bool> CaptureOrderAsync(string orderId);
    }
}