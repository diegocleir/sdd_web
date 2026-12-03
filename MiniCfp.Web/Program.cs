using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MiniCfp.Web;
using MiniCfp.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["ApiBaseUrl"];
if (string.IsNullOrWhiteSpace(apiBaseUrl))
    throw new InvalidOperationException("ApiBaseUrl não configurado em wwwroot/appsettings.json.");

// Barra final garante o mesmo resultado com ou sem ela no arquivo de configuração.
var baseAddress = new Uri(apiBaseUrl.TrimEnd('/') + "/");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = baseAddress });
builder.Services.AddScoped<CfpApiClient>();

await builder.Build().RunAsync();
