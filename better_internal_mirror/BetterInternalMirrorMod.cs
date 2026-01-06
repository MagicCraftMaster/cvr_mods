using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using ABI_RC.Core.Player;
using ABI_RC.Core.Savior;
using ABI_RC.Systems.UI.UILib.UIObjects;
using ABI_RC.Systems.UI.UILib.UIObjects.Components;
using HarmonyLib;
using MelonLoader;
using UnityEngine;

// ReSharper disable SuggestVarOrType_BuiltInTypes
// ReSharper disable SuggestVarOrType_SimpleTypes
// ReSharper disable SuggestVarOrType_Elsewhere
// ReSharper disable RedundantDefaultMemberInitializer

[assembly: MelonInfo(typeof(better_internal_mirror.BetterInternalMirrorMod), "Better Internal Mirror", "1.0.0", "MagicCraftMaster")]
[assembly: MelonGame("ChilloutVR", "ChilloutVR")]

namespace better_internal_mirror;

public class BetterInternalMirrorMod : MelonMod
{
	private const string ModName = "BetterInternalMirrorMod";

	private static Page _cvrUtilsPage = null!;
	// Main Menu Entries
	private static Category     _customMenu = null!;
	private static ToggleButton _mirrorToggle = null!;
	private static Button       _miniMirror = null!;
	private static Page         _pageConfigure = null!;
	// Instance Entries
	private static Category     _mirrorOptions = null!;
	private static ToggleButton _togglePlayspaceAnchor = null!;
	private static ToggleButton _toggleShowFrame = null!;
	private static ToggleButton _togglePickupable = null!;
	private static Button       _deleteMirror = null!;
	private static ToggleButton _toggleShowWorld = null!;
	private static ToggleButton _toggleShowOthers = null!;
	private static ToggleButton _toggleShowSelf = null!;
	private static ToggleButton _toggleShowUI = null!;
	private static SliderFloat  _sliderTransparency = null!;
	private static SliderFloat  _sliderSize = null!;
	private static SliderFloat  _sliderAspect = null!;
	// Preset Category
	private static Category     _catPresets = null!;
	private static Button       _setDefault = null!;
	private static Button       _setMini = null!;
	private static Button       _setFullLength = null!;
	// Global Entries
	private static Category     _globalOptions = null!;
	private static ToggleButton _toggleAlignToView = null!; 
	private static ToggleButton _toggleAlternatePickup = null!;
	private static Button       _spawnMirror = null!;
	private static Button       _deleteMirrors = null!;
	private static SliderFloat  _sliderDistance = null!;
	// Presets Entries
	//private static Page _pagePresets = null!;
	
