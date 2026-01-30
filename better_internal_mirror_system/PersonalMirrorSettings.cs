using System;
using System.Diagnostics.CodeAnalysis;
using ABI_RC.Core.Savior;
using UnityEngine;

// Ignore ReSharper complaining about the optional values being assigned null by default. I want it EXPLICITLY DEFINED.

namespace better_internal_mirror_system;

public enum PickupStyle
{
	Standard,          // A standard CVR Pickup
	SmoothedLookAt     // Smoothed Pickup that always faces the users head
	// Smoothed        // A standard CVR Pickup with smoothing
	// SmoothedUpright // A standard CVR Pickup with smoothing that stays upright relative to the avatar
}

[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
public class PersonalMirrorSettings
{
	// Setting Reading
	internal static CVRSettings GameSettings => MetaPort.Instance.settings;
	
	public static bool PrefPlayspaceAnchor
	{
		get => GameSettings == null! || GameSettings.GetSettingsBool("PersonalMirrorPlayspaceAnchored"); // Default true
		set
		{
			if (GameSettings != null!)  GameSettings.SetSettingsBool("PersonalMirrorPlayspaceAnchored", value);
		}
	}
	public static bool PrefShowFrame
	{
		get => GameSettings == null! || GameSettings.GetSettingsBool("PersonalMirrorShowFrame"); // Default true
		set
		{
			if (GameSettings != null!) GameSettings.SetSettingsBool("PersonalMirrorShowFrame", value);
		}
	}
	public static bool PrefGrabbable
	{
		get => GameSettings == null! || GameSettings.GetSettingsBool("PersonalMirrorPickupable"); // Default true
		set
		{
			if (GameSettings != null!) GameSettings.SetSettingsBool("PersonalMirrorPickupable", value);
		}
	}
	public static float PrefTransparency
	{
		get => GameSettings!=null! ? GameSettings.GetSettingsFloat("PersonalMirrorMirrorTransparency") : 1.0f; // Default opaque
		set
		{
			if (GameSettings != null!) GameSettings.SetSettingsFloat("PersonalMirrorMirrorTransparency", Mathf.RoundToInt(value));
		}
	}
	public static float PrefSize
	{
		get => GameSettings!=null! ? GameSettings.GetSettingsFloat("PersonalMirrorMirrorSize") : 1.5f; // Default 1.5x
		set
		{
			if (GameSettings != null!) GameSettings.SetSettingsFloat("PersonalMirrorMirrorSize", value);
		}
	}
	public static float PrefDistance
	{
		get => GameSettings!=null! ? GameSettings.GetSettingsFloat("PersonalMirrorMirrorDistance") : 1.0f; // Default 1.0x
		set
		{
			if (GameSettings != null!) GameSettings.SetSettingsFloat("PersonalMirrorMirrorDistance", value);
		}
	}
	public static bool PrefAlignToView
	{
		get => GameSettings != null! && GameSettings.GetSettingsBool("PersonalMirrorAlignToView"); // Default false
		set
		{
			if (GameSettings != null!) GameSettings.SetSettingsBool("PersonalMirrorAlignToView", value);
		}
	}
	public static bool PrefAltPickup
	{
		get => GameSettings != null! && GameSettings.GetSettingsBool("PersonalMirrorAlternativePickup"); // Default false
		set
		{
			if (GameSettings != null!) GameSettings.SetSettingsBool("PersonalMirrorAlternativePickup", value);
		}
	}

	public static bool PrefShowWorld
	{
		get => BetterInternalMirrorMod.PrefShowWorld?.Value ?? true;
		set
		{
			if (BetterInternalMirrorMod.PrefShowWorld != null!) BetterInternalMirrorMod.PrefShowWorld.Value = value;
		}
	}
	public static bool PrefShowOthers
	{
		get => BetterInternalMirrorMod.PrefShowOthers?.Value ?? true;
		set
		{
			if (BetterInternalMirrorMod.PrefShowOthers != null!) BetterInternalMirrorMod.PrefShowOthers.Value = value;
		}
	}
	public static bool PrefShowSelf
	{
		get => BetterInternalMirrorMod.PrefShowSelf?.Value ?? true;
		set
		{
			if (BetterInternalMirrorMod.PrefShowSelf != null!) BetterInternalMirrorMod.PrefShowSelf.Value = value;
		}
	}
	public static bool PrefShowUI
	{
		get => BetterInternalMirrorMod.PrefShowUI?.Value ?? true;
		set
		{
			if (BetterInternalMirrorMod.PrefShowUI != null!) BetterInternalMirrorMod.PrefShowUI.Value = value;
		}
	}
	public static float PrefAspect
	{
		get => BetterInternalMirrorMod.PrefAspect?.Value ?? 1.0f;
		set
		{
			if (BetterInternalMirrorMod.PrefAspect != null!) BetterInternalMirrorMod.PrefAspect.Value = value;
		}
	}
	public static bool PrefShowInCamera
	{
		get => BetterInternalMirrorMod.PrefShowInCamera?.Value ?? true;
		set
		{
			if (BetterInternalMirrorMod.PrefShowInCamera != null!) BetterInternalMirrorMod.PrefShowInCamera.Value = value;
		}
	}
	
	// Global

	// This one doesn't need to be here but whatever
	public static Action<PickupStyle> OnPickupStyleChanged = _ => { };
	public static PickupStyle PickupStyle
	{
		get => PrefAltPickup ? PickupStyle.SmoothedLookAt : PickupStyle.Standard;
		set
		{
			PrefAltPickup = value != PickupStyle.Standard;
			OnPickupStyleChanged.Invoke(value);
		}
	}

	// This one doesn't need to be here but whatever
	public static Action<bool> OnShowInCameraChanged = _ => { };
	public static bool ShowInCamera
	{
		get => PrefShowInCamera;
		set
		{
			PrefShowInCamera = value;
			OnShowInCameraChanged.Invoke(value);
		}
	}

	private bool? _alignToView = null;
	public Action<bool> OnAlignToViewChanged = _ => { };
	public bool AlignToView
	{
		get => _alignToView ?? PrefAlignToView;
		set
		{
			_alignToView = value;
			OnAlignToViewChanged.Invoke(value);
		}
	}
	
	// Instance
	
	private bool? _playspaceAnchor = null;
	public Action<bool> OnPlayspaceAnchorChanged = _ => { };
	public bool PlayspaceAnchor
	{
		get => _playspaceAnchor ?? PrefPlayspaceAnchor;
		set
		{
			_playspaceAnchor = value;
			OnPlayspaceAnchorChanged.Invoke(value);
		}
	}
	
	private bool? _showFrame = null;
	public Action<bool> OnShowFrameChanged = _ => { };
	public bool ShowFrame
	{
		get => _showFrame ?? PrefShowFrame;
		set
		{
			_showFrame = value;
			OnShowFrameChanged.Invoke(value);
		}
	}
	
	private bool? _grabbable = null;
	public Action<bool> OnGrabbableChanged = _ => { };
	public bool Grabbable
	{
		get => _grabbable ?? PrefGrabbable;
		set
		{
			_grabbable = value;
			OnGrabbableChanged.Invoke(value);
		}
	}

	private bool? _showWorld = null;
	public Action<bool> OnShowWorldChanged = _ => { };
	public bool ShowWorld
	{
		get => _showWorld ?? PrefShowWorld;
		set
		{
			_showWorld = value;
			OnShowWorldChanged(value);
		}
	}

	private bool? _showOthers = null;
	public Action<bool> OnShowOthersChanged = _ => { };
	public bool ShowOthers
	{
		get => _showOthers ?? PrefShowOthers;
		set
		{
			_showOthers = value;
			OnShowOthersChanged(value);
		}
	}

	private bool? _showSelf = null;
	public Action<bool> OnShowSelfChanged = _ => { };
	public bool ShowSelf
	{
		get => _showSelf ?? PrefShowSelf;
		set
		{
			_showSelf = value;
			OnShowSelfChanged(value);
		}
	}

	private bool? _showUI = null;
	public Action<bool> OnShowUIChanged = _ => { };
	public bool ShowUI
	{
		get => _showUI ?? PrefShowUI;
		set
		{
			_showUI = value;
			OnShowUIChanged(value);
		}
	}

	private float? _transparency = null;
	private float? TransFloat => _transparency / 100f;
	public Action<float> OnTransparencyChanged = _ => { };
	public float Transparency
	{
		get => (_transparency ?? PrefTransparency) / 100f;
		set
		{
			_transparency = value * 100f;
			OnTransparencyChanged(value);
		}
	}

	private float? _size = null;
	public Action<float> OnSizeChanged = _ => { };
	public float Size
	{
		get => _size ?? PrefSize;
		set
		{
			_size = value;
			OnSizeChanged(value);
		}
	}

	private float? _aspect = null;
	public Action<float> OnAspectChanged = _ => { };
	public float Aspect
	{
		get => _aspect ?? PrefAspect;
		set
		{
			_aspect = value;
			OnAspectChanged(value);
		}
	}

	private float? _distance = null;
	public Action<float> OnDistanceChanged = _ => { };
	public float Distance
	{
		get => _distance ?? PrefDistance;
		set
		{
			_distance = value;
			OnDistanceChanged(value);
		}
	}

	public void Reset()
	{
		// Reset
		_alignToView = null;
		_playspaceAnchor = null;
		_showFrame = null;
		_grabbable = null;
		_showWorld = null;
		_showOthers = null;
		_showSelf = null;
		_showUI = null;
		_transparency = null;
		_size = null;
		_aspect = null;
		_distance = null;
		// Update prefs
		UpdatePrefs();
	}

	public void UpdatePrefs()
	{
		OnAlignToViewChanged.Invoke(AlignToView);
		OnPlayspaceAnchorChanged.Invoke(PlayspaceAnchor);
		OnShowFrameChanged.Invoke(ShowFrame);
		OnGrabbableChanged.Invoke(Grabbable);
		OnShowWorldChanged.Invoke(ShowWorld);
		OnShowOthersChanged.Invoke(ShowOthers);
		OnShowSelfChanged.Invoke(ShowSelf);
		OnShowUIChanged.Invoke(ShowUI);
		OnTransparencyChanged.Invoke(Transparency);
		OnSizeChanged.Invoke(Size);
		OnAspectChanged.Invoke(Aspect);
		OnDistanceChanged.Invoke(Distance);
		OnShowInCameraChanged.Invoke(ShowInCamera);
	}

	public void CopyFrom(PersonalMirrorSettings newSettings, bool withDefaults)
	{
		AlignToView     = withDefaults ? newSettings.AlignToView     : newSettings._alignToView     ?? AlignToView;
		PlayspaceAnchor = withDefaults ? newSettings.PlayspaceAnchor : newSettings._playspaceAnchor ?? PlayspaceAnchor;
		ShowFrame       = withDefaults ? newSettings.ShowFrame       : newSettings._showFrame       ?? ShowFrame;
		Grabbable       = withDefaults ? newSettings.Grabbable       : newSettings._grabbable       ?? Grabbable;
		ShowWorld       = withDefaults ? newSettings.ShowWorld       : newSettings._showWorld       ?? ShowWorld;
		ShowOthers      = withDefaults ? newSettings.ShowOthers      : newSettings._showOthers      ?? ShowOthers;
		ShowSelf        = withDefaults ? newSettings.ShowSelf        : newSettings._showSelf        ?? ShowSelf;
		ShowUI          = withDefaults ? newSettings.ShowUI          : newSettings._showUI          ?? ShowUI;
		Transparency    = withDefaults ? newSettings.Transparency    : newSettings.TransFloat       ?? Transparency;
		Size            = withDefaults ? newSettings.Size            : newSettings._size            ?? Size;
		Aspect          = withDefaults ? newSettings.Aspect          : newSettings._aspect          ?? Aspect;
		Distance        = withDefaults ? newSettings.Distance        : newSettings._distance        ?? Distance;
		// Update prefs
		UpdatePrefs();
	}

	public static void SetPrefs(PersonalMirrorSettings newSettings, bool withDefaults, PersonalMirrorSettings? instance)
	{
		PrefAlignToView     = withDefaults ? newSettings.AlignToView     : newSettings._alignToView     ?? PrefAlignToView;
		PrefPlayspaceAnchor = withDefaults ? newSettings.PlayspaceAnchor : newSettings._playspaceAnchor ?? PrefPlayspaceAnchor;
		PrefShowFrame       = withDefaults ? newSettings.ShowFrame       : newSettings._showFrame       ?? PrefShowFrame;
		PrefGrabbable       = withDefaults ? newSettings.Grabbable       : newSettings._grabbable       ?? PrefGrabbable;
		PrefShowWorld       = withDefaults ? newSettings.ShowWorld       : newSettings._showWorld       ?? PrefShowWorld;
		PrefShowOthers      = withDefaults ? newSettings.ShowOthers      : newSettings._showOthers      ?? PrefShowOthers;
		PrefShowSelf        = withDefaults ? newSettings.ShowSelf        : newSettings._showSelf        ?? PrefShowSelf;
		PrefShowUI          = withDefaults ? newSettings.ShowUI          : newSettings._showUI          ?? PrefShowUI;
		PrefTransparency    = withDefaults ? newSettings.Transparency    : newSettings.TransFloat       ?? PrefTransparency;
		PrefSize            = withDefaults ? newSettings.Size            : newSettings._size            ?? PrefSize;
		PrefAspect          = withDefaults ? newSettings.Aspect          : newSettings._aspect          ?? PrefAspect;
		PrefDistance        = withDefaults ? newSettings.Distance        : newSettings._distance        ?? PrefDistance;
		// Update prefs
		instance?.UpdatePrefs();
	}
}

public class PersonalMirrorPreset : PersonalMirrorSettings
{
	public readonly string Name;
	public readonly string Icon;

	public PersonalMirrorPreset(string name, string? icon=null)
	{
		Name = name;
		Icon = icon ?? "Default";
	}
}

[SuppressMessage("ReSharper", "UnusedType.Global")]
[SuppressMessage("ReSharper", "UnusedMember.Local")]
public static class PersonalMirrorPresets
{
	public static readonly PersonalMirrorPreset Default = new("Default")
	{
		AlignToView = false,
		ShowFrame = true,
		Grabbable = true,
		ShowWorld = true,
		ShowOthers = true,
		ShowSelf = true,
		ShowUI = false,
		Transparency = 1.0f,
		Size = 1.5f,
		Aspect = 1.0f,
		Distance = 1.0f,
	};
	
	public static readonly PersonalMirrorPreset Mini = new("Mini")
	{
		AlignToView = true, // Spawn in front of the face 
		ShowFrame = true,   // We want the frame
		Grabbable = true,   // We want it movable
		Size = 0.5f,        // Smallest size
		Aspect = 1.0f,      // 1:1 aspect
		Distance = 0.6f,    // Closer than normal
	};

	public static readonly PersonalMirrorPreset FullLength = new("Full Length")
	{
		AlignToView = false,    // Spawn vertically aligned
		ShowFrame = true,       // We want the frame
		Size = 1.5f,            // Standard size
		Aspect = 2.0f,          // 1:2 aspect (tall)
		Distance = 1.0f,        // Standard distance
	};
}
