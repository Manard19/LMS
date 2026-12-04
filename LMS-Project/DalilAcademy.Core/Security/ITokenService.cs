using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Security
{
    public interface ITokenService
    {
        (String Token, DateTime ExpireAt) GenerateToken(Users User);


    }
}
