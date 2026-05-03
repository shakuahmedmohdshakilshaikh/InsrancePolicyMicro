using Azure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace PolicyMicroService.Application.DTOs
{
    public class PremiumClient
    {
        private readonly HttpClient client;

        public PremiumClient(HttpClient client)
        {
            this.client = client;
            
        }

        public void GenerateInstallments(GeneratePremiumScheduleDTO dto)
        {
           var response =  client.PostAsJsonAsync("api/generate", dto).Result;

            if (!response.IsSuccessStatusCode)
            {
                var error = response.Content.ReadAsStringAsync().Result;
                throw new Exception("Premium generation failed: " + error);
            }
        }
    }
}
