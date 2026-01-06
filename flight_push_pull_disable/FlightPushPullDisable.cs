using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ABI_RC.Core.InteractionSystem.Base;
using ABI_RC.Core.Player;
using HarmonyLib;
using MelonLoader;

// ReSharper disable SuggestVarOrType_BuiltInTypes
// ReSharper disable SuggestVarOrType_SimpleTypes
// ReSharper disable SuggestVarOrType_Elsewhere

namespace flight_push_pull_disable;

public class FlightPushPullDisable : MelonMod
{
	// Mod settings
	private static MelonPreferences_Category _prefCategory = null!;
	private static MelonPreferences_Entry<bool> _prefEnabled = null!;
	private static MelonPreferences_Entry<bool> _prefWhileSwimming = null!;
	private static MelonPreferences_Entry<bool> _prefWhileFloating = null!;
	// Logger
	private static MelonLogger.Instance _logger = null!;
	
	public override void OnInitializeMelon()
	{
		// Config stuff
		_prefCategory      = MelonPreferences.CreateCategory("MiscUtilities", "Misc Utilities");
		_prefEnabled       = _prefCategory.CreateEntry("FlightPushPull_Enabled", true, "Flight Push Pull");
		_prefWhileSwimming = _prefCategory.CreateEntry("FlightPushPull_Swimming", true, "Flight Push Pull Swimming");
		_prefWhileFloating = _prefCategory.CreateEntry("FlightPushPull_ZeroG", true, "Flight Push Pull Zero G");
		// Logger
		_logger = LoggerInstance;
		// Harmony patch
		IEnumerable<Type> types = typeof(Pickupable).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(Pickupable)));
		HarmonyMethod patch = new HarmonyMethod(typeof(FlightPushPullDisable).GetMethod(nameof(IsObjectPushPullAllowed)));
		foreach (Type type in types)
		{
			PropertyInfo prop = type.GetProperty("IsObjectPushPullAllowed");
			if (prop == null)
			{
				LoggerInstance.Warning("Cannot patch type '"+type.Name+"': missing property");
				continue;
			}
			MethodInfo method = HarmonyInstance.Patch(prop.GetGetMethod(true), postfix: patch);
			if (method == null)
			{
				LoggerInstance.Error("Failed to patch type '"+type.Name+"'");
			}
			else
			{
				LoggerInstance.Msg("Patched type '"+type.Name+"'");
			}
		}
	}

	// ReSharper disable once InconsistentNaming
	public static void IsObjectPushPullAllowed(ref bool __result)
	{
		try // Kafeijao mentioned doing a try/catch, and it sounded like a good idea, so I added it
		{
			if (!_prefEnabled.Value) return;
			if (PlayerSetup.Instance == null || PlayerSetup.Instance.CharacterController == null) return;
			bool inActivity = PlayerSetup.Instance.CharacterController.IsFlying();
			inActivity = inActivity || (PlayerSetup.Instance.CharacterController.IsSwimming() && _prefWhileSwimming.Value);
			inActivity = inActivity || (PlayerSetup.Instance.CharacterController.UseZeroGravityControls && _prefWhileFloating.Value);
			if (!inActivity) return;
			__result = false;
		}
		catch (Exception e)
		{
			_logger.Error(e.Message);
		}
	}
}
