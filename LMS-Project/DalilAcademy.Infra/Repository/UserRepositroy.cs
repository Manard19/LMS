using System;
using System.Collections.Generic;
using System.Text;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Repository;
using DalilAcademy.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace DalilAcademy.Infra.Repository
{
    public class UserRepositroy(AppDbContext db) : IUserRepository

    {
        public Task<Users?> GetUserByEmailAsync(string email)
        {
            db.Users.AsNoTracking();
            return db.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task<Users?> RegisterUserAsync(Users user)
        {
            db.Users.Add(user);
            await db.SaveChangesAsync();
            return user;
        }

    }
}
