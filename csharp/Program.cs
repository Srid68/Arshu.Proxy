using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System;
using CSharpApi;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using System.Text.Json.Serialization;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateSlimBuilder(args);

        builder.Services.AddHttpClient();

        // Configure JSON serialization options
        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = false
        };
        builder.Services.AddSingleton(jsonOptions);

        builder.WebHost.UseKestrel();
        builder.WebHost.UseKestrelHttpsConfiguration();

        var app = builder.Build();
 
        app.UseWebSockets();
        app.UseMiddleware<ApiMiddleware>();
        app.MapApiEndpoints();

        app.Run();
    }
}
