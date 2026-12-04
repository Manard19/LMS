using System;
using System.Collections.Generic;
using System.Text;
using DalilAcademy.Core.DTOs;

namespace DalilAcademy.Core.Service
{
    public interface ICurrencyService
    {
        Task<ConvertPriceResponseDto> ConvertPriceAsync(ConvertPriceRequestDto request);
    }
}