	private static void SetupUI()
	{
		if (_customMenu != null!) return;
		const string basePath = "ChilloutVR_Data/StreamingAssets/Cohtml/UIResources/GameUI/UILib/Images";
		try
		{
			if (!Directory.Exists($"{basePath}/{ModName}"))
			{
				Directory.CreateDirectory($"{basePath}/{ModName}");
				File.Copy($"{basePath}/CVRUILib/PortableMirror.png", $"{basePath}/{ModName}/PortableMirror.png");
				File.Copy($"{basePath}/CVRUILib/SettingsCog.png", $"{basePath}/{ModName}/SettingsCog.png");
				File.Copy($"{basePath}/CVRUILib/Trash.png", $"{basePath}/{ModName}/Trash.png");
			}
		}
		catch (Exception)
		{
			// ignored because I don't care. It's an EXAMPLE.
		}
		// Menu stuff
		CVRSettings settings = MetaPort.Instance.settings;
		_cvrUtilsPage = Page.GetOrCreatePage("CVRUILib", "CVRUtils", true, "CVRUtilsIcon");
		// Get rid of the original menu
		// Build custom menu elements
		_customMenu    = _cvrUtilsPage.AddCategory("Better Personal Mirror", ModName);
		_mirrorToggle  = _customMenu.AddToggle("Show Mirror", "Toggles the personal mirror on or off.", false);
		//_mirrorToggle.OnValueUpdated += PersonalMirror.ToggleMirror;
		//_mirrorToggle.OnValueUpdated += ToggleMirror;
		_miniMirror    = _customMenu.AddButton("Mini Mirror", "PortableMirror", "Make the main mirror mini");
		//_miniMirror.OnPress = ShowMiniMirror;
		_pageConfigure = _customMenu.AddPage("Configure", "SettingsCog", "Opens the mirror configuration page.", ModName);
		// Build Configure menu elements
		_pageConfigure.MenuTitle = "Configure Mirror";
		_mirrorOptions         = _pageConfigure.AddCategory(categoryName: "Configure Mirror", modName: ModName, showHeader: false, canCollapse: false, collapsed: false);
		_togglePlayspaceAnchor = _mirrorOptions.AddToggle("Playspace Anchored", "Anchors the mirror to your playspace.", settings.GetSettingsBool("PersonalMirrorPlayspaceAnchored"));
		//_togglePlayspaceAnchor.OnValueUpdated += PersonalMirror.ToggleAnchor;
		_toggleShowFrame       = _mirrorOptions.AddToggle("Show Frame", "Toggles the mirror frame visibility.", settings.GetSettingsBool("PersonalMirrorShowFrame"));
		//_toggleShowFrame.OnValueUpdated += PersonalMirror.ToggleShowFrame;
		_togglePickupable      = _mirrorOptions.AddToggle("Pickupable", "Allows the mirror to be picked up.", settings.GetSettingsBool("PersonalMirrorPickupable"));
		//_togglePickupable.OnValueUpdated += PersonalMirror.TogglePickup;
		_deleteMirror          = _mirrorOptions.AddButton("Delete Mirror", "Trash", "Delete this mirror");
		_deleteMirror.Disabled = true;
		_toggleShowWorld       = _mirrorOptions.AddToggle("Show World", "Toggles the world reflection.", true);
		//_toggleShowWorld.OnValueUpdated += ToggleShowWorld;
		_toggleShowOthers      = _mirrorOptions.AddToggle("Show Others", "Toggles showing other avatars.", true);
		//_toggleShowOthers.OnValueUpdated += ToggleShowOthers;
		_toggleShowSelf        = _mirrorOptions.AddToggle("Show Self", "Toggles showing your avatar.", true);
		//_toggleShowSelf.OnValueUpdated += ToggleShowSelf;
		_toggleShowUI          = _mirrorOptions.AddToggle("Show UI", "Toggles showing UI.", false);
		//_toggleShowUI.OnValueUpdated += ToggleShowUI;
		_sliderTransparency    = _mirrorOptions.AddSlider("Mirror Transparency", "Adjusts the transparency of the mirror when in transparent mode.", settings.GetSettingsFloat("PersonalMirrorMirrorTransparency"), 5f, 100f, 0, 100f, true);
		//_sliderTransparency.OnValueUpdated += PersonalMirror.OnTransparencySliderChanged;
		_sliderSize            = _mirrorOptions.AddSlider("Mirror Size", "Adjusts the size of the mirror.", settings.GetSettingsFloat("PersonalMirrorMirrorSize"), 0.5f, 5f, 1, 1.5f, true);
		//_sliderSize.OnValueUpdated += PersonalMirror.OnSizeSliderChanged;
		_sliderAspect          = _mirrorOptions.AddSlider("Mirror Aspect", "Adjusts the aspect ratio of the mirror.", 1.0f, 0.25f, 4.0f, 2, 1.0f, true);
		//_sliderAspect.OnValueUpdated += OnAspectSliderChanged;
		// Build presets category
		_catPresets            = _pageConfigure.AddCategory(categoryName: "Presets", modName: ModName, showHeader: true, canCollapse: true, collapsed: false);
		_setDefault            = _catPresets.AddButton("Default", "PortableMirror", "Make the main mirror default size.");
		//_setDefault.OnPress += ResetMirrorSize;
		_setMini               = _catPresets.AddButton("Mini", "PortableMirror", "Make the main mirror mini.");
		//_setMini.OnPress += ShowMiniMirror;
		_setFullLength         = _catPresets.AddButton("Full Length", "PortableMirror", "Make the main mirror full length.");
		//_setFullLength.OnPress += ShowFullLengthMirror;
		// Build global settings
		_globalOptions         = _pageConfigure.AddCategory(categoryName: "Global Settings", modName: ModName, showHeader: true, canCollapse: true, collapsed: false);
		_toggleAlignToView     = _globalOptions.AddToggle("Align To View", "Aligns the mirror to your view direction when toggled.", settings.GetSettingsBool("PersonalMirrorAlignToView"));
		//_toggleAlignToView.OnValueUpdated += ToggleAlignToView;
		_toggleAlternatePickup = _globalOptions.AddToggle("Alternative Pickup", "Enables an alternative method to pick up the mirror.", settings.GetSettingsBool("PersonalMirrorAlternativePickup"));
		//_toggleAlternatePickup.OnValueUpdated += PersonalMirror.ToggleAlternativePickup;
		_spawnMirror = _globalOptions.AddButton("Spawn Portable Mirror", "PortableMirror", "Spawns a portable mirror.");
		_spawnMirror.Disabled = true;
		_deleteMirrors = _globalOptions.AddButton("Clear All Mirrors", "Trash", "Delete all spawned portable mirrors");
		_deleteMirrors.Disabled = true;
		_sliderDistance        = _globalOptions.AddSlider("Mirror Distance", "Adjusts the distance of the mirror from you.", settings.GetSettingsFloat("PersonalMirrorMirrorDistance"), 0.1f, 3f, 1, 1f, true);
		//_sliderDistance.OnValueUpdated += PersonalMirror.OnDistanceSliderChanged;
		
		// Connect all the signals
		_mirrorToggle.OnValueUpdated += ToggleMirror;
		_miniMirror.OnPress += ShowMiniMirror;
		_togglePlayspaceAnchor.OnValueUpdated += TogglePlayspaceAnchor;
		_toggleShowFrame.OnValueUpdated += ToggleShowFrame;
		_togglePickupable.OnValueUpdated += TogglePickup;
		_toggleShowWorld.OnValueUpdated += ToggleShowWorld;
		_toggleShowOthers.OnValueUpdated += ToggleShowOthers;
		_toggleShowSelf.OnValueUpdated += ToggleShowSelf;
		_toggleShowUI.OnValueUpdated += ToggleShowUI;
		_sliderTransparency.OnValueUpdated += UpdateTransparency;
		_sliderSize.OnValueUpdated += UpdateSize;
		_sliderAspect.OnValueUpdated += UpdateAspect;
		_toggleAlignToView.OnValueUpdated += ToggleAlignToView;
		_toggleAlternatePickup.OnValueUpdated += ToggleAlternatePickup;
		_sliderDistance.OnValueUpdated += UpdateDistance;

		// Connect presets
		_setDefault.OnPress += ApplyPresetDefault;
		_setMini.OnPress += ApplyPresetMini;
		_setFullLength.OnPress += ApplyPresetFullLength;
	}

