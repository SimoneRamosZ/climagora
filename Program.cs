using Climagora.Api.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors();

app.MapGet("/weather/{cep}", async (string cep, IHttpClientFactory http) => {
    var client = http.CreateClient();

    var cepResp = await client.GetFromJsonAsync<AwsApiCepResponse>(
        $"https://cep.awesomeapi.com.br/json/{cep}");

    if (cepResp?.lat == null || cepResp.lng == null)
        return Results.BadRequest("CEP inválido ou sem coordenadas");

    string requestUri = $"https://api.hgbrasil.com/weather?key={builder.Configuration["WeatherApiKey"]}&lat={cepResp.lat}&lon={cepResp.lng}";

    var weatherResp = await client.GetFromJsonAsync<WeatherResponse>(requestUri);

    if (weatherResp == null)
        return Results.Problem("Falha ao obter dados do clima");

    return Results.Ok(new
    {
        cidade = weatherResp.Results.City,
        temperatura = weatherResp.Results.Temp,
        unidade = "°C"
    });
});

app.Run();

record AwsApiCepResponse(string cep, string state, string city, string address, string neighborhood, string lat, string lng);
