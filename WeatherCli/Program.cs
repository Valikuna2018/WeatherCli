
using System.Text.Json;
using WeatherCli.Models;
using WeatherCli.Services;
using Microsoft.Extensions.Configuration;
using WeatherCli.Configuration;

IConfiguration configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

OpenMeteoSettings? openMeteoSettings = configuration.GetSection("OpenMeteo").Get<OpenMeteoSettings>();
ApplicationSettings? applicationSettings = configuration.GetSection("Application").Get<ApplicationSettings>();

if (openMeteoSettings == null || applicationSettings == null)
{
    Console.WriteLine("Configuration not found");
    return;
} 


using HttpClient client = new();

GeocodingService geoService = new(client,openMeteoSettings);
WeatherService weatherService = new(client,openMeteoSettings);

Console.WriteLine("===== Welcome to Weather CLI =====");


while (true)
{
    try
    {

        Console.WriteLine("Enter City : ");
        string? city = Console.ReadLine();

        if (city == null)
        {
            Console.WriteLine("Weather CLI finished");
            break;
        }

        if (string.IsNullOrWhiteSpace(city))
        {
            Console.WriteLine("City name cannot be empty");
            continue;
        }

        city = city.Trim();

        if (string.Equals(city, "EXIT", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Weather CLI finished");
            break;
        }

        using CancellationTokenSource cts = new(TimeSpan.FromSeconds(applicationSettings.TimeoutSeconds));

        LocationDto? dto = await geoService.GetLocationAsync(city, cts.Token);

        if (dto == null)
        {
            Console.WriteLine("City not found");
            continue;
        }

        Console.WriteLine($"City : {dto.Name}");
        Console.WriteLine($"Country : {dto.Country}");
        Console.WriteLine();

        WeatherResponseDto? weatherResponse = await weatherService.GetWeatherAsync(dto.Latitude, dto.Longitude, cts.Token);

        if (weatherResponse == null || weatherResponse.Current == null || weatherResponse.Daily == null)
        {
            Console.WriteLine("Weather data not found");
            continue;
        }

        Console.WriteLine("Current weather:");
        Console.WriteLine($"Temperature : {weatherResponse.Current.Temperature} C");
        Console.WriteLine($"Wind speed : {weatherResponse.Current.WindSpeed} km/h");
        Console.WriteLine();

        var daily = weatherResponse.Daily;

        if (daily.Times == null ||
            daily.MaxTemperatures == null ||
            daily.MinTemperatures == null ||
            daily.Times.Count != daily.MaxTemperatures.Count ||
            daily.Times.Count != daily.MinTemperatures.Count)
        {
            Console.WriteLine("Invalid forecast data");
            continue;
        }

        Console.WriteLine($"{daily.Times.Count}-day forecast:");

        for (int i = 0; i < daily.Times.Count; i++)
        {
            Console.WriteLine(weatherResponse.Daily.Times[i]);
            Console.WriteLine($"Max Temperature : {weatherResponse.Daily.MaxTemperatures[i]} C");
            Console.WriteLine($"Min Temperature : {weatherResponse.Daily.MinTemperatures[i]} C");
            Console.WriteLine();
        }
    }
    catch(HttpRequestException e)
    {
        Console.WriteLine($"API request failed: {e.Message}");
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Request cancelled or timed out");
    }
    catch (JsonException)
    {
        Console.WriteLine("Invalid API response");
    }
    catch (Exception e)
    {
        Console.WriteLine($"Unexpected error: {e.Message}");
    }
}
