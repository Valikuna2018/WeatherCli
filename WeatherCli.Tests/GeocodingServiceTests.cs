using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using WeatherCli.Configuration;
using WeatherCli.Services;
using WeatherCli.Models;
using System.Text.Json;

namespace WeatherCli.Tests
{
    public class GeocodingServiceTests
    {
        [Fact]
        public async Task GetLocationAsync_WhenCityExists_ReturnsLocation()
        {
            string json = """
{
    "results": [
        {
            "id": 611717,
            "name": "Tbilisi",
            "latitude": 41.69143,
            "longitude": 44.83412,
            "country": "Georgia",
            "timezone": "Asia/Tbilisi"
        }
    ]
}
""";
            HttpResponseMessage fakeResponse = new(HttpStatusCode.OK)
            {
                Content = new StringContent(json)
            };

            FakeHttpMessageHandler fakeHandler = new(fakeResponse);
            using HttpClient client = new(fakeHandler);

            OpenMeteoSettings settings = new()
            {
                GeocodingUrl = "https://example.com/geocoding",
                SearchResultCount = 1
            };

            GeocodingService service = new(client, settings);

            LocationDto? result = await service.GetLocationAsync("Tbilisi",CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal("Tbilisi", result.Name);
            Assert.Equal("Georgia", result.Country);
            Assert.Equal(41.69143, result.Latitude);
            Assert.Equal(44.83412, result.Longitude);
        }

        [Fact]
        public async Task GetLocationAsync_WhenCityNotFound_ReturnsNull()
        {
            string json = """
{
    "results": []
}
""";
            HttpResponseMessage fakeResponse = new(HttpStatusCode.OK)
            {
                Content = new StringContent(json)
            };

            FakeHttpMessageHandler fakeHandler = new(fakeResponse);
            using HttpClient client = new(fakeHandler);

            OpenMeteoSettings settings = new()
            {
                GeocodingUrl = "https://example.com/geocoding",
                SearchResultCount = 1
            };

            GeocodingService service = new(client, settings);

            LocationDto? result = await service.GetLocationAsync("Tbilisi", CancellationToken.None);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetLocationAsync_WhenApiFails_ThrowsHttpRequestException()
        {
            HttpResponseMessage fakeResponse = new(HttpStatusCode.InternalServerError);

            FakeHttpMessageHandler fakeHandler = new(fakeResponse);
            using HttpClient client = new(fakeHandler);

            OpenMeteoSettings settings = new()
            {
                GeocodingUrl = "https://example.com/geocoding",
                SearchResultCount = 1
            };

            GeocodingService service = new(client, settings);

            await Assert.ThrowsAsync<HttpRequestException>(
                async () =>{await service.GetLocationAsync("Tbilisi",CancellationToken.None);}
                );
        }
        [Fact]
        public async Task GetLocationAsync_WhenJsonIsInvalid_ThrowsJsonException()
        {
            HttpResponseMessage fakeResponse = new(HttpStatusCode.OK)
            {
                Content = new StringContent("incorrect json")
            };

            FakeHttpMessageHandler fakeHandler = new(fakeResponse);
            using HttpClient client = new(fakeHandler);

            OpenMeteoSettings settings = new()
            {
                GeocodingUrl = "https://example.com/geocoding",
                SearchResultCount = 1
            };

            GeocodingService service = new(client, settings);

            await Assert.ThrowsAsync<JsonException>(
                async () => { await service.GetLocationAsync("Tbilisi", CancellationToken.None); }
                );
        }
        [Fact]
        public async Task GetLocationAsync_WhenCancelled_ThrowsOperationCanceledException()
        {
            HttpResponseMessage fakeResponse = new(HttpStatusCode.OK)
            {
                Content = new StringContent("incorrect json")
            };

            FakeHttpMessageHandler fakeHandler = new(fakeResponse);
            using HttpClient client = new(fakeHandler);

            OpenMeteoSettings settings = new()
            {
                GeocodingUrl = "https://example.com/geocoding",
                SearchResultCount = 1
            };

            CancellationTokenSource cts = new();
            cts.Cancel();

            GeocodingService service = new(client, settings);

            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                async () => { await service.GetLocationAsync("Tbilisi", cts.Token); }
                );
        }
    }
}
