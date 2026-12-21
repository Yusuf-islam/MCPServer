using ModelContextProtocol.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace MCPServer_v1
{
    [McpServerToolType]
    public static class CurrencyMCPTools
    {
        [McpServerTool, Description("Verilen döviz kuru bilgisini getirir.")]
        public static async Task<string> GetCurrencyInfo(
        [Description("Döviz kuru bilgisi alınacak para birimi.Çoklu kur bilgisini öğrenmek için iki kur bilgisinin arasına virgül koyun.(örn: USD,EUR")] string currency,
        CurrencyInfoAPI currencyInfoAPI)
        {
            if (string.IsNullOrEmpty(currency))
            {
                throw new ArgumentException("Para birimi boş bırakılamaz.", nameof(currency));
            }
            return await currencyInfoAPI.GetCurrencyInfoAsync(currency);
        }
    }
}
