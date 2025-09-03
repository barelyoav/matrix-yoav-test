using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using IO.Swagger;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace IO.Swagger.Tests
{
    public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public ApiIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        private HttpClient CreateHttpsClient()
        {
            return _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost")
            });
        }

        private record TokenResponseDto(
            [property: JsonPropertyName("access_token")] string AccessToken,
            [property: JsonPropertyName("token_type")] string TokenType,
            [property: JsonPropertyName("expires_in")] int ExpiresIn);

        private record CalcResponse([property: JsonPropertyName("result")] decimal Result);

        [Fact]
        public async Task Calculate_WithValidJwt_ReturnsOk()
        {
            var client = CreateHttpsClient();

            // Issue token
            var tokenResp = await client.PostAsJsonAsync(
                "/bareltech/MathOperationsAPI/1.0.0/auth/token",
                new { username = "alice", ttlSeconds = 60 });
            tokenResp.EnsureSuccessStatusCode();

            var token = await tokenResp.Content.ReadFromJsonAsync<TokenResponseDto>();
            Assert.NotNull(token);
            Assert.False(string.IsNullOrWhiteSpace(token!.AccessToken));

            // Call calculate
            using var req = new HttpRequestMessage(HttpMethod.Post, "/bareltech/MathOperationsAPI/1.0.0/calculate");
            req.Headers.Add("operation", "add");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
            req.Content = JsonContent.Create(new { a = 3, b = 4 });

            var resp = await client.SendAsync(req);
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        }

        [Fact]
        public async Task Calculate_ResponseBody_HasExpectedResult()
        {
            var client = CreateHttpsClient();

            // Issue token
            var tokenResp = await client.PostAsJsonAsync(
                "/bareltech/MathOperationsAPI/1.0.0/auth/token",
                new { username = "alice", ttlSeconds = 60 });
            tokenResp.EnsureSuccessStatusCode();

            var token = await tokenResp.Content.ReadFromJsonAsync<TokenResponseDto>();

            // Call calculate (3 + 4)
            using var req = new HttpRequestMessage(HttpMethod.Post, "/bareltech/MathOperationsAPI/1.0.0/calculate");
            req.Headers.Add("operation", "add");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token!.AccessToken);
            req.Content = JsonContent.Create(new { a = 3, b = 4 });

            var resp = await client.SendAsync(req);
            resp.EnsureSuccessStatusCode();

            var payload = await resp.Content.ReadFromJsonAsync<CalcResponse>();
            Assert.NotNull(payload);
            Assert.Equal(7, payload!.Result);
        }

        [Fact]
        public async Task Calculate_WithExpiredJwt_ReturnsUnauthorized()
        {
            var client = CreateHttpsClient();

            // Issue very short-lived token
            var tokenResp = await client.PostAsJsonAsync(
                "/bareltech/MathOperationsAPI/1.0.0/auth/token",
                new { username = "alice", ttlSeconds = 1 });
            tokenResp.EnsureSuccessStatusCode();
            var token = await tokenResp.Content.ReadFromJsonAsync<TokenResponseDto>();

            // Wait for expiry (ValidateLifetime + zero ClockSkew)
            await Task.Delay(1500);

            using var req = new HttpRequestMessage(HttpMethod.Post, "/bareltech/MathOperationsAPI/1.0.0/calculate");
            req.Headers.Add("operation", "add");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token!.AccessToken);
            req.Content = JsonContent.Create(new { a = 1, b = 1 });

            var resp = await client.SendAsync(req);
            Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
        }

        [Fact]
        public async Task Calculate_WithTamperedJwt_ReturnsUnauthorized()
        {
            var client = CreateHttpsClient();

            // Get a valid token
            var tokenResp = await client.PostAsJsonAsync(
                "/bareltech/MathOperationsAPI/1.0.0/auth/token",
                new { username = "alice", ttlSeconds = 60 });
            tokenResp.EnsureSuccessStatusCode();
            var token = await tokenResp.Content.ReadFromJsonAsync<TokenResponseDto>();

            // Tamper with the token to break the signature
            var tampered = token!.AccessToken + "x";

            using var req = new HttpRequestMessage(HttpMethod.Post, "/bareltech/MathOperationsAPI/1.0.0/calculate");
            req.Headers.Add("operation", "add");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tampered);
            req.Content = JsonContent.Create(new { a = 1, b = 1 });

            var resp = await client.SendAsync(req);
            Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
        }
    }
}
