using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using ABI_RC.Core.InteractionSystem;
using ABI_RC.Core.UI.UIRework;
using HarmonyLib;
using MelonLoader;

// ReSharper disable SuggestVarOrType_BuiltInTypes
// ReSharper disable SuggestVarOrType_SimpleTypes

namespace menu_extensions;

public class MenuExtensionMod : MelonMod
{
	private static readonly HttpClient HttpClient = new(){BaseAddress = new Uri("https://api.chilloutvr.net")};
	
	private static readonly Dictionary<string, string> CustomMenuSettings = new();

	private static MelonLogger.Instance _modLogger = null!;
	private static MelonPreferences_Category _prefCategory = null!;
	private static MelonPreferences_Entry<bool> _prefDebugLogging = null!;
	
	public override void OnInitializeMelon()
	{
		// Config stuff
		_prefCategory = MelonPreferences.CreateCategory("MenuExtensions", "Menu Extensions");
		_prefDebugLogging = _prefCategory.CreateEntry("DebugLogging", false, "Debug Logging");
		// Logger
		_modLogger = LoggerInstance;
		// Load saved settings
		if (!System.IO.File.Exists("UserData/CustomMenuOptions.txt"))
		{
			// Create an empty file.
			System.IO.File.WriteAllText("UserData/CustomMenuOptions.txt", "");
			return;
		}
		try
		{
			string[] lines = System.IO.File.ReadAllLines("UserData/CustomMenuOptions.txt");
			foreach (string line in lines)
			{
				string[] split = line.Split("=", 2);
				if (split.Length == 2)
				{
					CustomMenuSettings[split[0]] = split[1];
				}
			}
		}
		catch (Exception ex)
		{
			_modLogger.Warning("Failed to load custom menu options: " + ex);
		}
	}
	
	// CoHTML inputs
	private delegate void DualStringDelegate(string setting, string fallback);
	
	private static void LoadCustomSetting(string setting, string fallback)
	{
		if (_prefDebugLogging.Value) _modLogger.Msg("LoadCustomSetting("+setting+", "+fallback+") = "+CustomMenuSettings.GetValueOrDefault(setting, fallback));
		if (ViewManager.Instance == null || ViewManager.Instance.cohtmlView == null || ViewManager.Instance.cohtmlView.View == null) return;
		ViewManager.Instance.cohtmlView.View.TriggerEvent("CustomSettingLoaded", setting, CustomMenuSettings.GetValueOrDefault(setting, fallback));
	}
	
	private  static void SaveCustomSetting(string setting, string value)
	{
		CustomMenuSettings[setting] = value;
		string text = CustomMenuSettings.Aggregate("", (current, pair) => current + pair.Key + "=" + pair.Value + "\n");
		System.IO.File.WriteAllText("UserData/CustomMenuOptions.txt", text);
		LoadCustomSetting(setting, value);
	}
	
	// Hooks
	private static async void LoadUserStats()
	{
		try
		{
			// ReSharper disable once StringLiteralTypo
			using HttpResponseMessage response = await HttpClient.GetAsync("/1/public/userstats");
			string jsonResponse = await response.EnsureSuccessStatusCode().Content.ReadAsStringAsync();
			ViewManager.Instance.cohtmlView.View.TriggerEvent<string>("UserStatsLoaded", jsonResponse);
		}
		catch (Exception e)
		{
			_modLogger.Error(e);
		}
	}

	[HarmonyPatch]
	internal class ViewManagerExtensions
	{
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ViewManager), nameof(ViewManager.GetFilteredWorldsCoroutinePaged))]
		public static void GetFilteredWorldsCoroutinePaged(ref string category)
		{
			if (ViewManager.Instance.IsReady)
			{
				// TODO Perform online users request
				LoadUserStats();
			}
		}

		[HarmonyPostfix]
		[HarmonyPatch(typeof(CVRUIManagerBase), "OnReadyForBindings")]
		// ReSharper disable once InconsistentNaming
		public static void OnReadyForBindings(ref CVRUIManagerBase __instance)
		{
			__instance.cohtmlView.View.BindCall("LoadCustomSetting", new DualStringDelegate(LoadCustomSetting));
			__instance.cohtmlView.View.BindCall("SaveCustomSetting", new DualStringDelegate(SaveCustomSetting));
		}
	}
}
