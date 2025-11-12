using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Sharp.Shared;
using Sharp.Shared.Enums;
using Sharp.Shared.GameEntities;
using Sharp.Shared.GameEvents;
using Sharp.Shared.Listeners;
using Sharp.Shared.Objects;
using System;

namespace Kroytz.NoBlock;

public sealed class NoBlock : IModSharpModule, IEntityListener
{
    public string DisplayName => "No Block";
    public string DisplayAuthor => "Kroytz";

    int IEntityListener.ListenerVersion => IEntityListener.ApiVersion;

    int IEntityListener.ListenerPriority => 1;

    private readonly ILogger<NoBlock> _logger;
    private readonly InterfaceBridge _bridge;
    private readonly ServiceProvider _serviceProvider;

    private IConVar? _cvNoblockGrenades;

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
        _cvNoblockGrenades = _bridge.ConVarManager.CreateConVar("ms_noblock_grenades",
            false,
            "Whether to use noblock on grenade projectiles",
            ConVarFlags.GameDll);

        return true;
    }

    public void Shutdown()
    {
        _bridge.EntityManager.RemoveEntityListener(this);
    }

    public void PostInit()
    {
        _bridge.EntityManager.InstallEntityListener(this);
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

    public void OnEntitySpawned(IBaseEntity entity)
    {
        if (_cvNoblockGrenades is null || !_cvNoblockGrenades.GetBool())
            return;

        if (entity.Classname.EndsWith("_projectile", StringComparison.OrdinalIgnoreCase))
        {
            entity.SetCollisionGroup(CollisionGroupType.Debris);
        }
    }
}
