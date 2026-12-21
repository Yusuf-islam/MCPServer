using System.ComponentModel;
using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

var builder = Host.CreateApplicationBuilder(args);
// stdout protokol için ayrılmış; loglar stderr'e gitmeli
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();
await builder.Build().RunAsync();

[McpServerToolType]
public static class DevTools
{
    private const string AllowedRoot = @"C:\src"; // kendi kök klasörün

    [McpServerTool, Description("Verilen çözüm klasöründe dotnet test çalıştırır.")]
    public static async Task<string> RunTests(
        [Description("Çözüm/proje klasörünün tam yolu")] string path)
    {
        var full = Path.GetFullPath(path);
        if (!full.StartsWith(AllowedRoot, StringComparison.OrdinalIgnoreCase))
            return "Hata: bu klasöre izin yok.";

        var psi = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = full,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        psi.ArgumentList.Add("test");

        using var p = Process.Start(psi)!;
        var output = await p.StandardOutput.ReadToEndAsync();
        await p.WaitForExitAsync();
        return output.Length > 8000 ? output[^8000..] : output;
    }
}

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.

//builder.Services.AddControllers();
//// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

//app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

//app.Run();