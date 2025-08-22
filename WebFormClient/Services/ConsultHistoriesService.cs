using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WebFormClient.Models;

namespace WebFormClient.Services
{
    public class ConsultHistoriesService
    {
        private HttpClient httpClient;

        public ConsultHistoriesService()
        {
            httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7095/");
        }

        public async Task<List<ConsultHistory>> GetConsultHistories()
        {
            var response = await httpClient.GetAsync("api/ConsultHistories");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ConsultHistory>>(json);
        }

        public async Task<ConsultHistory> AddConsultationAndGetBookingCode(ConsultHistoryInsert consultHistoryInsert)
        {
            try
            {
                var json = JsonConvert.SerializeObject(consultHistoryInsert);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync("api/ConsultHistories", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();

                    dynamic parsed = JsonConvert.DeserializeObject<dynamic>(responseContent);
                    var dataJson = JsonConvert.SerializeObject(parsed.data);

                    // Deserialize into your model
                    return JsonConvert.DeserializeObject<ConsultHistory>(dataJson);
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception("Failed to add consultation: " + error);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while calling the API: " + ex.Message, ex);
            }
        }



    }
}