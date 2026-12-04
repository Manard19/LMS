using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.DTOs
{
    public record PaymentResponseDto(
        int PaymentId,
        string OrderId,
        decimal Amount,
        string Currency,
        string ApprovalUrl);

}