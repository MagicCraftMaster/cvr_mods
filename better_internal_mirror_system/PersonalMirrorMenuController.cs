using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using ABI_RC.Core.Player;
using ABI_RC.Core.Savior;
using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.UIObjects;
using ABI_RC.Systems.UI.UILib.UIObjects.Components;
using MelonLoader;
using UnityEngine;
using UnityEngine.Rendering;

// ReSharper disable SuggestVarOrType_BuiltInTypes
// ReSharper disable SuggestVarOrType_SimpleTypes
// ReSharper disable SuggestVarOrType_Elsewhere
// ReSharper disable RedundantDefaultMemberInitializer
// ReSharper disable RedundantLambdaParameterType

namespace better_internal_mirror_system;

public static class PersonalMirrorMenuController
{
	private const string ModName = "BetterInternalMirror";
	
	// CVR Internal Stuff Hacks
	private static Page     _cvrUtilsPage = null!;
	private static Category _cvrCatMirror = null!;

	// Main Menu Entries
	private static Category     _modCatMirror   = null!;
	private static ToggleButton _toggleMirror   = null!;
	private static Button       _buttonFastMini = null!;
	private static Page         _menuConfigure   = null!;
	// Configure Menu - Instance Settings
	private static Category     _catInstance           = null!;
	private static ToggleButton _togglePlayspaceAnchor = null!;
	private static ToggleButton _toggleShowFrame       = null!;
	private static ToggleButton _togglePickupable      = null!;
	private static Button       _deleteMirror          = null!;
	private static ToggleButton _toggleShowWorld       = null!;
	private static ToggleButton _toggleShowOthers      = null!;
	private static ToggleButton _toggleShowSelf        = null!;
	private static ToggleButton _toggleShowUI          = null!;
	private static SliderFloat  _sliderTransparency    = null!;
	private static SliderFloat  _sliderSize            = null!;
	private static SliderFloat  _sliderAspect          = null!;
	// Configure Menu - Preset Category
	private static Category _catPresets             = null!;
	private static Button   _buttonPresetDefault    = null!;
	private static Button   _buttonPresetMini       = null!;
	private static Button   _buttonPresetFullLength = null!;
	// Configure Menu - Global Settings
	private static Category     _catGlobal             = null!;
	private static ToggleButton _toggleAlignToView     = null!; 
	private static ToggleButton _toggleAlternatePickup = null!;
	private static Button       _spawnMirror           = null!;
	private static Button       _deleteMirrors         = null!;
	private static SliderFloat  _sliderDistance        = null!;
	private static ToggleButton _toggleShowInCamera    = null!;
	
	// Line Renderer
	private static LineRenderer _lineRenderer = null!;
	private static bool _lineFading = false;
	private static bool _lineKillInstant = false;
	private static object _lineFadeCoroutine = null!;

	// Mod hacks

	internal static void HackGameInternals()
	{
		if (_cvrUtilsPage != null!) return;
		// ReSharper disable once StringLiteralTypo
		_cvrUtilsPage = Page.GetOrCreatePage("CVRUILib", "CVRUtils", true, "CVRUtilsIcon");
		// I wouldn't be doing this if I had clean way to get this but having two versions of one menu is ugly
		FieldInfo? field = typeof(QMUIElement).GetField("SubElements", BindingFlags.NonPublic | BindingFlags.Instance);
		// ReSharper disable once StringLiteralTypo
		if (field == null) BetterInternalMirrorMod.Logger?.Error("Failed to get the internal SubElements field of the QMUIElement type. The original menu cannot be hidden.");
		else
		{
			List<QMUIElement>? subElements = field.GetValue(_cvrUtilsPage) as List<QMUIElement>;
			if (subElements == null) BetterInternalMirrorMod.Logger?.Error("Failed to get the SubElements variable of the utils page. The original menu cannot be hidden.");
			else
			{
				foreach (QMUIElement subElement in subElements)
				{
					// Find the category
					if (subElement is not Category element) continue;
					if (element.CategoryName != "Personal Mirror") continue;
					_cvrCatMirror = element;
					break;
				}

				if (_cvrCatMirror == null!)
				{
					BetterInternalMirrorMod.Logger?.Error("Failed to get the Personal Mirror category. The original menu cannot be hidden.");
				}
			}
		}
	}

	internal static void SetVanillaCategoryHidden(bool hidden)
	{
		if (_cvrCatMirror != null!) _cvrCatMirror.Hidden = hidden;
	}

	internal static void SetModCategoryHidden(bool hidden)
	{
		//if (_modCatMirror != null!) _modCatMirror.Hidden = hidden;
		//if (hidden) SetVanillaCategoryHidden(false); // Force vanilla on
		//else SetVanillaCategoryHidden(BetterInternalMirrorMod.PrefReplace != null && BetterInternalMirrorMod.PrefReplace.Value); // Vanilla normal
	}
	
