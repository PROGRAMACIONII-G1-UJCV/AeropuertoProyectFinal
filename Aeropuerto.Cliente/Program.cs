
using Aeropuerto.Cliente;
using Aeropuerto.Cliente.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using CurrieTechnologies.Razor.SweetAlert2;


var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5009/") });

builder.Services.AddScoped<IAeropuertoService, AeropuertoService>();
builder.Services.AddScoped<IPasajeroService, PasajeroService>();
builder.Services.AddScoped<IAerolineaService, AerolineaService>();
builder.Services.AddScoped<IEmpleadoService, EmpleadoService>();
builder.Services.AddScoped<IAvionService, AvionService>();
builder.Services.AddScoped<IBoletoService, BoletoService>();
builder.Services.AddScoped<IVueloService, VueloService>();


builder.Services.AddSweetAlert2();


await builder.Build().RunAsync();
