using Consult.ASPCoreClient.Models;
using NuGet.Common;
using System.Text.Json;

namespace Consult.ASPCoreClient.Services
{
    public class ConsultHistoryService : IConsultHistoryService
    {
        private readonly HttpClient _httpClient;
        public ConsultHistoryService(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _httpClient.BaseAddress = new Uri("https://localhost:7095/");

        }

        public async Task<ConsultHistory> CreateConsultHistoryAsync(ConsultHistoryInsert consultHistoryInsert)
        {
            try
            {
                
                var jsonContent = JsonSerializer.Serialize(consultHistoryInsert);

                var content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("api/ConsultHistories", content);

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();

                    var result = JsonSerializer.Deserialize<ConsultHistory>(data);

                    if (result == null)
                    {
                        throw new ArgumentException("Consultation creation failed, no data returned.");
                    }

                    return result;
                }
                else
                {
                    throw new HttpRequestException($"Error creating consultation: {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public async Task DeleteConsultHistoryAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/ConsultHistories/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Error deleting consultation: {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<IEnumerable<ConsultHistory>> GetAllConsultHistoriesAsync()
        {
            var response = await _httpClient.GetAsync("api/ConsultHistories");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var consultHistories = JsonSerializer.Deserialize<IEnumerable<ConsultHistory>>(data);
                return consultHistories ?? Enumerable.Empty<ConsultHistory>();
            }
            else
            {
                throw new HttpRequestException($"Error fetching dealers: {response.ReasonPhrase}");
            }
        }

        public async Task<ConsultHistory> GetConsultHistoryByBookingCodeAsync(string bookingCode)
        {
            var response = await _httpClient.GetAsync($"api/ConsultHistories/Booking/{bookingCode}");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var consultHistory = JsonSerializer.Deserialize<ConsultHistory>(data, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (consultHistory == null)
                {
                    throw new ArgumentException($"Booking code: {bookingCode} not found");
                }

                return consultHistory;
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null; // or throw if you prefer
            }
            else
            {
                throw new HttpRequestException($"Error fetching consult history by booking code: {response.ReasonPhrase}");
            }
        }


        public async Task<ConsultHistory> GetConsultHistoryByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/ConsultHistories/{id}");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var consultHistory = JsonSerializer.Deserialize<ConsultHistory>(data);
                if (consultHistory == null)
                {
                    throw new ArgumentException($"Dealer id: {id} not found");
                }
                return consultHistory;
            }
            else
            {
                throw new HttpRequestException($"Error fetching dealer: {response.ReasonPhrase}");
            }
        }

        public async Task<ConsultHistory> UpdateConsultHistoryAsync(int id, string notes, string status)
        {
            try
            {
                var consultHistoryUpdate = new ConsultHistoryUpdateStatusNotesDTO
                {
                    Notes = notes,
                    Status = status
                };
                var jsonContent = JsonSerializer.Serialize(consultHistoryUpdate);
                var content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"api/ConsultHistories/{id}/status-notes", content);
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<ConsultHistory>(data);
                    if (result == null)
                    {
                        throw new ArgumentException("Consultation update failed, no data returned.");
                    }
                    return result;
                }
                else
                {
                    throw new HttpRequestException($"Error updating consultation: {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