	// Actual stuff
	
	internal static void SetupUI()
	{
		if (_modCatMirror != null!) return;
		// Prepare icons properly (I took these directly from the game but using a direct copy was frowned upon and this is how I was told I should do it)
		QuickMenuAPI.PrepareIcon(ModName, "PortableMirror", Assembly.GetExecutingAssembly().GetManifestResourceStream("better_internal_mirror_system.assets.PortableMirror.png"));
		QuickMenuAPI.PrepareIcon(ModName, "SettingsCog", Assembly.GetExecutingAssembly().GetManifestResourceStream("better_internal_mirror_system.assets.SettingsCog.png"));
		QuickMenuAPI.PrepareIcon(ModName, "Trash", Assembly.GetExecutingAssembly().GetManifestResourceStream("better_internal_mirror_system.assets.Trash.png"));
		
		// Main Menu Entries
		_modCatMirror   = _cvrUtilsPage.AddCategory("Personal Mirror", ModName);
		_toggleMirror   = _modCatMirror.AddToggle("Show Mirror", "Toggles the personal mirror on or off.", false);
		_buttonFastMini = _modCatMirror.AddButton("Mini Mirror", "PortableMirror", "Make the main mirror mini");
		_menuConfigure  = _modCatMirror.AddPage("Configure", "SettingsCog", "Opens the mirror configuration page.", ModName);
		
		// Configure Menu Entries - Instance Category
		_catInstance           = _menuConfigure.AddCategory(categoryName: "Configure Mirror", modName: ModName, showHeader: false, canCollapse: false, collapsed: false);
		_togglePlayspaceAnchor = _catInstance.AddToggle("Playspace Anchored", "Anchors the mirror to your playspace.", PersonalMirrorSettings.PrefPlayspaceAnchor);
		_toggleShowFrame       = _catInstance.AddToggle("Show Frame", "Toggles the mirror frame visibility.", PersonalMirrorSettings.PrefShowFrame);
		_togglePickupable      = _catInstance.AddToggle("Pickupable", "Allows the mirror to be picked up.", PersonalMirrorSettings.PrefGrabbable);
		_deleteMirror          = _catInstance.AddButton("Delete Mirror", "Trash", "Delete this mirror");
		_toggleShowWorld       = _catInstance.AddToggle("Show World", "Toggles the world reflection.", PersonalMirrorSettings.PrefShowWorld);
		_toggleShowOthers      = _catInstance.AddToggle("Show Others", "Toggles showing other avatars.", PersonalMirrorSettings.PrefShowOthers);
		_toggleShowSelf        = _catInstance.AddToggle("Show Self", "Toggles showing your avatar.", PersonalMirrorSettings.PrefShowSelf);
		_toggleShowUI          = _catInstance.AddToggle("Show UI", "Toggles showing UI.", PersonalMirrorSettings.PrefShowUI);
		_sliderTransparency    = _catInstance.AddSlider("Mirror Transparency", "Adjusts the transparency of the mirror when in transparent mode.", PersonalMirrorSettings.PrefTransparency, 5f, 100f, 0, 100f, true);
		_sliderSize            = _catInstance.AddSlider("Mirror Size", "Adjusts the size of the mirror.", PersonalMirrorSettings.PrefSize, 0.5f, 5f, 1, 1.5f, true);
		_sliderAspect          = _catInstance.AddSlider("Mirror Aspect", "Adjusts the aspect ratio of the mirror.", PersonalMirrorSettings.PrefAspect, 0.25f, 4.0f, 2, 1.0f, true);
		// Configure Menu Entries - Preset Category
		_catPresets             = _menuConfigure.AddCategory(categoryName: "Presets", modName: ModName, showHeader: true, canCollapse: true, collapsed: false);
		_buttonPresetDefault    = _catPresets.AddButton("Default", "PortableMirror", "Make the main mirror default size.");
		_buttonPresetMini       = _catPresets.AddButton("Mini", "PortableMirror", "Make the main mirror mini.");
		_buttonPresetFullLength = _catPresets.AddButton("Full Length", "PortableMirror", "Make the main mirror full length.");
		// Configure Menu Entries - Global Category
		_catGlobal             = _menuConfigure.AddCategory(categoryName: "Global Settings", modName: ModName, showHeader: true, canCollapse: true, collapsed: false);
		_toggleAlignToView     = _catGlobal.AddToggle("Align To View", "Aligns the mirror to your view direction when toggled.", PersonalMirrorSettings.PrefAlignToView);
		_toggleAlternatePickup = _catGlobal.AddToggle("Alternative Pickup", "Enables an alternative method to pick up the mirror.", PersonalMirrorSettings.PrefAltPickup);
		_spawnMirror           = _catGlobal.AddButton("Spawn Portable Mirror", "PortableMirror", "Spawns a portable mirror.");
		_deleteMirrors         = _catGlobal.AddButton("Clear All Mirrors", "Trash", "Delete all spawned portable mirrors");
		_sliderDistance        = _catGlobal.AddSlider("Mirror Distance", "Adjusts the distance of the mirror from you.", PersonalMirrorSettings.PrefDistance, 0.1f, 3f, 1, 1f, true);
		_toggleShowInCamera    = _catGlobal.AddToggle("Show In Camera", "Enable this to show your mirrors in cameras (only affects personal mirrors)", PersonalMirrorSettings.PrefShowInCamera);
		
		// Disable the instancing buttons because it's not supported yet (requires a LOT of work)
		_deleteMirror.Disabled = true;
		_spawnMirror.Disabled = true;
		_deleteMirrors.Disabled = true;
		
		// Connect signals
		_toggleMirror.OnValueUpdated += PersonalMirrorManager.SetMainMirrorVisible;
		_buttonFastMini.OnPress += () => PersonalMirrorManager.SetMiniMirrorVisible();
		_togglePlayspaceAnchor.OnValueUpdated += PersonalMirrorManager.SetPlayspaceAnchor;
		_toggleShowFrame.OnValueUpdated += PersonalMirrorManager.SetShowFrame;
		_togglePickupable.OnValueUpdated += PersonalMirrorManager.SetGrabbable;
		_toggleShowWorld.OnValueUpdated += PersonalMirrorManager.SetShowWorld;
		_toggleShowOthers.OnValueUpdated += PersonalMirrorManager.SetShowOthers;
		_toggleShowSelf.OnValueUpdated += PersonalMirrorManager.SetShowSelf;
		_toggleShowUI.OnValueUpdated += PersonalMirrorManager.SetShowUI;
		_sliderTransparency.OnValueUpdated += (float value) => PersonalMirrorManager.SetTransparency(value/100f);
		_sliderSize.OnValueUpdated += PersonalMirrorManager.SetSize;
		_sliderAspect.OnValueUpdated += PersonalMirrorManager.SetAspect;
		_buttonPresetDefault.OnPress += () => PersonalMirrorManager.ApplyPreset(PersonalMirrorPresets.Default, true);
		_buttonPresetMini.OnPress += () => PersonalMirrorManager.ApplyPreset(PersonalMirrorPresets.Mini, true);
		_buttonPresetFullLength.OnPress += () => PersonalMirrorManager.ApplyPreset(PersonalMirrorPresets.FullLength, true);
		_toggleAlignToView.OnValueUpdated += PersonalMirrorManager.SetAlignToView;
		_toggleAlternatePickup.OnValueUpdated += (bool enabled) => PersonalMirrorManager.SetPickupStyle(enabled ? PickupStyle.SmoothedLookAt : PickupStyle.Standard);
		_sliderDistance.OnValueUpdated += PersonalMirrorManager.SetDistance;
		_toggleShowInCamera.OnValueUpdated += PersonalMirrorManager.SetShowInCamera;
		
		// Instances signals (This system doesn't work yet, but I'm hooking it up)
		_menuConfigure.OnPageOpen += () => PersonalMirrorManager.SetMirrorPicking(true);
		_menuConfigure.OnPageClosed += () => PersonalMirrorManager.SetMirrorPicking(false);
		_deleteMirror.OnPress += PersonalMirrorManager.DeleteInstance;
		_spawnMirror.OnPress += () => PersonalMirrorManager.CreateInstance(null);
		_deleteMirrors.OnPress += PersonalMirrorManager.DeleteAllInstances;
	}

