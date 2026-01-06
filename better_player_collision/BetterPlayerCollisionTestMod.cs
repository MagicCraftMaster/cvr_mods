/*
using System.Linq;
using System.Reflection;
using ABI_RC.Core.Savior;
using ABI_RC.Systems.Movement;
using ABI_RC.Systems.Movement.ProxyColliders;
using HarmonyLib;
using MelonLoader;
using UnityEngine;

// ReSharper disable SuggestVarOrType_BuiltInTypes
// ReSharper disable SuggestVarOrType_SimpleTypes
// ReSharper disable SuggestVarOrType_Elsewhere
// ReSharper disable RedundantDefaultMemberInitializer

// TODO Look into ECM2.CharacterMovement for a way to finally move the collider

namespace better_player_collision;

public class BetterPlayerCollisionTestMod : MelonMod
{
	// Mod settings
    private static MelonPreferences_Category _prefCategory = null!;
    private static MelonPreferences_Entry<bool> _prefEnabled = null!;
    private static MelonPreferences_Entry<bool> _prefQuarter = null!;
    private static MelonPreferences_Entry<bool> _prefBetterGravitySample = null!;
    private static MelonPreferences_Entry<float> _prefBetterGravitySampleSize = null!;
    private static MelonPreferences_Entry<bool> _prefBetterGravityBlacklist = null!;

    private static string[] _betterGravityWorldBlacklist = {};
    
    // Runtime data
    private static string _lastWorldName = "";
    private static bool _disableBetterGravityInWorld = false;

    private static MelonLogger.Instance _logger = null!;
    
	public override void OnInitializeMelon()
	{
		// Create settings
        _prefCategory                = MelonPreferences.CreateCategory("BetterPlayerCollision", "Better Player Collision");
        _prefEnabled                 = _prefCategory.CreateEntry("Enabled", true);
        _prefQuarter                 = _prefCategory.CreateEntry("QuarterSize", false, "Quarter Collider Size");
        _prefBetterGravitySample     = _prefCategory.CreateEntry("UseBetterGravitySampling", true, "Enable Better Gravity Sampling");
        _prefBetterGravitySampleSize = _prefCategory.CreateEntry("BetterGravitySampleSize", 0.002f, "Better Gravity Sample Radius");
        _prefBetterGravityBlacklist  = _prefCategory.CreateEntry("UseBetterGravityWorldBlacklist", true, "Use Better Gravity World Blacklist");
        // Capture logger
        _logger = LoggerInstance;
        // Load blacklist
        if (!System.IO.Directory.Exists("UserData/BetterPlayerCollision"))
        {
	        // Create the folder since it doesn't exist
	        System.IO.Directory.CreateDirectory("UserData/BetterPlayerCollision");
	        return;
        }
        if (!System.IO.File.Exists("UserData/BetterPlayerCollision/WorldBlacklist.txt"))
        {
	        // Create a default blacklist so it can be easily found.
	        System.IO.File.WriteAllText("UserData/BetterPlayerCollision/WorldBlacklist.txt", "# Put the EXACT names of worlds that break with better gravity sampling here. One per line");
	        return;
        }
        try
        {
	        _betterGravityWorldBlacklist = System.IO.File.ReadAllLines("UserData/BetterPlayerCollision/WorldBlacklist.txt");
        }
        catch (System.Exception ex)
        {
	        _logger.Warning("Failed to load world blacklist:\n" + ex);
        }
        
        // Harmony
        try
        {
	        // Collider Radius
	        HarmonyInstance.Patch(
		        typeof(BetterBetterCharacterController).GetMethod(nameof(BetterBetterCharacterController.SetColliderRadius)),
		        prefix: typeof(BetterPlayerCollisionTestMod).GetMethod(nameof(BetterBetterCharacterController_SetColliderRadius), BindingFlags.NonPublic | BindingFlags.Static).ToNewHarmonyMethod()
		    );
	        // Collider Center
	        //HarmonyInstance.Patch(
		    //    typeof(BetterBetterCharacterController).GetMethod(nameof(BetterBetterCharacterController.SetColliderCenter)),
		    //    prefix: typeof(BetterPlayerCollisionTestMod).GetMethod(nameof(BetterBetterCharacterController_SetColliderCenter), BindingFlags.NonPublic | BindingFlags.Static).ToNewHarmonyMethod()
		    //);
	        // UpdateHeight
	        HarmonyInstance.Patch(
		        typeof(PlayerSphereProxy).GetMethod(nameof(PlayerSphereProxy.UpdateHeight)),
		        prefix: typeof(BetterPlayerCollisionTestMod).GetMethod(nameof(PlayerSphereProxy_UpdateHeight), BindingFlags.NonPublic | BindingFlags.Static).ToNewHarmonyMethod()
		    );
        }
        catch (System.Exception e)
        {
	        _logger.Error("Failed to perform a patch: "+e.Message);
        }
	}
	
	// New Harmony

	private static void BetterBetterCharacterController_SetColliderRadius(ref float newColliderRadius)
	{
		if (_prefEnabled.Value)
			newColliderRadius *= _prefQuarter.Value?0.25f:0.5f;
	}

	private static void BetterBetterCharacterController_SetColliderCenter(ref Vector3 newLocalCenterValue)
	{
		if (_prefEnabled.Value)
			newLocalCenterValue.y += 1.0f;
	}
	
	private static bool PlayerSphereProxy_UpdateHeight(PlayerSphereProxy __instance, float height)
	{
		if (!_prefBetterGravitySample.Value) return true;
		if (_prefBetterGravityBlacklist.Value)
		{
			// Cache the world name so this check only runs once per world switch instead of every time this function runs
			if (MetaPort.Instance.CurrentWorldName != _lastWorldName)
			{
				_lastWorldName = MetaPort.Instance.CurrentWorldName.Trim();
				_disableBetterGravityInWorld = _betterGravityWorldBlacklist.Contains(_lastWorldName);
				_logger.Msg("World changed to '"+_lastWorldName+"' better gravity sampling disabled: "+_disableBetterGravityInWorld);
			}
			if (_disableBetterGravityInWorld) return true;
		}
		if (_prefBetterGravitySampleSize.Value < 0.002f) _prefBetterGravitySampleSize.Value = 0.002f; // Clamp sample radius to a min
		__instance.Collider.radius = _prefBetterGravitySampleSize.Value;
		return false;
	}
}
*/
