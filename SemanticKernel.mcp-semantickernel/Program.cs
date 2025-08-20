// See https://aka.ms/new-console-template for more information
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.SemanticKernel.Extensions;

Console.WriteLine("Hello, World!");
var builder = Kernel.CreateBuilder();
//builder.Services.AddLogging(c => c.AddDebug().SetMinimumLevel(LogLevel.Trace));

var modelDeploymentName = "o3-mini";
var azureOpenAIEndpoint = "endpoint";
var azureOpenAIApiKey = "secret-key";

builder.Services.AddAzureOpenAIChatCompletion(
                modelDeploymentName,
                azureOpenAIEndpoint,
                azureOpenAIApiKey);

var kernel = builder.Build();

await kernel.Plugins.AddMcpFunctionsFromSseServerAsync("GetCurrentTime", "http://localhost:5554/sse");

var executionSettings = new OpenAIPromptExecutionSettings
{

    ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
};

string userPrompt = "What is the current date and time? Please use the available tools to get this information.";
var result = await kernel.InvokePromptAsync(userPrompt, new(executionSettings)).ConfigureAwait(false);
Console.WriteLine($"\n\n{userPrompt}\n{result}");
