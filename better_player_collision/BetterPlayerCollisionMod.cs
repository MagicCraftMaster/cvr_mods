using System.Linq;
using ABI_RC.Core.Savior;
using ABI_RC.Systems.Movement;
using ABI_RC.Systems.Movement.ProxyColliders;
using HarmonyLib;
using MelonLoader;

// ReSharper disable SuggestVarOrType_BuiltInTypes
// ReSharper disable SuggestVarOrType_SimpleTypes
// ReSharper disable SuggestVarOrType_Elsewhere
// ReSharper disable RedundantDefaultMemberInitializer

namespace better_player_collision;

public class BetterPlayerCollisionMod : MelonMod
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
	}

	[HarmonyPatch]
	// ReSharper disable once IdentifierTypo
	internal class HarmonyPatches
	{
		// Collider radius
		
		[HarmonyPrefix]
		[HarmonyPatch(typeof(BetterBetterCharacterController), nameof(BetterBetterCharacterController.SetColliderRadius))]
		private static void OnSetColliderRadius(ref float newColliderRadius)
		{
			if (_prefEnabled.Value)
				newColliderRadius *= _prefQuarter.Value?0.25f:0.5f;
		}
		
		// Collider center
		
		/*
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ECM2.CharacterMovement), "MakeCapsule")]
		// ReSharper disable once InconsistentNaming
		private static bool OnMakeCapsule(float radius, float height,  out Vector3 center, out Vector3 bottomCenter, out Vector3 topCenter)
		{
			bool rv = true;//!BetterBetterCharacterController.Instance.IsHoloPorting() && MetaPort.Instance.isUsingVr;
			Transform hip = PlayerSetup.Instance.GetHipBone();
			if (hip == null) rv = false; // Disable if the hip can't be found
			if (rv) // Don't bother with this stuff if holoporting or in desktop
			{
				radius = Mathf.Max(radius, 0.0f);
				height = Mathf.Max(height, radius * 2f);
				center = new Vector3(1f, height * 0.5f, 0f); //height * 0.5f * Vector3.up;
				//center = new Vector3(hip.localPosition.x, height * 0.5f, hip.localPosition.z); //height * 0.5f * Vector3.up;
				float num = height - radius * 2f;
				bottomCenter = center - num * 0.5f * Vector3.up;
				topCenter = center + num * 0.5f * Vector3.up;
			}
			else
			{
				center = Vector3.zero;
				bottomCenter = Vector3.zero;
				topCenter = Vector3.zero;
			}
			return rv;
		}
		*/

		/*
		[HarmonyPrefix]
		[HarmonyPatch(typeof(BetterBetterCharacterController), nameof(BetterBetterCharacterController.SetColliderCenter))]
		private static void OnSetColliderCenter(ref Vector3 newLocalCenterValue)
		{
			//newLocalCenterValue.x = 1f;
			//__instance.Collider.center = new Vector3( playerActualPosition.x+1f, playerActualPosition.y, playerActualPosition.z );
		}

		[HarmonyPostfix]
		[HarmonyPatch(typeof(BetterBetterCharacterController), nameof(BetterBetterCharacterController.SetColliderCenter))]
		private static void OnSetColliderCenterTest(ref BetterBetterCharacterController __instance, ref Vector3 newLocalCenterValue)
		{
			// Only apply horizontal offset
			//__instance.CharacterMovement.rootTransformOffset = new Vector3(newLocalCenterValue.x, 0f, newLocalCenterValue.z); // Doesn't work
		}
		*/
		
		// PlayerSetup

		/*
		[HarmonyPrefix]
		[HarmonyPatch(typeof(PlayerSetup), nameof(PlayerSetup.GetPlayerPosition))]
		private static bool GetPlayerPosition(ref PlayerSetup __instance, ref Vector3 __result)
		{
			if (BetterBetterCharacterController.Instance.IsHoloPorting())
				__result = BetterBetterCharacterController.Instance.GetHoloPortPlayerPosition();
			if (!MetaPort.Instance.isUsingVr)
				__result = __instance.transform.position;
			__result = __instance.transform.TransformPoint(__instance.transform.InverseTransformPoint(__instance.vrCamera.transform.position) with
			{
				y = 0.0f
			});
			return false;
		}
		*/
		
		// Better Gravity Sampling

		[HarmonyPrefix]
		[HarmonyPatch(typeof(PlayerSphereProxy), nameof(PlayerSphereProxy.UpdateHeight))]
		// ReSharper disable once InconsistentNaming
		internal static bool OnUpdateHeight(PlayerSphereProxy __instance, float height)
		{
			if (!_prefBetterGravitySample.Value) return true;
			if (_prefBetterGravityBlacklist.Value)
			{
				// Cache the world name so this check only runs once per world switch instead of every time this function runs
				if (MetaPort.Instance.CurrentWorldName != _lastWorldName)
				{
					_lastWorldName = MetaPort.Instance.CurrentWorldName;
					_disableBetterGravityInWorld = _betterGravityWorldBlacklist.Contains(_lastWorldName.Trim());
					_logger.Msg("World changed to '"+_lastWorldName+"' better gravity sampling disabled: "+_disableBetterGravityInWorld);
				}
				if (_disableBetterGravityInWorld) return true;
			}
			if (_prefBetterGravitySampleSize.Value < 0.002f) _prefBetterGravitySampleSize.Value = 0.002f; // Clamp sample radius to a min
			__instance.Collider.radius = _prefBetterGravitySampleSize.Value;
			return false;
		}
	}
}
