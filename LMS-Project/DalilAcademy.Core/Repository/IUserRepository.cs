using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;


namespace DalilAcademy.Core.Repository
{
    public interface IUserRepository
    {
        Task<Users?> GetUserByEmailAsync(string email);
        Task<Users?>RegisterUserAsync(Users user);


    }
}
