using System;
using System.Collections.Generic;
using System.Text;
using DalilAcademy.Core.Security;
namespace DalilAcademy.Infra.Security
{
    public class BcryptPasswordHasher : IPasswordHasher
    {
        public String Hash(String password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
        
        public bool verify(String password, String hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}
