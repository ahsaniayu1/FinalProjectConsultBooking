using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WebFormClient.Models;


namespace WebFormClient.Services
{
    public class CarsService
    {
        private HttpClient httpClient;
        public CarsService(HttpClient client)
        {
            httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7095/"); // Adjust the base address as needed
        }

        public async Task<List<Car>> GetCars()
        {
            var response = await httpClient.GetAsync("api/Car");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Car>>(json);
        }

        public async Task<Car> GetCarById(int id)
        {
            var response = await httpClient.GetAsync($"api/Car/{id}");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Car>(json);
        }
    }
}