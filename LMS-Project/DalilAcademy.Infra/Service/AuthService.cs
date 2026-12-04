using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Security;
using DalilAcademy.Core.Service;
using DalilAcademy.Infra.Security;
using System;
using System.Collections.Generic;
using System.Text;
namespace DalilAcademy.Infra.Service
{
    public  class AuthService(IUserRepository userRepository, ITokenService tokenService , IPasswordHasher passwordHasher
        ) : IAuthService
    {
        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
        {
           var user = await userRepository.GetUserByEmailAsync(request.Email);
            if (user == null)
            {
                throw new Exception("Invalid email or password.");
            }
            var isPasswordValid = passwordHasher.verify(request.Password, user.Password);
            if (!isPasswordValid)
            {
                throw new Exception("Invalid email or password.");
            }
            var (token, expireAt) = tokenService.GenerateToken(user);
            return new LoginResponseDto(token, expireAt);
        }
        public async Task RegisterAsync(RegisterRequestDto request)
        {
            var existingUser = await userRepository.GetUserByEmailAsync(request.Email);
            if (existingUser != null)
            {
                throw new ConflictException("Email already exists.");
            }
            var hashedPassword = passwordHasher.Hash(request.Password);
            var user = new Users
            {
                Email = request.Email,
                Password = passwordHasher.Hash(request.Password),
                Role = Roles.Student
            };

            await userRepository.RegisterUserAsync(user);
        }
    }
}
