using MonoMod.Utils;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Profile;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Services;
using SPTarkov.Server.Core.Utils;
using System.Reflection;
using System.Runtime.CompilerServices;
using Path = System.IO.Path;

namespace Daedalus_MultiplyWeightLimits;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "se.daedalus.multiplyweightlimits";
    public  string Name { get; init; } = "MultiplyWeightLimits";
    public  string Author { get; init; } = "Daedalus";
    public List<string>? Contributors { get; init; } = null;
    public SemanticVersioning.Version Version { get; init; } = new("1.1.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1.6");

    public List<string>? Incompatibilities { get; init; } = null;
    public bool HasPrepatcher { get; init; } = false;
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; } = null;
    public string? Url { get; init; } = null;
    public string License { get; init; } = "MIT";
}

//Load after PreSptModLoader is complete with type priority +1
[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class MultiplyWeightLimits(
    ISptLogger<MultiplyWeightLimits> _logger, 
    ModHelper _modHelper, 
    GlobalTable _globalTable) : IOnLoad
{
    private readonly string pathToMod = _modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {

        //Get path to mod config
        var pathToConfig = Path.Combine(pathToMod, "Config");

        var modConfig = _modHelper.GetJsonDataFromFile<ModConfig>(pathToConfig, "config.json");

        //Modify your PMC's OverweightLimits
        var globalStamina = _globalTable.Configuration.Stamina;
        
        globalStamina.BaseOverweightLimits = new Vector3(globalStamina.BaseOverweightLimits.X * modConfig.WeightLimitsMultiplier, globalStamina.BaseOverweightLimits.Y * modConfig.WeightLimitsMultiplier, 0);
        globalStamina.SprintOverweightLimits = new Vector3(globalStamina.SprintOverweightLimits.X * modConfig.WeightLimitsMultiplier, globalStamina.SprintOverweightLimits.Y * modConfig.WeightLimitsMultiplier, 0);
        globalStamina.WalkOverweightLimits = new Vector3(globalStamina.WalkOverweightLimits.X * modConfig.WeightLimitsMultiplier, globalStamina.WalkOverweightLimits.Y * modConfig.WeightLimitsMultiplier, 0);
        globalStamina.WalkSpeedOverweightLimits = new Vector3(globalStamina.WalkSpeedOverweightLimits.X * modConfig.WeightLimitsMultiplier, globalStamina.WalkSpeedOverweightLimits.Y * modConfig.WeightLimitsMultiplier, 0);

        //Increase max inertia limit
        _globalTable.Configuration.Inertia.InertiaLimits = new Vector3(0, _globalTable.Configuration.Inertia.InertiaLimits.Y * modConfig.WeightLimitsMultiplier, 0);

        _logger.Success($"Multiplied your PMC's OverweightLimits and maximum InertiaLimits by {modConfig.WeightLimitsMultiplier}");

        return Task.CompletedTask;
    }
}

public class ModConfig
{
    public float WeightLimitsMultiplier { get; set; }
}
