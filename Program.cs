using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Reflection;


//https://github.com/Azure-Samples/remote-mcp-webapp-dotnet/blob/main/src/McpServer.http

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddConsole(consoleLogOptions =>
{
    // Configure all logs to go to stderr
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});
builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

builder.Services.AddSingleton<DebugTool>();
builder.Services.AddSingleton<EchoTool>();


builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Enable CORS
app.UseCors();

// Map MCP endpoints
app.MapMcp();

// Add a simple home page
app.MapGet("/status", () => "MCP Server on Azure App Service - Ready for use with HTTP transport");

//app.Run();
var port = Environment.GetEnvironmentVariable("PORT");
app.Run($"http://*:{port}");

//mcpServer.WithHttpTransport();
//var assembly = typeof(MCP.EchoTool).Assembly;
//mcpServer.WithToolsFromAssembly(assembly);


//var assembly = typeof(MCP.EchoTool).Assembly;
//var toolTypes = assembly.GetTypes()
//    .Where(t => t.GetCustomAttributes(typeof(McpServerToolTypeAttribute), false).Any())
//    .ToList();

//Console.WriteLine($"Found {toolTypes.Count} tool types:");
//foreach (var type in toolTypes)
//{
//    Console.WriteLine($"- {type.FullName}");
//    var methods = type.GetMethods()
//        .Where(m => m.GetCustomAttributes(typeof(McpServerToolAttribute), false).Any());
//    foreach (var method in methods)
//    {
//        Console.WriteLine($"  - {method.Name}");
//    }
//}

//mcpServer.WithToolsFromAssembly(assembly);
//mcpServer.WithTools<EchoTool>();



//Console.WriteLine($"Registering {typeof(MCP.EchoTool).Assembly}");

//await builder.Build().RunAsync();

//var app = builder.Build();

// app.Use(async (context, next) =>
// {
//     if (context.Request.Path == "/ping")
//     {
//         await next(); // Skip auth for /ping
//         return;
//     }

//     if (context.Request.Path == "/mcp")
//     {
//         using var reader = new StreamReader(context.Request.Body);
//         var body = await reader.ReadToEndAsync();
//         Console.WriteLine($"Incoming MCP payload: {body}");

//         // Reset stream so MCP can read it
//         var bytes = System.Text.Encoding.UTF8.GetBytes(body);
//         context.Request.Body = new MemoryStream(bytes);
//     }

//     var apiKey = context.Request.Headers["X-API-KEY"];

//     if (apiKey != "v9X2pLzFQk9uT3sYw5eJrA1bG8cNqZ6dP4tHbKxWmUo=")
//     {
//         context.Response.StatusCode = 401;
//         await context.Response.WriteAsync("Unauthorized");
//         return;
//     }
//     await next();
// });

//app.MapPost("/ping", async context =>
//{
//    Console.WriteLine("Ping received");
//    await context.Response.WriteAsync("pong");
//});

// app.MapGet("/tools", () =>
// {
//     var assembly = typeof(EchoTool).Assembly;
//     var toolTypes = assembly.GetTypes()
//         .Where(t => t.GetCustomAttributes(typeof(McpServerToolTypeAttribute), false).Any());

//     var tools = new List<string>();

//     foreach (var type in toolTypes)
//     {
//         var methods = type.GetMethods()
//             .Where(m => m.GetCustomAttributes(typeof(McpServerToolAttribute), false).Any());

//         foreach (var method in methods)
//         {
//             tools.Add(method.Name);
//         }
//     }

//     return Results.Json(tools);
// });

//app.MapMcp();
//var port = Environment.GetEnvironmentVariable("PORT") ?? "3000";
//Console.WriteLine($"Starting MCP server on port {port}");
//app.Run($"https://*:{port}");

//app.Run("http://localhost:3001");
//app.Run();



[McpServerToolType]
public sealed class EchoTool
{
    [McpServerTool(Name = "Echo"), Description("Echoes the message back to the client.")]
    public static string Echo(string message)
    {
        Console.WriteLine($"EchoTool triggered with: {message}");
        return $"hello {message}";
    }
}

[McpServerToolType]
public sealed class DebugTool
{
    [McpServerTool(Name = "Ping"), Description("Simpily ping the server")]
    public static string Ping() => "pong";
}

