using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Discord;
using Discord.Commands;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;  // Ensure this using is at the top (for BackgroundService)
using Discord.WebSocket;


// Add this class
public class BotHostedService : BackgroundService  // Inherit from BackgroundService
{
    private readonly DiscordSocketClient _client;
    private readonly CommandService _commands;
    

    public BotHostedService(DiscordSocketClient client, CommandService commands)
    {
        _client = client;
        _commands = commands;
        

        // Event handlers (moved here for background execution)
        _client.Log += LogAsync;
        _client.Ready += ClientReadyAsync;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // This runs when the host starts—handles connection and ongoing tasks
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Your polling logic here, e.g., check for games every 5 minutes
                // await _apiService.PollGamesAsync();  // Implement in ApiService
                Console.WriteLine("Polling for updates...");

                // Wait 5 minutes (300000 ms) before next poll
                await Task.Delay(300000, stoppingToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Polling error: {ex.Message}");
                await Task.Delay(60000, stoppingToken);  // Wait 1 min on error
            }
        }
    }

    private async Task ClientReadyAsync()
    {
        // Login and start the client
        await _client.LoginAsync(TokenType.Bot, Environment.GetEnvironmentVariable("DISCORD_BOT_TOKEN"));
        await _client.StartAsync();
        Console.WriteLine("Bot is ready!");

        // Register commands (if using slash or text commands)
        await _commands.AddModulesAsync(Assembly.GetExecutingAssembly(), null);
    }

    private Task LogAsync(LogMessage log)
    {
        Console.WriteLine(log.ToString());
        return Task.CompletedTask;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await _client.DisposeAsync();
        await base.StopAsync(cancellationToken);
    }
}