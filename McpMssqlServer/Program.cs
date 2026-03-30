using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;
using McpMssqlServer.Tools;

// See https://aka.ms/new-console-template for more information
var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<SqlTools>();

var app = builder.Build();

await app.RunAsync();
