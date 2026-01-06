using System;
using System.Collections.Generic;
using System.Reflection;
using ABI_RC.Core.Savior;
using UnityEngine;

// ReSharper disable SuggestVarOrType_BuiltInTypes
// ReSharper disable SuggestVarOrType_SimpleTypes
// ReSharper disable SuggestVarOrType_Elsewhere
// ReSharper disable RedundantDefaultMemberInitializer

namespace better_internal_mirror_system;

public static class PersonalMirrorManager
{
	// Instance management

	// ReSharper disable once CollectionNeverUpdated.Local
	private static readonly List<PersonalMirrorInstance> Instances = new();

	// ReSharper disable once FieldCanBeMadeReadOnly.Local
	// ReSharper disable once ConvertToConstant.Local
	private static int _editingInstance = 0;

	private static bool EditingMain => _editingInstance == 0;
	
	private static PersonalMirrorInstance MainInstance => Instances[0]; // Shortcut

	private static PersonalMirrorInstance? EditingInstance => Instances[_editingInstance]; // Shortcut

	public static void SetMainMirrorVisible(bool value)
	{
		MainInstance.Settings.Reset(); // This just resets to the saved values
		MainInstance.gameObject.SetActive(value);
		if (!value) return;
		MainInstance.ApplySpawnPosition();
		//PersonalMirrorMenuController.ShowLine(MainInstance.gameObject); // Debug used to make sure the line works
	}

	public static void SetMiniMirrorVisible(bool value = true)
	{
		MainInstance.Settings.Reset(); // This just resets to the saved values
		MainInstance.gameObject.SetActive(value);
		if (!value) return;
		MainInstance.Settings.CopyFrom(PersonalMirrorPresets.Mini, false);
		MainInstance.ApplySpawnPosition();
		PersonalMirrorMenuController.DisplayMirrorVisible(value);
	}

	public static void SetMirrorPicking(bool value)
	{
		foreach (PersonalMirrorInstance inst in Instances)
		{
			inst.SetPickingEnabled(value);
		}
	}

	public static void PickMirror(PersonalMirrorInstance inst)
	{
		int index = Instances.IndexOf(inst);
		if (index < 0) return;
		_editingInstance = index;
		PersonalMirrorMenuController.ShowLine(inst.gameObject);
	}

	public static void CreateInstance(PersonalMirrorPreset? preset)
	{
		// The below code is all a bit hacky because I'm adding a custom component instead of replacing the original because it felt easier
		// Code modified from PersonalMirror.SetupMirror
		GameObject go = UnityEngine.Object.Instantiate(MetaPort.Instance.personalMirrorPrefab);
		UnityEngine.Object.DontDestroyOnLoad(go);
		// Custom Modifications
		PersonalMirrorInstance inst = go.AddComponent<PersonalMirrorInstance>();
		if (preset != null) inst.Settings.CopyFrom(preset, false);
		Instances.Add(inst);
		_editingInstance = Instances.Count - 1;
		PersonalMirrorMenuController.DisplaySettings(inst.Settings, false);
	}

	public static void DeleteInstance()
	{
		if (EditingMain) // If reserved (mini will be here if I make it unique)
		{
			EditingInstance?.gameObject.SetActive(false);
		}
		else
		{
			UnityEngine.Object.Destroy(Instances[_editingInstance]);
			Instances.RemoveAt(_editingInstance);
			_editingInstance -= 1; // This should always result in a valid index as 0 is reserved and will never delete
		}
	}

	public static void DeleteAllInstances()
	{
		int length = Instances.Count;
		while (length-- > 0)
		{
			_editingInstance = length;
			if (length > 1)
			{
				DeleteInstance();
			}
			else
			{
				EditingInstance?.gameObject.SetActive(false);
			}
		}
	}

	public static void SetupPersistantMirrors()
	{
		// Init main mirror
		if (Instances.Count < 1) return; // Hack to prevent making the mini mirror the base mirror (Only used for the mod as a proper native wouldn't need this)
		// Init mini mirror
		CreateInstance(PersonalMirrorPresets.Mini);
	}
	
	// Mod hacks

	internal static void HackVanillaMirror()
	{
		try
		{
			FieldInfo? field = typeof(ABI_RC.Core.Player.PersonalMirror).GetField("personalMirror", BindingFlags.NonPublic | BindingFlags.Static);
			if (field == null) throw new Exception("Failed to get field");
			GameObject go = (GameObject)field.GetValue(null);
			PersonalMirrorInstance inst = go.AddComponent<PersonalMirrorInstance>();
			Instances.Add(inst);
		}
		catch (Exception e)
		{
			BetterInternalMirrorMod.Logger?.Error(e.Message);
		}
	}
	
	// Actual driven values

	public static void SetPickupStyle(PickupStyle style)
	{
		PersonalMirrorSettings.PickupStyle = style;
	}

	public static void SetAlignToView(bool value)
	{
		if (EditingInstance == null) return;
		if (EditingMain) // When editing main mirror overwrite pref instead
		{ 
			PersonalMirrorSettings.PrefAlignToView = value;
			EditingInstance.Settings.OnAlignToViewChanged.Invoke(value); // Invoke setting change action
		}
		else
			EditingInstance.Settings.AlignToView = value;
		EditingInstance.ApplySpawnPosition();
	}

