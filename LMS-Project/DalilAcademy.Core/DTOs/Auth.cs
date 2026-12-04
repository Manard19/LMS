using System;
using System.Collections.Generic;
using System.Text;
using DalilAcademy.Core.DTOs;

namespace DalilAcademy.Core.DTOs
{
    
        public record LoginRequestDto(string Email, string Password);
        public record LoginResponseDto(string Token, DateTime ExpireAt);
        public record RegisterRequestDto(string Email, string Password);



}
