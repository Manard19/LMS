using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Entities
{

    public class PayPalSettings
    {
        public string BaseUrl { get; set; }
        public string ReturnUrl { get; set; }
        public decimal JodToUsdRate { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
    }

}
