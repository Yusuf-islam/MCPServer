//See https://developer.microsoft.com/blog/microsoft-partners-with-anthropic-to-create-official-c-sdk-for-model-context-protocol/ for more information
//See https://csharp.sdk.modelcontextprotocol.io/v2/concepts/getting-started.html for more information
using MCPServer_v1;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;


var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.Sources.Clear();

builder.Configuration
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddUserSecrets<Program>(optional:true)
    .AddEnvironmentVariables();

var baseUrl = builder.Configuration["CurrencyInfo:BaseUrl"];
var operation = builder.Configuration["CurrencyInfo:Operation"];
var xApiKey = builder.Configuration["CurrencyInfo:X-API-Key"];

if(string.IsNullOrEmpty(baseUrl) || string.IsNullOrEmpty(operation) || string.IsNullOrEmpty(xApiKey))
{
    throw new InvalidOperationException("Gerekli yapılandırma değerleri eksik.");
}

builder.Services.AddHttpClient<CurrencyInfoAPI>();
builder.Services.AddSingleton<CurrencyInfoAPI>(sp =>
{
    var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
    return new CurrencyInfoAPI(httpClientFactory, builder.Configuration);
});

builder.Logging.AddConsole(consoleLogOptions =>
{
    // Configure all logs to go to stderr
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();
await builder.Build().RunAsync();


//using System.ComponentModel;
//using System.Diagnostics;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using ModelContextProtocol.Server;

//var builder = Host.CreateApplicationBuilder(args);
//// stdout protokol için ayrılmış; loglar stderr'e gitmeli
//builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);
//builder.Services
//    .AddMcpServer()
//    .WithStdioServerTransport()
//    .WithToolsFromAssembly();
//await builder.Build().RunAsync();

//[McpServerToolType]
//public static class DevTools
//{
//    private const string AllowedRoot = @"C:\src"; // kendi kök klasörün

//    [McpServerTool, Description("Verilen çözüm klasöründe dotnet test çalıştırır.")]
//    public static async Task<string> RunTests(
//        [Description("C:\\Users\\Projects\\football-analysis")] string path)
//    {
//        var full = Path.GetFullPath(path);
//        if (!full.StartsWith(AllowedRoot, StringComparison.OrdinalIgnoreCase))
//            return "Hata: bu klasöre izin yok.";

//        var psi = new ProcessStartInfo("dotnet")
//        {
//            WorkingDirectory = full,
//            RedirectStandardOutput = true,
//            RedirectStandardError = true
//        };
//        psi.ArgumentList.Add("test");

//        using var p = Process.Start(psi)!;
//        var output = await p.StandardOutput.ReadToEndAsync();
//        await p.WaitForExitAsync();
//        return output.Length > 8000 ? output[^8000..] : output;
//    }
//}
