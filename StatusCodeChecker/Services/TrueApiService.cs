using StatusCodeChecker.Services.Interfaces;
using System;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using System.Text;
using System.Collections.Generic;

namespace StatusCodeChecker.Services
{
    class TrueApiService : ITrueApiService
    {
        private const string BASE_URL = "https://markirovka.crpt.ru/api/v3/true-api";
        private static readonly Dictionary<string, string> statuses = new Dictionary<string, string>() { { "EMITTED", "Эмитирован" },
            { "APPLIED", "Нанесён" },
            { "INTRODUCED", "В обороте" },
            { "WRITTEN_OFF", "Списан" },
            { "RETIRED", "Выбыл" },
            { "WITHDRAWN", "Выбыл" },
            { "DISAGGREGATION", "Расформирован" },
            { "DISAGGREGATED", "Расформирован" },
            { "APPLIED_NOT_PAID", "Не оплачен" }
        };
        public async Task<string> GetCisesStatusInfo(string code, string token)
        {
            HttpResponseMessage response;

            using (HttpClient _httpClient = new HttpClient())
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                string POSTcall =string.Format("[\"{0}\"]", code );

                StringContent stringContent = new StringContent(POSTcall, UnicodeEncoding.UTF8, "application/json");

                response = await _httpClient.PostAsync($"{BASE_URL}/cises/info", stringContent);

                if (response.IsSuccessStatusCode == false)
                    throw new ApplicationException($"Что то пошло не так при вызове API: {response.ReasonPhrase}");
                var dataAsString = await response.Content.ReadAsStringAsync();

                var forecastNode = JArray.Parse(dataAsString);

                var statusId = (string)forecastNode[0]["cisInfo"]["status"];

                
                return statuses[statusId];
            }
        }

        public async Task<string> SimpleSignIn(string uuid, string data) {
            HttpResponseMessage response;

            using (HttpClient _httpClient = new HttpClient())
            {
                string POSTcall = JsonConvert.SerializeObject(new { uuid, data});

                StringContent stringContent = new StringContent(POSTcall, UnicodeEncoding.UTF8, "application/json");

                response = await _httpClient.PostAsync($"{BASE_URL}/auth/simpleSignIn", stringContent);

                if (response.IsSuccessStatusCode == false)
                    throw new ApplicationException($"Что то пошло не так при вызове API: {response.ReasonPhrase}");
                var dataAsString = await response.Content.ReadAsStringAsync();

                var forecastNode = JObject.Parse(dataAsString);

                var token = (string)forecastNode["token"];
                return token;
            }
        }
    }
}
