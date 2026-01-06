using ABI_RC.Core.Savior;
using ABI_RC.Systems.GameEventSystem;
using MelonLoader;

namespace hidden_mic;

public class HiddenMicMod : MelonMod
{
    // Mod settings
    private static MelonPreferences_Category _prefCategory = null!;
    private static MelonPreferences_Entry<bool> _prefEnabled = null!;
    
	public override void OnInitializeMelon()
	{
		// Create settings
        _prefCategory = MelonPreferences.CreateCategory("HiddenMicIndicator", "Hidden Mic Indicator");
        _prefEnabled = _prefCategory.CreateEntry("Enabled", true);
        // Link events
		CVRGameEventSystem.Microphone.OnMute.AddListener(OnMicrophoneMute);
		CVRGameEventSystem.Microphone.OnUnmute.AddListener(OnMicrophoneUnmute);
	}

	private static void OnMicrophoneMute()
	{
		MetaPort.Instance.settings.SetSettingsBool("HUDCustomizationMicrophone", true); // Show while muted
	}

	private static void OnMicrophoneUnmute()
	{
		if (_prefEnabled.Value)
			MetaPort.Instance.settings.SetSettingsBool("HUDCustomizationMicrophone", false); // Hide while unmuted
	}
}
