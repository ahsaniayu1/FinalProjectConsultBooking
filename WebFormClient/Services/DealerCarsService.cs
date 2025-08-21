using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WebFormClient.Models;

namespace WebFormClient.Services
{
    public class DealerCarsService
    {
        private readonly HttpClient httpClient;
        public DealerCarsService(HttpClient client)
        {
            httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7095/");

        }

        public async Task<List<DealerCar>> GetCarsByDealerId(int dealerId)
        {
            var response = await httpClient.GetAsync($"api/DealerCars/dealer/{dealerId}");
            if (!response.IsSuccessStatusCode)
                return new List<DealerCar>();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<DealerCar>>(json);
        }

    
    }
}