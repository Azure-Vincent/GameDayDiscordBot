using Discord;
using Discord.Commands;
using Discord.WebSocket;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace GameDayBot
{
    class Program
    {
        private readonly DiscordSocketClient _client;
        private readonly CommandService _command;
        private readonly IHostApplicationLifetime _lifetime;

        public Program(DiscordSocketClient client, CommandService command, IHostApplicationLifetime lifetime)
        {
            _client = client;
            _command = command;
            _lifetime = lifetime;

            _client.Log += LogAsync;
            _client.Ready += ClientReadyAsync;
        }

        static async Task Main(string[] args)
        {
                     // Use IHost for better lifecycle management
            var host = Host.CreateDefaultBuilder(args)
                .ConfigureServices(services =>
                {
                    var config = new DiscordSocketConfig { GatewayIntents = GatewayIntents.AllUnprivileged | GatewayIntents.MessageContent };
                    services.AddSingleton(new DiscordSocketClient(config));
                    services.AddSingleton<CommandService>();
                    services.AddHostedService<BotHostedService>();  // Or use a separate hosted service for the bot
                })
                .Build();
            await host.RunAsync();
        }
        private async Task ClientReadyAsync()
        {
            await _client.LoginAsync(TokenType.Bot, Environment.GetEnvironmentVariable("V6aB42qTvX9mV5SQ2WWHGSnshqamn6UJ"));
            await _client.StartAsync();
            Console.WriteLine("Bot is ready!");
            
        }
        private Task LogAsync(LogMessage log)
        {
            Console.WriteLine(log.ToString());
            return Task.CompletedTask;
        }
        

    }
}