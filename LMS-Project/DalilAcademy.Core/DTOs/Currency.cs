
namespace DalilAcademy.Core.DTOs
{
  
        public record ConvertPriceRequestDto(
            decimal Amount ,
            string FromCurrency,
            string ToCurrency
          );
        public record ConvertPriceResponseDto(
            decimal Amount,
            string FromCurrency,
            decimal ConvertedAmount,
            decimal ExchangeRate,
            string ToCurrency);


}
