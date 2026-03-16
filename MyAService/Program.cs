using Consul.AspNetCore;
using ConsulDemo;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


var serviceCheck = builder.Configuration
                          .GetRequiredSection("ServiceCheck")
                          .Get<ServiceCheckConfiguration>()!;

// Add services to the container.
builder.Services.AddConsul();
builder.Services.AddConsulService(configuration =>
                                  {
                                      configuration.ServiceAddress = new Uri(builder.Configuration["urls"]!);
                                  }, serviceCheck);

builder.Services.AddHealthChecks();
builder.Services.AddConsulClient();
builder.Services.AddEndpointsApiExplorer();



// builder.Services.AddHttpClient(nameof(MyBServiceClient), client =>
//                                                          {
//                                                              client.Timeout = TimeSpan.FromSeconds(1);
//                                                          });
//
// builder.Services.AddSingleton<MyBServiceClient>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseHealthChecks(serviceCheck.Path);

var summaries = new[] { "Freezing","Bracing","Chilly","Cool","Mild","Warm","Balmy","Hot","Sweltering","Scorching" };

app.MapGet("/weatherforecast",() =>
                              {
                                  var forecast = Enumerable.Range(1,5)
                                                           .Select(index =>
                                                                       new WeatherForecast
                                                                           (
                                                                            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                                                                            Random.Shared.Next(-20,55),
                                                                            summaries[Random.Shared.Next(summaries.Length)]
                                                                           )
                                                                  )
                                                           .ToArray();

                                  return forecast;
                              }
          )
   .WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date,int TemperatureC,string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}