	/*
	private static PersonalMirrorController PersonalMirrorController
	{
		get
		{
			FieldInfo? field = typeof(PersonalMirror).GetField("controller", BindingFlags.NonPublic | BindingFlags.Static);
			if (field != null) return (PersonalMirrorController)field.GetValue(null);
			return null!;
		}
	}

	private static GameObject PersonalMirrorObject
	{
		get
		{
			FieldInfo? field = typeof(PersonalMirror).GetField("personalMirror", BindingFlags.NonPublic | BindingFlags.Static);
			if (field == null) return null!;
			return (GameObject)field.GetValue(null);
		}
	}

	private static void ToggleMirror(bool b)
	{
		FieldInfo? field = typeof(PersonalMirror).GetField("toggleMirror", BindingFlags.NonPublic | BindingFlags.Static);
		Debug.Assert(field != null, nameof(field) + " != null");
		((ToggleButton)field.GetValue(null)).ToggleValue = b;
		PersonalMirror.ToggleMirror(b);
	}
	
	private static void ResetMirrorSize()
	{
		PersonalMirror.OnSizeSliderChanged(MetaPort.Instance.settings.GetSettingsFloat("PersonalMirrorMirrorSize"));
	}

	private static void ShowMiniMirror()
	{
		bool active = PersonalMirrorObject.activeSelf;
		if (!active)
		{
			PersonalMirror.ToggleMirror(true); // Force mirror on
			_mirrorToggle.ToggleValue = true;
		}
		PersonalMirrorController.SetMirrorSize(0.5f);
	}

	private static void ShowFullLengthMirror()
	{
		PersonalMirror.OnSizeSliderChanged(1.5f); // Use the default size
		OnAspectSliderChanged(2.0f);
	}

	private static void ToggleShowWorld(bool enabled)
	{
		const int worldBits = -61473 & (~(32|256|1024));
		var pmc = PersonalMirrorController;
		int layers = pmc.mirrorComponent.m_ReflectLayers;
		layers = (layers & (~worldBits)) | (enabled ? worldBits : 0);
		pmc.mirrorComponent.m_ReflectLayers = layers;
		typeof(PersonalMirrorController).GetMethod("SetCutoutMode", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(PersonalMirrorController, new object[]{!enabled});
	}

	private static void ToggleShowOthers(bool enabled)
	{
		var pmc = PersonalMirrorController;
		int layers = pmc.mirrorComponent.m_ReflectLayers;
		layers = (layers & (~1024)) | (enabled ? 1024 : 0);
		pmc.mirrorComponent.m_ReflectLayers = layers;
	}

	private static void ToggleShowSelf(bool enabled)
	{
		var pmc = PersonalMirrorController;
		int layers = pmc.mirrorComponent.m_ReflectLayers;
		layers = (layers & (~256)) | (enabled ? 256 : 0);
		pmc.mirrorComponent.m_ReflectLayers = layers;
	}

	private static void ToggleShowUI(bool enabled)
	{
		var pmc = PersonalMirrorController;
		int layers = pmc.mirrorComponent.m_ReflectLayers;
		layers = (layers & (~32)) | (enabled ? 32 : 0);
		pmc.mirrorComponent.m_ReflectLayers = layers;
	}

	private static void OnAspectSliderChanged(float value)
	{
		var pmc = PersonalMirrorController;
		pmc.offsetTransform.localScale = new Vector3(pmc.offsetTransform.localScale.y * (1.0f/value), pmc.offsetTransform.localScale.y, pmc.offsetTransform.localScale.z);
	}

	private static void ToggleAlignToView(bool b)
	{
		typeof(PersonalMirror).GetField("toggleAngleToView", BindingFlags.NonPublic | BindingFlags.Static)?.SetValue(null, b);
	}
	*/

