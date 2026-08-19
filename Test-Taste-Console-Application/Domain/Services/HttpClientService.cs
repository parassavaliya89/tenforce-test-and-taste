using System;
using System.Net.Http;
using System.Net.Http.Headers;
using Test_Taste_Console_Application.Constants;

namespace Test_Taste_Console_Application.Domain.Services
{
    /// <summary>
    /// Creates and configures the HttpClient used to call the Solar System API.
    /// The current API requires a bearer token.
    /// </summary>
    public class HttpClientService
    {
        // The interviewer confirmed that, for this exercise, the token may be
        // hardcoded in the submitted test project because the live API now requires it.
        private const string ApiToken = "ff8a025d-576a-40e3-a7b8-bb6573fd8ea2";

        public HttpClient Client { get; }

        public HttpClientService(HttpClient client)
        {
            Client = client;
            Client.BaseAddress = new Uri(UriPath.BaseUri);
            Client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue(HttpClientSettings.JsonType));

            Client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", ApiToken);
        }
    }
}
