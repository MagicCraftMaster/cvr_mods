using ABI_RC.Core.Player;
using ABI_RC.Core.Savior;
using HarmonyLib;
using MelonLoader;

// ReSharper disable SuggestVarOrType_BuiltInTypes
// ReSharper disable SuggestVarOrType_SimpleTypes
// ReSharper disable SuggestVarOrType_Elsewhere

namespace fbt_animation_auto_switch;

public class FullBodyAnimAutoSwitch : MelonMod
{
	// Mod settings
	private static MelonPreferences_Category _prefCategory = null!;
	private static MelonPreferences_Entry<bool> _prefEnabled = null!;
	private static MelonPreferences_Entry<float> _prefTriggerAt = null!;
	private static MelonPreferences_Entry<bool> _prefDisableInSeats = null!;
	// Logger
	private static MelonLogger.Instance _logger = null!;

	public override void OnInitializeMelon()
	{
		// Config stuff
		_prefCategory = MelonPreferences.CreateCategory("MiscUtilities", "Misc Utilities");
		_prefEnabled = _prefCategory.CreateEntry("FBTAutoSwitch_Enabled", true, "FBT Auto Switch");
		_prefTriggerAt = _prefCategory.CreateEntry("FBTAutoSwitch_TriggerBelow", 0.75f, "FBT Auto Switch Trigger Below");
		_prefDisableInSeats = _prefCategory.CreateEntry("FBTAutoSwitch_DisableInSeats", true, "FBT Auto Switch Disable In Seats");
		// Logger
		_logger = LoggerInstance;
		// Harmony patch
		HarmonyMethod patch = new HarmonyMethod(typeof(FullBodyAnimAutoSwitch).GetMethod(nameof(CVRSettings_GetSettingsBool)));
		HarmonyInstance.Patch(typeof(CVRSettings).GetMethod("GetSettingsBool"), postfix: patch);
	}

	// ReSharper disable once InconsistentNaming
	public static void CVRSettings_GetSettingsBool(ref bool __result, ref string name)
	{
		try // Kafeijao mentioned doing a try/catch, and it sounded like a good idea, so I added it
		{
			// Don't override if the mod is disabled, or the setting is wrong
			if (!_prefEnabled.Value || name != "GeneralEnableRunningAnimationFullBody") return;
			if (PlayerSetup.Instance == null || PlayerSetup.Instance.CharacterController == null) return;
			bool belowThreshold = _prefTriggerAt.Value >= PlayerSetup.Instance.CharacterController.AvatarUpright;
			bool seated = PlayerSetup.Instance.CharacterController.IsSitting();
			// Override if below threshold and seat disable is off or not in a seat
			if (belowThreshold && (!_prefDisableInSeats.Value || (_prefDisableInSeats.Value && !seated)))
				__result = false;
		}
		catch (Exception e)
		{
			_logger.Error(e.Message);
		}
	}
}
