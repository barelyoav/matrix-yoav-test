using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace IO.Swagger
{
    /// <summary>
    /// Program entry point using the .NET 8 minimal hosting model.
    /// </summary>
    /// <summary>
    /// Application Program class.
    /// </summary>
    /// <remarks>
    /// Uses the .NET 8 minimal hosting model and delegates configuration to <see cref="Startup"/> for clarity.
    /// </remarks>
    public class Program
    {
        /// <summary>
        /// Application entry point.
        /// </summary>
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Preserve Startup for clarity and compatibility
            var startup = new Startup(builder.Environment, builder.Configuration);
            startup.ConfigureServices(builder.Services);

            var app = builder.Build();
            startup.Configure(app, builder.Environment, app.Services.GetRequiredService<ILoggerFactory>());

            app.Run();
        }
    }
}