	// Vanilla controllers
	
	private static void SetVanillaToggle(string varName, bool value)
	{
		try
		{
			FieldInfo? field = typeof(PersonalMirror).GetField(varName, BindingFlags.NonPublic | BindingFlags.Static);
			if (field == null) return;
			((ToggleButton)field.GetValue(null)).ToggleValue = value;
		}
		catch (Exception e)
		{
			_logger.Error(e.Message);
		}
	}

	private static void SetVanillaSlider(string varName, float value)
	{
		try
		{
			FieldInfo? field = typeof(PersonalMirror).GetField(varName, BindingFlags.NonPublic | BindingFlags.Static);
			if (field == null) return;
			((SliderFloat)field.GetValue(null)).SetSliderValue(value);
		}
		catch (Exception e)
		{
			_logger.Error(e.Message);
		}
	}

	
	// Fake Instanced Mirror

	private static bool  PlayspaceAnchor => MetaPort.Instance.settings.GetSettingsBool("PersonalMirrorPlayspaceAnchored");
	private static bool  ShowFrame       => MetaPort.Instance.settings.GetSettingsBool("PersonalMirrorShowFrame");
	private static bool  Pickupable      => MetaPort.Instance.settings.GetSettingsBool("PersonalMirrorPickupable");
	private static bool  ShowWorld       { get; set; } = true;
	private static bool  ShowOthers      { get; set; } = true;
	private static bool  ShowSelf        { get; set; } = true;
	private static bool  ShowUI          { get; set; } = false;
	private static float Transparency    => MetaPort.Instance.settings.GetSettingsFloat("PersonalMirrorMirrorTransparency");
	private static float MirrorSize      => MetaPort.Instance.settings.GetSettingsFloat("PersonalMirrorMirrorSize");
	private static float MirrorAspect    { get; set; } = 1.0f;
	