	public static void SetPlayspaceAnchor(bool value)
	{
		if (EditingInstance == null) return;
		if (EditingMain) // When editing main mirror overwrite pref instead
		{ 
			PersonalMirrorSettings.PrefPlayspaceAnchor = value;
			EditingInstance.Settings.OnPlayspaceAnchorChanged.Invoke(value); // Invoke setting change action
		}
		else
			EditingInstance.Settings.PlayspaceAnchor = value;
	}

	public static void SetShowFrame(bool value)
	{
		if (EditingInstance == null) return;
		if (EditingMain) // When editing main mirror overwrite pref instead
		{ 
			PersonalMirrorSettings.PrefShowFrame = value;
			EditingInstance.Settings.OnShowFrameChanged.Invoke(value); // Invoke setting change action
		}
		else
			EditingInstance.Settings.ShowFrame = value;
	}

	public static void SetGrabbable(bool value)
	{
		if (EditingInstance == null) return;
		if (EditingMain) // When editing main mirror overwrite pref instead
		{ 
			PersonalMirrorSettings.PrefGrabbable = value;
			EditingInstance.Settings.OnGrabbableChanged.Invoke(value); // Invoke setting change action
		}
		else
			EditingInstance.Settings.Grabbable = value;
	}

	public static void SetShowWorld(bool value)
	{
		if (EditingInstance == null) return;
		if (EditingMain) // When editing main mirror overwrite pref instead
		{ 
			PersonalMirrorSettings.PrefShowWorld = value;
			EditingInstance.Settings.OnShowWorldChanged.Invoke(value); // Invoke setting change action
		}
		else
			EditingInstance.Settings.ShowWorld = value;
	}

	public static void SetShowOthers(bool value)
	{
		if (EditingInstance == null) return;
		if (EditingMain) // When editing main mirror overwrite pref instead
		{ 
			PersonalMirrorSettings.PrefShowOthers = value;
			EditingInstance.Settings.OnShowOthersChanged.Invoke(value); // Invoke setting change action
		}
		else
			EditingInstance.Settings.ShowOthers = value;
	}

	public static void SetShowSelf(bool value)
	{
		if (EditingInstance == null) return;
		if (EditingMain) // When editing main mirror overwrite pref instead
		{ 
			PersonalMirrorSettings.PrefShowSelf = value;
			EditingInstance.Settings.OnShowSelfChanged.Invoke(value); // Invoke setting change action
		}
		else
			EditingInstance.Settings.ShowSelf = value;
	}

	public static void SetShowUI(bool value)
	{
		if (EditingInstance == null) return;
		if (EditingMain) // When editing main mirror overwrite pref instead
		{ 
			PersonalMirrorSettings.PrefShowUI = value;
			EditingInstance.Settings.OnShowUIChanged.Invoke(value); // Invoke setting change action
		}
		else
			EditingInstance.Settings.ShowUI = value;
	}

	public static void SetTransparency(float value)
	{
		if (EditingInstance == null) return;
		if (EditingMain) // When editing main mirror overwrite pref instead
		{ 
			PersonalMirrorSettings.PrefTransparency = value;
			EditingInstance.Settings.OnTransparencyChanged.Invoke(value); // Invoke setting change action
		}
		else
			EditingInstance.Settings.Transparency = value;
	}

	public static void SetSize(float value)
	{
		if (EditingInstance == null) return;
		if (EditingMain) // When editing main mirror overwrite pref instead
		{ 
			PersonalMirrorSettings.PrefSize = value;
			EditingInstance.Settings.OnSizeChanged.Invoke(value); // Invoke setting change action
		}
		else
			EditingInstance.Settings.Size = value;
	}

	public static void SetAspect(float value)
	{
		if (EditingInstance == null) return;
		if (EditingMain) // When editing main mirror overwrite pref instead
		{ 
			PersonalMirrorSettings.PrefAspect = value;
			EditingInstance.Settings.OnAspectChanged.Invoke(value); // Invoke setting change action
		}
		else
			EditingInstance.Settings.Aspect = value;
	}

	public static void SetDistance(float value)
	{
		if (EditingInstance == null) return;
		if (EditingMain) // When editing main mirror overwrite pref instead
		{ 
			PersonalMirrorSettings.PrefDistance = value;
			EditingInstance.Settings.OnDistanceChanged.Invoke(value); // Invoke setting change action
		}
		else
			EditingInstance.Settings.Distance = value;
	}

	public static void SetShowInCamera(bool value)
	{
		PersonalMirrorSettings.ShowInCamera = value;
	}

	// Preset fun

	public static void ApplyPreset(PersonalMirrorPreset preset, bool temp)
	{
		// ReSharper disable once ConvertIfStatementToSwitchStatement
		if (EditingMain && !temp)
			PersonalMirrorSettings.SetPrefs(preset, false, EditingInstance?.Settings);
		else if (EditingInstance != null)
			EditingInstance.Settings.CopyFrom(preset, false);
	}
}
