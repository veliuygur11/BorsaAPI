using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Borsa
{
    public class Apiservice
    {
        private readonly HttpClient _httpClient;

        public Apiservice(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://2gxcm9km-7179.euw.devtunnels.ms/"); // Base URL of your API
        }
    }
}