	[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
	[SuppressMessage("ReSharper", "MemberCanBeMadeStatic.Global")]
	public class PersonalMirrorInstance
	{
		// Reflected Stuff

		private readonly PersonalMirrorController _controller;
		
		// Reflecting Stuff

		internal PersonalMirrorInstance(PersonalMirrorController controller)
		{
			this._controller = controller;
		}
		
		// Normal Stuff (This is to mimic a properly exposed API) (These functions should really be forcing updates to the UI in case they are called internally)
		
		public bool MirrorInstance => false; // Instancing doesn't work so just hardcode this

		public void SetPlayspaceAnchor(bool enabled)
		{
			SetVanillaToggle("toggleAnchor", enabled);
			PersonalMirror.ToggleAnchor(enabled);
		}

		public void SetShowFrame(bool enabled)
		{
			SetVanillaToggle("toggleShowFrame", enabled);
			PersonalMirror.ToggleShowFrame(enabled);
		}

		public void SetPickup(bool enabled)
		{
			SetVanillaToggle("togglePickup", enabled);
			PersonalMirror.TogglePickup(enabled);
		}

		public void SetShowWorld(bool enabled)
		{
			ShowWorld = enabled;
			const int worldBits = -61473 & (~(32|256|1024));
			int layers = _controller.mirrorComponent.m_ReflectLayers;
			layers = (layers & (~worldBits)) | (enabled ? worldBits : 0);
			_controller.mirrorComponent.m_ReflectLayers = layers;
			typeof(PersonalMirrorController).GetMethod("SetCutoutMode", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_controller, new object[]{!enabled});
		}

		public void SetShowOthers(bool enabled)
		{
			ShowOthers = enabled;
			int layers = _controller.mirrorComponent.m_ReflectLayers;
			layers = (layers & (~1024)) | (enabled ? 1024 : 0);
			_controller.mirrorComponent.m_ReflectLayers = layers;
		}

		public void SetShowSelf(bool enabled)
		{
			ShowSelf = enabled;
			int layers = _controller.mirrorComponent.m_ReflectLayers;
			layers = (layers & (~256)) | (enabled ? 256 : 0);
			_controller.mirrorComponent.m_ReflectLayers = layers;
		}

		public void SetShowUI(bool enabled)
		{
			ShowUI = enabled;
			int layers = _controller.mirrorComponent.m_ReflectLayers;
			layers = (layers & (~32)) | (enabled ? 32 : 0);
			_controller.mirrorComponent.m_ReflectLayers = layers;
		}

		public void SetTransparency(float value)
		{
			SetVanillaSlider("mirrorTransparencySlider", value);
			PersonalMirror.OnTransparencySliderChanged(value);
		}

		public void SetSize(float value)
		{
			SetVanillaSlider("mirrorSizeSlider", value);
			PersonalMirror.OnSizeSliderChanged(value);
		}

		public void SetAspect(float value)
		{
			MirrorAspect = value;
			Transform oTrans = _controller.offsetTransform;
			oTrans.localScale = new Vector3(oTrans.localScale.y * (1.0f/value), oTrans.localScale.y, oTrans.localScale.z);
		}

		internal void SetSizeTemp(float height, float aspect)
		{
			Transform oTrans = _controller.offsetTransform;
			oTrans.localScale = new Vector3(height * (1.0f/aspect), height, oTrans.localScale.z);
		}
		
		// Hacks

		internal void ApplyDefaults()
		{
			SetPlayspaceAnchor(PlayspaceAnchor);
			SetShowFrame(ShowFrame);
			SetPickup(Pickupable);
			SetShowWorld(ShowWorld);
			SetShowOthers(ShowOthers);
			SetShowSelf(ShowSelf);
			SetShowUI(ShowUI);
			SetTransparency(Transparency);
			SetSize(MirrorSize);
			SetAspect(MirrorAspect);
		}
	}
	
	// Code that's pretending to be normal

	private static PersonalMirrorInstance? _mainMirror = null;
	private static PersonalMirrorInstance? _editingMirror = null;

	// ReSharper disable once MemberCanBePrivate.Global
	public static void SelectMirror(PersonalMirrorInstance instance)
	{
		_editingMirror = instance;
	}

	// Instance Stuff
	
	private static void TogglePlayspaceAnchor(bool enabled) => _editingMirror?.SetPlayspaceAnchor(enabled);
	private static void ToggleShowFrame(bool enabled)       => _editingMirror?.SetShowFrame(enabled);
	private static void TogglePickup(bool enabled)          => _editingMirror?.SetPickup(enabled);
	private static void ToggleShowWorld(bool enabled)       => _editingMirror?.SetShowWorld(enabled);
	private static void ToggleShowOthers(bool enabled)      => _editingMirror?.SetShowOthers(enabled);
	private static void ToggleShowSelf(bool enabled)        => _editingMirror?.SetShowSelf(enabled);
	private static void ToggleShowUI(bool enabled)          => _editingMirror?.SetShowUI(enabled);
	private static void UpdateTransparency(float value)     => _editingMirror?.SetTransparency(value);
	private static void UpdateSize(float value)             => _editingMirror?.SetSize(value);
	private static void UpdateAspect(float value)           => _editingMirror?.SetAspect(value);
	
	// Global Stuff
	
	private static void ToggleMirror(bool enabled)
	{
		SetVanillaToggle("toggleMirror", enabled);
		PersonalMirror.ToggleMirror(enabled);
	}

	private static void ToggleAlignToView(bool enabled)
	{
		SetVanillaToggle("toggleAlignToView", enabled);
	}

	private static void ToggleAlternatePickup(bool enabled)
	{
		SetVanillaToggle("toggleAlternativePickup", enabled);
		PersonalMirror.ToggleAlternativePickup(enabled);
	}

	private static void UpdateDistance(float value)
	{
		SetVanillaSlider("mirrorDistanceSlider", value);
		PersonalMirror.OnDistanceSliderChanged(value);
	}

	private static void ApplyPresetDefault() => _editingMirror?.SetSizeTemp(MirrorSize, 1.0f);
	private static void ApplyPresetMini() => _editingMirror?.SetSizeTemp(0.5f, 1.0f);
	private static void ApplyPresetFullLength() => _editingMirror?.SetSizeTemp(1.5f, 2.0f);
	
	private static void ShowMiniMirror()
	{
		FieldInfo? field = typeof(PersonalMirror).GetField("personalMirror", BindingFlags.NonPublic | BindingFlags.Static);
		if (field == null) return;
		var pmo = (GameObject)field.GetValue(null);
		if (!pmo.activeSelf)
		{
			ToggleMirror(true);
			_mirrorToggle.ToggleValue = true;
		}
		ApplyPresetMini();
	}
	
	// MelonLoader / Harmony
	private static MelonLogger.Instance _logger = null!;
	
	public override void OnInitializeMelon()
	{
		_logger = LoggerInstance;
		HarmonyInstance.Patch(typeof(PersonalMirror).GetMethod(nameof(PersonalMirror.SetupMirror)), postfix: new HarmonyMethod(typeof(BetterInternalMirrorMod).GetMethod(nameof(PersonalMirror_SetupMirror), BindingFlags.NonPublic | BindingFlags.Static)));
		HarmonyInstance.Patch(typeof(PersonalMirror).GetMethod(nameof(PersonalMirror.SetupUI)), postfix: new HarmonyMethod(typeof(BetterInternalMirrorMod).GetMethod(nameof(PersonalMirror_SetupUI), BindingFlags.NonPublic | BindingFlags.Static)));
	}

	private static void PersonalMirror_SetupMirror()
	{
		FieldInfo? field = typeof(PersonalMirror).GetField("controller", BindingFlags.NonPublic | BindingFlags.Static);
		if (field == null) return;
		_mainMirror = new PersonalMirrorInstance((PersonalMirrorController)field.GetValue(null));
		SelectMirror(_mainMirror);
	}

	private static void PersonalMirror_SetupUI()
	{
		SetupUI();
	}
}
