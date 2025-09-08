namespace Example
{
  using System;
  using System.ComponentModel;
  using System.Threading.Tasks;
  using Microsoft.Extensions.DependencyInjection;
  using Microsoft.SemanticKernel;
  using ModelContextProtocol.Server;

  public class ExampleTool
  {
    [KernelFunction]
    [Description("Retrieves the current date time in UTC.")]
    public string GetCurrentDateTimeInUtc()
    {
      return DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
    }

    [KernelFunction]
    [Description("Summarizes content and generates a summarize key details")]
    public async Task<string> SummariizeContent([FromKernelServices] IServiceProvider serviceProvider)
    {
      using var scope = serviceProvider.CreateScope();

      /* 
        Throws:
        Exception has occurred: CLR/System.InvalidOperationException
        An exception of type 'System.InvalidOperationException' occurred in System.Private.CoreLib.dll but was not handled in user code: 'No service for type 'ModelContextProtocol.Server.IMcpServer' has been registered.'
          at Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService(IServiceProvider provider, Type serviceType)
          at Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService[T](IServiceProvider provider)
          at Example.ExampleTool.<SummariizeContent>d__1.MoveNext() in /workspaces/Calypso/mcp-example/Tools/ExampleTool.cs:line 26
          at Microsoft.SemanticKernel.KernelFunctionFromMethod.<>c.<<GetReturnValueMarshalerDelegate>b__25_4>d.MoveNext()
          at System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1.ConfiguredValueTaskAwaiter.GetResult()
          at Microsoft.SemanticKernel.KernelFunction.<InvokeCoreAsync>d__39.MoveNext()
          at System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1.ConfiguredValueTaskAwaiter.GetResult()
          at ModelContextProtocol.Server.AIFunctionMcpServerTool.<InvokeAsync>d__15.MoveNext()
      */
      var mcpServer = scope.ServiceProvider.GetRequiredService<IMcpServer>();

      await Task.CompletedTask;
      return string.Empty;
    }
  }
}