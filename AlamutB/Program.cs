using AlamutB.Components;
using AlamutB.Service;
using AlamutB.Services2Backend;
using AlamutS.Models;
using MudBlazor.Services;
using PSC.Blazor.Components.BrowserDetect;
using QuestPDF.Drawing;

// Register Persian font here at startup (needed by QuestPDF to generate pdfs with Fa fonts)
var fontResourceName = "AlamutB.Resources.Fonts.Vazirmatn-Regular.ttf";
FontManager.RegisterFontFromEmbeddedResource (fontResourceName);

var builder = WebApplication.CreateBuilder (args);
// Add services to the container.
builder.Services.AddRazorComponents ().AddInteractiveServerComponents ();
builder.Services.AddScoped<AppState> ();
builder.Services.AddScoped<BrowserDetect> ();
builder.Services.AddMudServices ();
//add backend services
builder.Services.AddScoped<BeIService, BeService> ();
// Configure HttpClient with base address from configuration or environment
builder.Services.AddHttpClient<FeService> (client =>
{
    //var baseAddress = builder.Configuration["BaseAddress"] ?? "http://localhost:5232"; //local server on Linux (http ONLY)
    var baseAddress = builder.Configuration ["BaseAddress"] ?? "https://localhost:7139";  //local server on windows
    //var baseAddress = builder.Configuration ["BaseAddress"] ?? "https://v.msht.ir";     //remote server: [v].msht.ir
    client.BaseAddress = new Uri (baseAddress);
    client.Timeout = TimeSpan.FromSeconds (120);
});
builder.Services.AddServerSideBlazor ();
builder.Services.AddControllers ();
var app = builder.Build ();
if (!app.Environment.IsDevelopment ())
    {
    app.UseExceptionHandler ("/Error", createScopeForErrors: true);
    app.UseHsts ();
    }

// app.UseHttpsRedirection();
app.UseStaticFiles ();
app.UseAntiforgery ();
app.MapRazorComponents<App> ().AddInteractiveServerRenderMode ();
app.MapControllers ();
app.Run ();
