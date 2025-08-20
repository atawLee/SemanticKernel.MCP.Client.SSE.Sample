#pragma warning disable SKEXP0001

using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using ModelContextProtocol.Client;


var modelDeploymentName = "o3-mini";
var azureOpenAIEndpoint = "endpoint";
var azureOpenAIApiKey = "secret-key";


Kernel kernel = Kernel.CreateBuilder()
    .AddAzureOpenAIChatCompletion(
        modelDeploymentName,
        azureOpenAIEndpoint,
        azureOpenAIApiKey)
    .Build();

var clientTransport = new SseClientTransport(new SseClientTransportOptions
        {
            Endpoint = new Uri("http://localhost:5554/sse"),
            ConnectionTimeout = TimeSpan.FromSeconds(15),
            Name = "Test Server",
            TransportMode = HttpTransportMode.Sse,
        });


// Create an MCPClient for our server
await using var mcpClient = await McpClientFactory.CreateAsync(clientTransport);

// Retrieve the list of tools available mcp server
var tools = await mcpClient.ListToolsAsync().ConfigureAwait(false);
Console.WriteLine($"Found {tools.Count} tools:");
foreach (var tool in tools)
{
    Console.WriteLine($"- {tool.Name}: {tool.Description}");
}


var kernelFunctions = tools.Select(aiFunction => aiFunction.AsKernelFunction()).ToList();
Console.WriteLine($"Converted {kernelFunctions.Count} kernel functions");

kernel.Plugins.AddFromFunctions("UtcTimeTool", kernelFunctions);
Console.WriteLine($"Total plugins: {kernel.Plugins.Count}");
//Console.WriteLine($"Functions in UtcTimeTool plugin: {kernel.Plugins["UtcTimeTool"].Count}");

string userPrompt = "오늘 내가 진행해야하는 프로젝트를 알려줘? Please use the available tools to get this information.";

OpenAIPromptExecutionSettings promptExecutionSettings = new()
{
    ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
};

Console.WriteLine("Invoking prompt...");
var result = await kernel.InvokePromptAsync(
    userPrompt,
    new(promptExecutionSettings));

Console.WriteLine($"\n\nPrompt: {userPrompt}");
Console.WriteLine($"Result: {result}");

