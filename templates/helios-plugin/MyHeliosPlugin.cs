using HeliosMod.Sdk;
using HeliosMod.Sdk.Commands;
using HeliosMod.Sdk.Events;
using Microsoft.Extensions.Logging;

namespace MyHeliosPlugin;

public sealed class MyHeliosPlugin : HeliosPluginBase
{
    public override PluginManifest Manifest { get; } = new(
        Id: "com.example.my-plugin",
        Name: "MyHeliosPlugin",
        Version: "0.1.0",
        Author: "TEMPLATE_AUTHOR",
        Description: "Custom HeliosMod plugin for Icarus Dedicated Server.",
        EntryAssembly: "MyHeliosPlugin.dll");

    protected override Task OnLoadAsync(CancellationToken cancellationToken)
    {
        RegisterCommand(new HelloCommand());

        Subscribe<PlayerJoinedEvent>((evt, _) =>
        {
            Logger.LogInformation("Welcome {Name} ({SteamId})!", evt.Player.Name, evt.Player.SteamId);
            return Task.CompletedTask;
        });

        Logger.LogInformation("MyHeliosPlugin loaded.");
        return Task.CompletedTask;
    }

    [Command("hello", Description = "Replies with a greeting.", Usage = "/hello")]
    private sealed class HelloCommand : ICommand
    {
        public Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            return context.ReplyAsync($"Hello, {context.Sender.DisplayName}!", cancellationToken);
        }
    }
}
