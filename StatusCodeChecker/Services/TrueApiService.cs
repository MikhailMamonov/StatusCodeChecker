using StatusCodeChecker.Services.Interfaces;
using System;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using System.Text;
using System.Collections.Generic;
using StatusCodeChecker.Helpers;

namespace StatusCodeChecker.Services
{
    class TrueApiService : ITrueApiService
    {
        static HttpClient _httpClient = new HttpClient();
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

        public async Task<Tuple<string, string>> AuthKey(string url)
        {
            HttpResponseMessage response;

            response = await _httpClient.GetAsync($"{url}/auth/key");

            if (response.IsSuccessStatusCode == false)
                throw new ApplicationException($"Что то пошло не так при вызове API: {response.ReasonPhrase}");
            var dataAsString = await response.Content.ReadAsStringAsync();

            var forecastNode = JObject.Parse(dataAsString);

            var result = Tuple.Create((string)forecastNode["uuid"], (string)forecastNode["data"]); ;
            return result;
        }

        public async Task<string> SimpleSignIn(string url, string uuid, string data)
        {
            HttpResponseMessage response;

            data = Signer.GenerateAttachedSignature(data);
            string POSTcall = JsonConvert.SerializeObject(new { uuid, data });

            StringContent stringContent = new StringContent(POSTcall, UnicodeEncoding.UTF8, "application/json");

            response = await _httpClient.PostAsync($"{url}/auth/simpleSignIn", stringContent);

            if (response.IsSuccessStatusCode == false)
                throw new ApplicationException($"Что то пошло не так при вызове API: {response.ReasonPhrase}");
            var dataAsString = await response.Content.ReadAsStringAsync();

            var forecastNode = JObject.Parse(dataAsString);

            var token = (string)forecastNode["token"];
            return token;
        }

        public async Task<string> GetCisesStatusInfo(string url, string code, string token)
        {
            HttpResponseMessage response;

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string POSTcall = string.Format("[\"{0}\"]", code);

            StringContent stringContent = new StringContent(POSTcall, UnicodeEncoding.UTF8, "application/json");

            response = await _httpClient.PostAsync($"{url}/cises/info", stringContent);

            if (response.IsSuccessStatusCode == false)
                throw new ApplicationException($"Что то пошло не так при вызове API: {response.ReasonPhrase}");
            var dataAsString = await response.Content.ReadAsStringAsync();

            var forecastNode = JArray.Parse(dataAsString);

            var statusId = (string)forecastNode[0]["cisInfo"]["status"];


            return statuses[statusId];
        }
    }
}
