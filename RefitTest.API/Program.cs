using Refit;
using RefitTest.Client.API;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddTransient<TokenHeaderHandler>();

builder.Services
    .AddRefitClient<IWeatherForecastService>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("http://localhost:5058"))
    .AddHttpMessageHandler<TokenHeaderHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
        options.RoutePrefix = "";
    });
}

app.MapGet("/weatherforecast", async (IWeatherForecastService weatherForecastService) =>
{
    var result = await weatherForecastService.GetWeatherForecastAsync();
    if (!result.IsSuccessStatusCode)
    {
        return Results.StatusCode((int)result.StatusCode);
    }
    var forecasts = result.Content ?? [];
    return Results.Ok(forecasts);
})
.WithName("GetWeatherForecast");

app.Run();