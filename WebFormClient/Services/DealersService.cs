using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WebFormClient.Models;

namespace WebFormClient.Services
{
    public class DealersService
    {
        private HttpClient httpClient;
        public DealersService(HttpClient client)
        {
            httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7095/"); // Adjust the base address as needed
        }

        public string GetFullUrl(string endpoint)
        {
            return httpClient.BaseAddress + endpoint;
        }
        public async Task<List<Dealer>> GetDealers()
        {
            var response = await httpClient.GetAsync("api/Dealers");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Dealer>>(json);
        }

        public async Task<List<DealerCar>> GetDealerCars()
        {
            var response = await httpClient.GetAsync("api/DealerCars");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<DealerCar>>(json);
        }
    }
}