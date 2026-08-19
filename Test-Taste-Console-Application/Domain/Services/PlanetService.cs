using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Newtonsoft.Json;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.DataTransferObjects;
using Test_Taste_Console_Application.Domain.DataTransferObjects.JsonObjects;
using Test_Taste_Console_Application.Domain.Objects;
using Test_Taste_Console_Application.Domain.Services.Interfaces;
using Test_Taste_Console_Application.Utilities;

namespace Test_Taste_Console_Application.Domain.Services
{
    /// <inheritdoc />
    public class PlanetService : IPlanetService
    {
        private readonly HttpClientService _httpClientService;

        public PlanetService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public IEnumerable<Planet> GetAllPlanets()
        {
            var allPlanetsWithTheirMoons = new Collection<Planet>();

            // Load the planet/moon relationships first.
            var response = _httpClientService.Client
                .GetAsync(UriPath.GetAllPlanetsWithMoonsQueryParameters)
                .Result;

            if (!response.IsSuccessStatusCode)
            {
                Logger.Instance.Warn($"{LoggerMessage.GetRequestFailed}{response.StatusCode}");
                return allPlanetsWithTheirMoons;
            }

            var content = response.Content.ReadAsStringAsync().Result;
            var results = JsonConvert.DeserializeObject<JsonResult<PlanetDto>>(content);

            if (results == null || results.Bodies == null)
            {
                return allPlanetsWithTheirMoons;
            }

            // The original implementation made one HTTP request for every moon.
            // The API exposes all bodies and their average temperatures,
            // so load that small dataset once and match moon IDs in memory instead.
            var temperatureResponse = _httpClientService.Client
                .GetAsync(UriPath.GetAllBodiesWithTemperatureQueryParameters)
                .Result;

            var bodyTemperatures = new Dictionary<string, float?>();

            if (temperatureResponse.IsSuccessStatusCode)
            {
                var temperatureContent = temperatureResponse.Content.ReadAsStringAsync().Result;
                var temperatureResults =
                    JsonConvert.DeserializeObject<JsonResult<BodyTemperatureDto>>(temperatureContent);

                if (temperatureResults?.Bodies != null)
                {
                    bodyTemperatures = temperatureResults.Bodies
                        .Where(body => !string.IsNullOrWhiteSpace(body.Id))
                        .GroupBy(body => body.Id)
                        .ToDictionary(group => group.Key, group => group.First().AverageTemperature);
                }
            }
            else
            {
                Logger.Instance.Warn($"{LoggerMessage.GetRequestFailed}{temperatureResponse.StatusCode} while loading body temperatures");
            }

            foreach (var planet in results.Bodies)
            {
                if (planet.Moons != null)
                {
                    var newMoonsCollection = new Collection<MoonDto>();

                    foreach (var moonReference in planet.Moons)
                    {
                        // The planet response contains the moon id/reference,
                        // while the moon temperature comes from the bulk body request.
                        var moonId = moonReference.URLId;

                        if (bodyTemperatures.TryGetValue(moonId, out var averageTemperature))
                        {
                            moonReference.Id = moonId;
                            moonReference.AverageTemperature = averageTemperature;
                            newMoonsCollection.Add(moonReference);
                        }
                        else
                        {
                            // Keep the moon in the existing planet/moon output even
                            // when the API does not currently provide its temperature.
                            moonReference.Id = moonId;
                            newMoonsCollection.Add(moonReference);
                        }
                    }

                    planet.Moons = newMoonsCollection;
                }

                allPlanetsWithTheirMoons.Add(new Planet(planet));
            }

            return allPlanetsWithTheirMoons;
        }
    }
}
