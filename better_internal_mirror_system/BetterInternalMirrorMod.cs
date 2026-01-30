using System;
using System.Reflection;
using ABI_RC.Core.Player;
using HarmonyLib;
using MelonLoader;

// ReSharper disable RedundantLambdaParameterType

[assembly: MelonInfo(typeof(better_internal_mirror_system.BetterInternalMirrorMod), "Better Internal Mirror", "2.0.1", "MagicCraftMaster")]
[assembly: MelonGame("ChilloutVR", "ChilloutVR")]

namespace better_internal_mirror_system;

public class BetterInternalMirrorMod : MelonMod
{
	private static MelonLogger.Instance _logger = null!;
	private static MelonPreferences_Category _prefCategory = null!;
	private static MelonPreferences_Entry<bool> _prefEnabled = null!;
	private static MelonPreferences_Entry<bool> _prefReplace = null!;
	private static MelonPreferences_Entry<bool> _prefShowWorld = null!;
	private static MelonPreferences_Entry<bool> _prefShowOthers = null!;
	private static MelonPreferences_Entry<bool> _prefShowSelf = null!;
	private static MelonPreferences_Entry<bool> _prefShowUI = null!;
	private static MelonPreferences_Entry<float> _prefAspect = null!;
	private static MelonPreferences_Entry<bool> _prefShowInCamera = null!;
	
	public static MelonLogger.Instance? Logger => _logger != null! ? _logger : null;
	public static MelonPreferences_Entry<bool>? PrefEnabled => _prefEnabled != null! ? _prefEnabled : null;
	public static MelonPreferences_Entry<bool>? PrefReplace => _prefReplace != null! ? _prefReplace : null;
	public static MelonPreferences_Entry<bool>? PrefShowWorld => _prefShowWorld != null! ? _prefShowWorld : null;
	public static MelonPreferences_Entry<bool>? PrefShowOthers => _prefShowOthers != null! ? _prefShowOthers : null;
	public static MelonPreferences_Entry<bool>? PrefShowSelf => _prefShowSelf != null! ? _prefShowSelf : null;
	public static MelonPreferences_Entry<bool>? PrefShowUI => _prefShowUI != null! ? _prefShowUI : null;
	public static MelonPreferences_Entry<float>? PrefAspect => _prefAspect != null! ? _prefAspect : null;
	public static MelonPreferences_Entry<bool>? PrefShowInCamera => _prefShowInCamera != null! ? _prefShowInCamera : null;

	public override void OnInitializeMelon()
	{
		// Logger
		_logger = LoggerInstance;
		// Preferences
		_prefCategory = MelonPreferences.CreateCategory("BetterInternalMirror", "Better Internal Mirror");
		_prefEnabled = _prefCategory.CreateEntry("Enabled", true);
		_prefReplace = _prefCategory.CreateEntry("Replace", true);
		_prefShowWorld = _prefCategory.CreateEntry("ShowWorld", true, "Show World");
		_prefShowOthers = _prefCategory.CreateEntry("ShowOthers", true, "Show Others");
		_prefShowSelf = _prefCategory.CreateEntry("ShowSelf", true, "Show Self");
		_prefShowUI = _prefCategory.CreateEntry("ShowUI", true, "Show UI");
		_prefAspect = _prefCategory.CreateEntry("Aspect", 1.0f);
		_prefShowInCamera = _prefCategory.CreateEntry("ShowInCamera", true, "Show In Camera");
		// Hide shit
		_prefShowWorld.IsHidden = true;
		_prefShowOthers.IsHidden = true;
		_prefShowSelf.IsHidden = true;
		_prefShowUI.IsHidden = true;
		_prefAspect.IsHidden = true;
		_prefShowInCamera.IsHidden = true;
		// Toggle vanilla & mod vis
		_prefReplace.OnEntryValueChanged.Subscribe((bool _, bool value) => PersonalMirrorMenuController.SetVanillaCategoryHidden(value));
		_prefEnabled.OnEntryValueChanged.Subscribe((bool _, bool value) => PersonalMirrorMenuController.SetModCategoryHidden(value));
		// Harmony Patches
		HarmonyInstance.Patch(typeof(PersonalMirror).GetMethod(nameof(PersonalMirror.SetupUI)), postfix: new HarmonyMethod(typeof(BetterInternalMirrorMod).GetMethod(nameof(PersonalMirror_SetupUI), BindingFlags.NonPublic | BindingFlags.Static)));
		HarmonyInstance.Patch(typeof(PersonalMirror).GetMethod(nameof(PersonalMirror.SetupMirror)), postfix: new HarmonyMethod(typeof(BetterInternalMirrorMod).GetMethod(nameof(PersonalMirror_SetupMirror), BindingFlags.NonPublic | BindingFlags.Static)));
	}

	private static void PersonalMirror_SetupUI()
	{
		try
		{
			PersonalMirrorMenuController.HackGameInternals();
			PersonalMirrorMenuController.SetupUI();
			PersonalMirrorMenuController.SetVanillaCategoryHidden(_prefReplace.Value);
			PersonalMirrorMenuController.SetModCategoryHidden(_prefEnabled.Value);
		}
		catch (Exception e)
		{
			Logger?.Error(e.Message);
		}
	}

	private static void PersonalMirror_SetupMirror()
	{
		try
		{
			PersonalMirrorManager.HackVanillaMirror();
		}
		catch (Exception e)
		{
			Logger?.Error(e.Message);
		}
	}
}
