using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace MCPServer_v1
{
    public class CurrencyInfoAPI : BaseServiceExecuter
    {

        public CurrencyInfoAPI(IHttpClientFactory httpClientFactory, IConfiguration configuration) : base()
        {
            this.IHttpClientFactory = httpClientFactory;
            this.BaseUrl = configuration["CurrencyInfo:BaseUrl"];
            this.Operation = configuration["CurrencyInfo:Operation"];
            this.XAPIKey = configuration["CurrencyInfo:X-API-Key"];
        }

        public async Task<string> GetCurrencyInfoAsync(string currency)
        {
            using (var httpClient = this.IHttpClientFactory.CreateClient())
            {
                httpClient.DefaultRequestHeaders.Add("X-API-Key", this.XAPIKey);
                var requestUri = $"{this.BaseUrl}{this.Operation}";
                var requestUriWithCurrency = string.IsNullOrEmpty(currency) ? requestUri : $"{requestUri}?symbols={currency}";
                var response = await httpClient.GetAsync(requestUriWithCurrency);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
        }
    }
}
