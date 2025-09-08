namespace Example
{
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using Microsoft.Extensions.Configuration;
  using Microsoft.Extensions.DependencyInjection;
  using Microsoft.SemanticKernel;
  using ModelContextProtocol.Server;

  public static class ServiceCollectionExtensions
  {
    public static IServiceCollection AddSemanticKernel(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
      var kernelBuilder = serviceCollection.AddKernel();

      kernelBuilder.Plugins.AddFromType<ExampleTool>();

      return serviceCollection;
    }

    public static IServiceCollection AddMcp(this IServiceCollection serviceCollection)
    {
      serviceCollection
        .AddMcpServer()
        .WithHttpTransport()
        .WithTools();

      return serviceCollection;
    }

    private static IMcpServerBuilder WithTools(this IMcpServerBuilder builder)
    {
      builder.Services.AddSingleton<IEnumerable<McpServerTool>>(services =>
      {
        IEnumerable<KernelPlugin> plugins = services.GetServices<KernelPlugin>();
        List<McpServerTool> tools = new(plugins.Count());

        foreach (var plugin in plugins)
        {
          foreach (var function in plugin)
          {
            tools.Add(McpServerTool.Create(function));
          }
        }

        return tools;
      });

      return builder;
    }
  }
}