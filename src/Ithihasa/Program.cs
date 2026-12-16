using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Ithihasa;
using Ithihasa.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Read explicitly (not via the reflection-based binder) so it keeps working after trimming.
var supabase = new SupabaseOptions
{
    Url = builder.Configuration["Supabase:Url"],
    PublishableKey = builder.Configuration["Supabase:PublishableKey"],
};
builder.Services.AddSingleton(supabase);
builder.Services.AddScoped<BrowserStorage>();
builder.Services.AddScoped<ContentService>();
builder.Services.AddScoped<AuthService>();
if (supabase.IsConfigured)
    builder.Services.AddScoped<IDataService, SupabaseDataService>();
else
    builder.Services.AddScoped<IDataService, LocalDataService>();

await builder.Build().RunAsync();
