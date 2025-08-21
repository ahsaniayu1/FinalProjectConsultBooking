using System;
using System.Net.Http;
using Newtonsoft.Json;
using System.Threading.Tasks;
using WebFormClient.Models; // Adjust if your DTOs are in a different namespace

public class GuestService
{
    private HttpClient httpClient;

    public GuestService()
    {
        httpClient = new HttpClient();
        httpClient.BaseAddress = new Uri("https://localhost:7095/"); // Adjust port if needed
    }

    public async Task<Guest> GetGuest(int id)
    {
        try
        {
            var response = await httpClient.GetAsync($"api/Guests/{id}");
            if (response.IsSuccessStatusCode)
            {
                var guest = await response.Content.ReadAsStringAsync();
                Guest guestObj = JsonConvert.DeserializeObject<Guest>(guest);
                return guestObj;
            }
            else
            {
                throw new Exception("Error fetching guest data");
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"{ex.Message}");
        }
    }
    public async Task<Guest> AddGuest(GuestInsert guestInsert)
    {
        try
        {
            var json = JsonConvert.SerializeObject(guestInsert);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync("api/Guests", content);

            if (response.IsSuccessStatusCode)
            {
                var addedGuest = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Guest>(addedGuest);
            }
            else
            {
                throw new Exception("Failed to add guest");
            }
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while calling the API: " + ex.Message, ex);
        }
    }
}
