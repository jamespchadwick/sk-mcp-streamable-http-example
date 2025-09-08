namespace Example
{
  using System.IO;
  using System.Threading;
  using System.Threading.Tasks;
  using Microsoft.AspNetCore.Builder;
  using Microsoft.AspNetCore.Hosting;
  using Microsoft.Extensions.Configuration;
  using Microsoft.Extensions.Hosting;

  public class Program
  {
    public static readonly CancellationTokenSource ShutdownCancellationTokenSource = new();
    public static readonly CancellationToken ShutdownCancellationToken = ShutdownCancellationTokenSource.Token;

    public static async Task Main(string[] args)
    {
      var configuration = BuildConfiguration(args);
      var app = CreateHost(args, configuration);
      ConfigureMiddleware(app);
      await app.RunAsync(ShutdownCancellationToken).ConfigureAwait(false);
    }

    private static IConfiguration BuildConfiguration(string[] args)
    {
      var builder = new ConfigurationBuilder()
                        .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                        .AddEnvironmentVariables();

      if (args != null)
      {
        builder.AddCommandLine(args);
      }

      return builder.Build();
    }

    private static WebApplication CreateHost(string[] args, IConfiguration configuration)
    {
      WebApplicationBuilder builder = WebApplication.CreateBuilder(new WebApplicationOptions()
      {
        ApplicationName = "Example",
        Args = args,
        ContentRootPath = Directory.GetCurrentDirectory(),
        EnvironmentName = "Development",
        WebRootPath = string.Empty
      });

      builder.Configuration.AddConfiguration(configuration);

      builder.Services
             .AddSemanticKernel(configuration)
             .AddMcp();

      return builder.Build();
    }

    private static void ConfigureMiddleware(IApplicationBuilder app)
    {
      app.UseRouting();

      app.UseEndpoints(endpoints =>
      {
        endpoints.MapMcp();
      });
    }
  }
}