	public static void DisplayMirrorVisible(bool value) => _toggleMirror.ToggleValue = value;
	
	public static void DisplayPlayspaceAnchor(bool value) => _togglePlayspaceAnchor.ToggleValue = value;

	public static void DisplayShowFrame(bool value) => _toggleShowFrame.ToggleValue = value;

	public static void DisplayGrabbable(bool value) => _togglePickupable.ToggleValue = value;

	public static void DisplayShowWorld(bool value) => _toggleShowWorld.ToggleValue = value;

	public static void DisplayShowOthers(bool value) => _toggleShowOthers.ToggleValue = value;

	public static void DisplayShowSelf(bool value) => _toggleShowSelf.ToggleValue = value;

	public static void DisplayShowUI(bool value) => _toggleShowUI.ToggleValue = value;

	public static void DisplayTransparency(float value) => _sliderTransparency.SetSliderValue(value*100f);

	public static void DisplaySize(float value) => _sliderSize.SetSliderValue(value);

	public static void DisplayAspect(float value) => _sliderAspect.SetSliderValue(value);

	public static void DisplayAlignToView(bool value) => _toggleAlignToView.ToggleValue = value;

	public static void DisplayPickupStyle(PickupStyle pickupStyle) => _toggleAlternatePickup.ToggleValue = pickupStyle == PickupStyle.SmoothedLookAt;
	
