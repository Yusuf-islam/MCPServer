# MCPServer-v1

.NET ile yazılmış, **döviz kuru bilgisi** sağlayan basit bir [Model Context Protocol (MCP)](https://modelcontextprotocol.io) sunucusudur. Claude Desktop, Claude Code gibi MCP destekleyen istemciler bu sunucuya bağlanarak güncel döviz kurlarını sorgulayabilir.

Sunucu **stdio** taşıması üzerinden çalışır ve kur verilerini [apimarket.com.tr](https://apimarket.com.tr) API'sinden alır.

## Özellikler

- MCP stdio sunucusu (resmi C# MCP SDK ile)
- Tek bir araç (tool) ile bir veya birden fazla para biriminin kurunu sorgulama
- Yapılandırma `appsettings.json`, kullanıcı gizli anahtarları (user secrets) veya ortam değişkenleri üzerinden
- Loglar `stderr`'e yazılır, böylece `stdout` MCP protokol trafiği için temiz kalır

## Sunulan Araçlar

| Araç | Açıklama | Parametre |
|------|----------|-----------|
| `GetCurrencyInfo` (MCP'de `get_currency_info`) | Verilen döviz kuru bilgisini getirir. | `currency` (string, zorunlu): Para birimi kodu. Birden fazla kur için virgülle ayırın, örn. `USD,EUR` |

Araç, `currency` boş bırakılırsa hata döndürür. Yanıt, API'den gelen ham JSON metnidir.

## Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (`net10.0` hedeflenmiştir)
- [apimarket.com.tr](https://apimarket.com.tr) üzerinden alınmış bir API anahtarı

## Kurulum

```bash
git clone https://github.com/Yusuf-islam/MCPServer.git
cd MCPServer/MCPServer-v1
dotnet restore
dotnet build
```

## Yapılandırma

Sunucu başlarken aşağıdaki üç değerin **tamamının** tanımlı olmasını bekler. Eksik olursa `Gerekli yapılandırma değerleri eksik.` hatasıyla kapanır.

| Anahtar | Açıklama | Örnek |
|---------|----------|-------|
| `CurrencyInfo:BaseUrl` | API taban adresi | `https://apimarket.com.tr/api/v1/` |
| `CurrencyInfo:Operation` | Çağrılacak uç nokta | `doviz` |
| `CurrencyInfo:X-API-Key` | API anahtarınız | `<API_ANAHTARINIZ>` |

Yapılandırma kaynakları şu sırayla okunur (sonraki kaynak öncekini ezer):

1. `appsettings.json`
2. User secrets
3. Ortam değişkenleri

### `appsettings.json` örneği

```json
{
  "CurrencyInfo": {
    "BaseUrl": "https://apimarket.com.tr/api/v1/",
    "Operation": "doviz",
    "X-API-Key": "<API_ANAHTARINIZ>"
  }
}
```

> ⚠️ **API anahtarınızı asla repoya commit etmeyin.** Gerçek anahtarı `appsettings.json` içine yazmak yerine user secrets veya ortam değişkeni kullanın.

### API anahtarını ortam değişkeniyle verme

İç içe anahtarlarda `:` yerine `__` (çift alt çizgi) kullanılır:

```bash
# Linux / macOS
export CurrencyInfo__X-API-Key="<API_ANAHTARINIZ>"

# Windows (PowerShell)
$env:CurrencyInfo__X-API-Key = "<API_ANAHTARINIZ>"
```

## Çalıştırma

```bash
dotnet run
```

Sunucu stdio üzerinden MCP istemcisinden gelen mesajları bekler. Doğrudan terminalde çalıştırıldığında çıktı vermesi beklenmez; bir MCP istemcisine bağlayarak kullanın.

## MCP İstemcilerine Ekleme

### Claude Desktop

`claude_desktop_config.json` dosyasına ekleyin:

```json
{
  "mcpServers": {
    "currency": {
      "command": "dotnet",
      "args": ["run", "--project", "C:\\yol\\MCPServer\\MCPServer-v1"],
      "env": {
        "CurrencyInfo__X-API-Key": "<API_ANAHTARINIZ>"
      }
    }
  }
}
```

Hızlı başlangıç için önce `dotnet publish -c Release` ile yayınlayıp `command` olarak derlenmiş çıktıyı göstermeniz de mümkündür.

### Claude Code

```bash
claude mcp add currency -e "CurrencyInfo__X-API-Key=<API_ANAHTARINIZ>" -- dotnet run --project /yol/MCPServer/MCPServer-v1
```

## Örnek Kullanım

Sunucu bağlandıktan sonra istemcide şu tür sorular sorabilirsiniz:

- "Dolar kuru şu an kaç?"
- "USD ve EUR kurlarını getir."

## Proje Yapısı

```
MCPServer-v1/
├── Program.cs               # Host, yapılandırma, DI ve MCP sunucusu kurulumu
├── CurrencyMCPTools.cs      # MCP araç tanımı (GetCurrencyInfo)
├── CurrencyInfoAPI.cs       # apimarket.com.tr API istemcisi
├── BaseServiceExecuter.cs   # API istemcileri için ortak taban sınıf
├── appsettings.json         # Yapılandırma
└── MCPServer-v1.csproj      # Proje dosyası
```

## Nasıl Çalışır?

1. `Program.cs` yapılandırmayı okur ve doğrular, `CurrencyInfoAPI` servisini DI'a kaydeder.
2. `AddMcpServer().WithStdioServerTransport().WithToolsFromAssembly()` ile sunucu stdio üzerinden başlatılır ve `[McpServerToolType]` ile işaretli sınıflardaki araçlar otomatik kaydedilir.
3. İstemci `GetCurrencyInfo` aracını çağırdığında `CurrencyInfoAPI`, `X-API-Key` başlığıyla şu adrese GET isteği gönderir:

   ```
   {BaseUrl}{Operation}?symbols={currency}
   ```
4. API'den dönen yanıt istemciye metin olarak iletilir.

## Yeni Araç Ekleme

1. Yeni bir statik sınıf oluşturup `[McpServerToolType]` ile işaretleyin.
2. Metotlarına `[McpServerTool]` ve `[Description("...")]` ekleyin.
3. Gerekirse servisleri `Program.cs` içinde DI'a kaydedin; araç metotlarına parametre olarak enjekte edebilirsiniz.

`WithToolsFromAssembly()` yeni araçları otomatik bulur.

## Kullanılan Teknolojiler

- .NET 10
- [ModelContextProtocol C# SDK](https://github.com/modelcontextprotocol/csharp-sdk)
- Microsoft.Extensions.Hosting / DependencyInjection / Logging

## Lisans

Bu bölümü projenizin lisansına göre doldurun (ör. MIT).
