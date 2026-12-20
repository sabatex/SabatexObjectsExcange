using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Security.Claims;
using ObjectsExchange.Client;
using Radzen;
using Radzen.Blazor;
using Sabatex.RadzenBlazor;
using ObjectsExchange.Client.Services;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using System.Globalization;
using Sabatex.Core.RadzenBlazor;



var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthenticationStateDeserialization();
builder.Services.AddLocalization(options => { options.ResourcesPath = "Resources"; });
builder.Services.AddSabatexRadzenBlazor();
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)});

builder.Services.AddScoped<ISabatexRadzenBlazorDataAdapter, ApiAdapter>();
builder.Services.AddScoped<IApiAdapter, ApiAdapter>();
builder.Services.AddSingleton<AuthenticationStateProvider, PersistentAuthenticationStateProvider>();
builder.Services.AddScoped<IComponentStateStore, PWALocalStorageStore>();



var host = builder.Build();


await host.RunAsync();
