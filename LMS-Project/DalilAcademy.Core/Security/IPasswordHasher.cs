using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Security
{
    public interface IPasswordHasher
    {
        String Hash(String password);
        bool verify(String password, String hashedPassword);
    }
}
