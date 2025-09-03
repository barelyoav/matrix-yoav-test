using System.Collections.Generic;
using IO.Swagger.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace IO.Swagger.Tests
{
    public class AuthControllerTests
    {
        private static AuthController CreateController()
        {
            var cfg = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Issuer"] = "MathOptionsAPI",
                    ["Jwt:Audience"] = "MathOptionsAPIClients",
                    ["Jwt:Key"] = "unit_test_secret_key_32_chars_minimum_123456"
                })
                .Build();
            return new AuthController(cfg);
        }

        [Fact]
        public void IssueToken_ReturnsAccessToken()
        {
            var controller = CreateController();
            var req = new TokenRequest { Username = "alice", TtlSeconds = 60 };

            var result = controller.IssueToken(req);

            var ok = Assert.IsType<OkObjectResult>(result);
            var payload = Assert.IsType<TokenResponse>(ok.Value);
            Assert.False(string.IsNullOrWhiteSpace(payload.AccessToken));
            Assert.Equal("Bearer", payload.TokenType);
            Assert.Equal(60, payload.ExpiresIn);
        }
    }
}
