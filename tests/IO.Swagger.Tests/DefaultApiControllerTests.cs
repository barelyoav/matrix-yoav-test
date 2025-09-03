using IO.Swagger.Controllers;
using IO.Swagger.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace IO.Swagger.Tests
{
    public class DefaultApiControllerTests
    {
        private static DefaultApiController CreateController() => new DefaultApiController();

        [Theory]
        [InlineData("add", 3, 4, 7)]
        [InlineData("sub", 10, 4, 6)]
        [InlineData("mul", 2, 5, 10)]
        [InlineData("div", 8, 2, 4)]
        public void Calculate_ValidOperations_ReturnsOk(string op, decimal a, decimal b, decimal expected)
        {
            var controller = CreateController();
            var body = new CalculateBody { A = a, B = b };

            var result = controller.Calculate(body, op);

            var ok = Assert.IsType<OkObjectResult>(result);
            var payload = Assert.IsType<InlineResponse200>(ok.Value);
            Assert.Equal(expected, payload.Result);
        }

        [Fact]
        public void Calculate_DivisionByZero_ReturnsBadRequest()
        {
            var controller = CreateController();
            var body = new CalculateBody { A = 5, B = 0 };

            var result = controller.Calculate(body, "div");

            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, bad.StatusCode);
        }

        [Fact]
        public void Calculate_InvalidOperation_ReturnsBadRequest()
        {
            var controller = CreateController();
            var body = new CalculateBody { A = 1, B = 2 };

            var result = controller.Calculate(body, "noop");

            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, bad.StatusCode);
        }

        public static System.Collections.Generic.IEnumerable<object?[]> MissingOperandsData => new[]
        {
            new object?[] { null, (decimal?)2 },
            new object?[] { (decimal?)2, null }
        };

        [Theory]
        [MemberData(nameof(MissingOperandsData))]
        public void Calculate_MissingOperands_ReturnsBadRequest(decimal? a, decimal? b)
        {
            var controller = CreateController();
            var body = new CalculateBody { A = a, B = b };

            var result = controller.Calculate(body, "add");

            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, bad.StatusCode);
        }

        [Fact]
        public void Calculate_MissingOperationHeader_ReturnsBadRequest()
        {
            var controller = CreateController();
            var body = new CalculateBody { A = 1, B = 2 };

            var result = controller.Calculate(body, " ");

            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, bad.StatusCode);
        }
    }
}