	public static void DisplayDistance(float value) => _sliderDistance.SetSliderValue(value);

	public static void DisplayShowInCamera(bool value) => _toggleShowInCamera.ToggleValue = value;
	
	public static void DisplaySettings(PersonalMirrorSettings settings, bool includeGlobal)
	{
		DisplayPlayspaceAnchor(settings.PlayspaceAnchor);
		DisplayShowFrame(settings.ShowFrame);
		DisplayGrabbable(settings.Grabbable);
		DisplayShowWorld(settings.ShowWorld);
		DisplayShowOthers(settings.ShowOthers);
		DisplayShowSelf(settings.ShowSelf);
		DisplayShowUI(settings.ShowUI);
		DisplayTransparency(settings.Transparency);
		DisplaySize(settings.Size);
		DisplayAspect(settings.Aspect);
		if (!includeGlobal) return;
		// Not all of these are saved globally, but I treat them as globals
		DisplayAlignToView(settings.AlignToView);
		DisplayPickupStyle(PersonalMirrorSettings.PickupStyle);
		DisplayDistance(settings.Distance);
		DisplayShowInCamera(PersonalMirrorSettings.ShowInCamera);
	}
	
	// Selection line renderer (Because it'll be good enough) (Partially taken from WorldPropList)

	private static void SetupLineRenderer()
	{
		if (_lineRenderer != null) return;
		if (Camera.main == null)
		{
			BetterInternalMirrorMod.Logger?.Error("SetupLineRenderer failed: Main camera not found");
			return;
		}
		GameObject start = MetaPort.Instance.isUsingVr ? PlayerSetup.Instance.vrRayRight.gameObject : Camera.main.gameObject;
		GameObject line = new("PersonalMirrorSelectionLine");
		line.transform.SetParent(start.transform);
		line.transform.localPosition = MetaPort.Instance.isUsingVr ? Vector3.zero : new Vector3(0f, -0.1f, 0f);
		line.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
		LineRenderer lr = line.AddComponent<LineRenderer>();
		lr.material = new Material(Shader.Find("Particles/Standard Unlit"));
		lr.useWorldSpace = true;
		lr.shadowCastingMode = ShadowCastingMode.Off;
		lr.receiveShadows = false;
		lr.startColor = MetaPort.Instance.settings.GetSettingsColor("PlayerColorSecondary");
		lr.endColor = Color.white;
		lr.startWidth = 0.0099f;
		lr.endWidth = 0.005f;
		lr.SetPosition(0, line.transform.position);
		lr.SetPosition(1, new Vector3(0f, 1f, 0f));
		_lineRenderer = lr;
	}

	public static void ShowLine(GameObject gameObject)
	{
		try
		{
			gameObject = gameObject.transform.Find("OffsetTransform/Mirror").gameObject;
			SetupLineRenderer();
			if (_lineRenderer == null!) return; // Exit if the line failed to create
			_lineRenderer.SetPosition(1, _lineRenderer.transform.InverseTransformPoint(gameObject.transform.position));
			_lineRenderer.gameObject.SetActive(true);
			if (_lineFading) MelonCoroutines.Stop(_lineFadeCoroutine);
			_lineFadeCoroutine = MelonCoroutines.Start(FadeLine(gameObject));
		}
		catch (Exception e)
		{
			BetterInternalMirrorMod.Logger?.Error("Exception in ShowLine: "+e.Message);
		}
	}

	private static IEnumerator FadeLine(GameObject gameObject)
	{
		_lineFading = true;
		float time = Time.time + 7f; // Just uses the default fade time of the WorldPropList mod for now
		while (Time.time <= time && (!gameObject?.Equals(null) ?? false) && !_lineKillInstant) // I don't know why the gameObject check is so weird but whatever
		{
			if (gameObject != null)
			{
				// Update ends
				_lineRenderer.SetPosition(0, _lineRenderer.gameObject.transform.position);
				_lineRenderer.SetPosition(1, gameObject.transform.position);
				// Fade line alpha (Doesn't work because I can't get the particle material to be transparent)
				//float alpha = 1f - (Time.time / time);
				//Color color = _lineRenderer.startColor;
				//color.a = alpha;
				//_lineRenderer.startColor = color;
				//color = _lineRenderer.endColor;
				//color.a = alpha;
				//_lineRenderer.endColor = color;
			}
			// Yield
			yield return null;
		}
		_lineRenderer.gameObject.SetActive(false);
		_lineKillInstant = false;
		_lineFading = false;
	}
}
