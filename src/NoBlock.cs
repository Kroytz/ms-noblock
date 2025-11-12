using System;
using System.IO;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Sharp.Shared;
using Sharp.Shared.Enums;
using Sharp.Shared.GameEvents;
using Sharp.Shared.Listeners;
using Sharp.Shared.Objects;

namespace Kxnrl.Sparkle;

public sealed class NoBlock : IModSharpModule, IEventListener
{
    public string DisplayName => "No Block";
    public string DisplayAuthor => "Kroytz";

    int IEventListener.ListenerVersion => IEventListener.ApiVersion;

    int IEventListener.ListenerPriority => 1;

    private readonly ILogger<NoBlock> _logger;
    private readonly InterfaceBridge _bridge;
    private readonly ServiceProvider _serviceProvider;

    private IConVar? _conVar;

    public NoBlock(ISharedSystem sharedSystem,
        string dllPath,
        string sharpPath,
        Version version,
        bool hotReload)
    {
        ArgumentNullException.ThrowIfNull(dllPath);
        ArgumentNullException.ThrowIfNull(sharpPath);
        ArgumentNullException.ThrowIfNull(version);

        var services = new ServiceCollection();

        services.AddSingleton(sharedSystem.GetLoggerFactory());
        services.TryAdd(ServiceDescriptor.Singleton(typeof(ILogger<>), typeof(Logger<>)));

        _bridge = new InterfaceBridge(dllPath, sharpPath, version, sharedSystem);
        _logger = sharedSystem.GetLoggerFactory().CreateLogger<NoBlock>();
        _serviceProvider = services.BuildServiceProvider();
    }

    public bool Init()
    {
        _conVar = _bridge.ConVarManager.CreateConVar("ms_noblock",
            false,
            "Enable or disable no block feature",
            ConVarFlags.GameDll);

        return true;
    }

    public void Shutdown()
    {
        _bridge.EventManager.RemoveEventListener(this);
    }

    public void PostInit()
    {
        _bridge.EventManager.InstallEventListener(this);
    }

    public void OnAllModulesLoaded()
    {
    }

    public void OnLibraryConnected(string name)
    {
    }

    public void OnLibraryDisconnect(string name)
    {
    }

    void IEventListener.FireGameEvent(IGameEvent @event)
    {
        if (@event is IEventPlayerSpawn spawn)
        {
            if (_conVar is null || !_conVar.GetBool())
            {
                return;
            }

            _bridge.ModSharp.InvokeFrameAction(() =>
            {
                var controller = spawn.Controller;
                var pawn = spawn.Pawn;
                if (controller is null || pawn is null || !controller.IsConnected() || !pawn.IsValid())
                {
                    return;
                }

                pawn.SetCollisionGroup(CollisionGroupType.Dissolving);
            });
        }
    }
}
