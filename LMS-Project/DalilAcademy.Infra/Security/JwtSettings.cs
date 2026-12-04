using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Infra.Security
{
    public class JwtSettings
    {
        public String key { get; set; } = String.Empty;
        public String Issuer { get; set; } = String.Empty;
        public String Audience { get; set; } = String.Empty;
        public double ExpireInHours { get; set; }
    }
}
