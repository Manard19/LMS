using System;
using System.Collections.Generic;
using DalilAcademy.Core.DTOs;

namespace DalilAcademy.Core.Service
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
        Task RegisterAsync(RegisterRequestDto request);


    }
}
