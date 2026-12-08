# Weather CLI

This is a simple console application that displays weather
information for a selected city using the Open-Meteo API.

I created this project to improve my C# and .NET skills
and learn how to work with external APIs.

## Features

- Search for a city by name
- Display current temperature and wind speed
- Display a daily weather forecast
- Handle invalid input and API errors
- Configure forecast days and request timeout
- Unit tests

## Technologies

- C#
- .NET 10
- HttpClient
- System.Text.Json
- xUnit
- Open-Meteo API

## Project Structure

- Models - API response DTOs
- Services - API requests
- Configuration - Application settings
- WeatherCli.Tests - Unit tests

## How to Run

```bash
dotnet run --project WeatherCli
```

Enter a city name to see the weather.
Type EXIT to close the application.

## Testing

```bash
dotnet test
```

The tests use fake HTTP responses instead of real API requests.

## Weather Data

Weather data is provided by [Open-Meteo](https://open-meteo.com/).