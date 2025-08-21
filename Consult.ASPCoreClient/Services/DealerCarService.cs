using Consult.ASPCoreClient.Models;
using System.Net.Http;
using System.Text.Json;

namespace Consult.ASPCoreClient.Services
{
    public class DealerCarService : IDealerCarService
    {
        private readonly HttpClient _httpClient;

        public DealerCarService(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _httpClient.BaseAddress = new Uri("https://localhost:7095/"); // Update as needed
        }

        public async Task<IEnumerable<DealerCar>> GetAllDealerCarsAsync()
        {
            var response = await _httpClient.GetAsync("api/DealerCars"); // Replace with your actual API endpoint

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var dealerCars = JsonSerializer.Deserialize<IEnumerable<DealerCar>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return dealerCars ?? Enumerable.Empty<DealerCar>();
            }

            throw new HttpRequestException($"Failed to fetch dealer cars: {response.ReasonPhrase}");
        }
    }
}
