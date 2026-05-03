using System.Net.Http.Json;

namespace PolicyMicroService.Application.DTOs
{
    public class CustomerClient
    {
        private readonly HttpClient client;

        public CustomerClient(HttpClient client)
        {
            this.client = client;
        }

        //public async Task<CustomerDTO?> GetByIdAsync(int id)
        //{
        //    var result =  await client.GetFromJsonAsync<CustomerDTO>($"/api/v1/customer/{id}");

        //    return result;
        //}

        public async Task<CustomerDTO?> GetByIdAsync(int id)
        {
            var res = await client.GetFromJsonAsync<ApiResponse<CustomerDTO>>(
                $"api/v1/customer/{id}");

            return res?.Data;
        }
}
}