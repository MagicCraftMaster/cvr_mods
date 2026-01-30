using System;
using System.Reflection;
using ABI_RC.Core;
using ABI_RC.Core.Player;
using UnityEngine;

// ReSharper disable SuggestVarOrType_BuiltInTypes
// ReSharper disable SuggestVarOrType_SimpleTypes
// ReSharper disable SuggestVarOrType_Elsewhere
// ReSharper disable RedundantDefaultMemberInitializer
// ReSharper disable RedundantLambdaParameterType

namespace better_internal_mirror_system;

public class PersonalMirrorInstance : MonoBehaviour
{
	// Hax
	
	private PersonalMirrorController _controller = null!;
	
	// Normal
	
	public readonly PersonalMirrorSettings Settings = new(); // Just start with a defaulted one

	private BoxCollider _pickable = null!;
	private GameObject _mirror = null!;

	public BoxCollider BoxCollider => _pickable.GetComponent<BoxCollider>();

	private void Awake()
	{
		// Get components
		_controller = GetComponent<PersonalMirrorController>();
		_mirror = transform.Find("OffsetTransform/Mirror").gameObject;

		// Connect setting signals
		PersonalMirrorSettings.OnPickupStyleChanged += OnPickupStyleChanged;
		PersonalMirrorSettings.OnShowInCameraChanged += OnShowInCameraChanged;
		Settings.OnPlayspaceAnchorChanged += OnPlayspaceAnchorChanged;
		Settings.OnShowFrameChanged += OnShowFrameChanged;
		Settings.OnGrabbableChanged += OnGrabbableChanged;
		Settings.OnShowWorldChanged += OnShowWorldChanged;
		Settings.OnShowOthersChanged += OnShowOthersChanged;
		Settings.OnShowSelfChanged += OnShowSelfChanged;
		Settings.OnShowUIChanged += OnShowUIChanged;
		Settings.OnTransparencyChanged += OnTransparencyChanged;
		Settings.OnSizeChanged += OnSizeChanged;
		Settings.OnAspectChanged += OnAspectChanged;
		Settings.OnDistanceChanged += OnDistanceChanged;
		
		// Update just in case
		//Settings.UpdatePrefs();
		
		// Add a GameObject that'll act as the picker trigger
		try
		{
			GameObject pickableObject = gameObject.transform.Find("OffsetTransform/Mirror").gameObject; //new GameObject("PickerHelper");
			_pickable = pickableObject.AddComponent<BoxCollider>();
			_pickable.enabled = false;
			_pickable.size = new Vector3(1f, 1f, 0.001f);
			_pickable.isTrigger = true;
		}
		catch (Exception e)
		{
			BetterInternalMirrorMod.Logger?.Error("Picker helper construction failed: "+e.Message);
		}
	}

	public void SetPickingEnabled(bool value) => _pickable.enabled = value;

	public void ApplySettings(PersonalMirrorSettings newSettings) => Settings.CopyFrom(newSettings, false);

	public void ApplySpawnPosition()
	{
		// Copied from game code to allow this to work on an instance
		if (Settings.AlignToView)
		{
			Vector3 position = PlayerSetup.Instance.activeCam.transform.position;
			Vector3 forward = PlayerSetup.Instance.activeCam.transform.forward;
			Vector3 up = PlayerSetup.Instance.transform.up;
			transform.position = position;
			transform.rotation = Quaternion.LookRotation(forward, up);
		}
		else
		{
			Vector3 position = PlayerSetup.Instance.activeCam.transform.position;
			Vector3 playerForward = PlayerSetup.Instance.GetPlayerForward();
			Vector3 up = PlayerSetup.Instance.transform.up;
			transform.position = position;
			Vector3 vector3 = Vector3.ProjectOnPlane(playerForward, up);
			if (vector3.sqrMagnitude < 0.000001) // This is probably the value that was intended
				vector3 = Vector3.ProjectOnPlane(PlayerSetup.Instance.transform.forward, up);
			vector3.Normalize();
			Quaternion quaternion = Quaternion.AngleAxis(Mathf.Round(Vector3.SignedAngle(vector3, playerForward, Vector3.Cross(vector3, up)) / 45f) * 45f, Vector3.Cross(vector3, up)) * Quaternion.LookRotation(vector3, up);
			transform.rotation = quaternion;
		}
		_controller.ResetLocalTransform();
		Settings.UpdatePrefs();
		//UpdateSize();
		//OnDistanceChanged(Settings.Distance);
	}
	
	// Global setting callbacks

	private void OnPickupStyleChanged(PickupStyle pickupStyle) => _controller.SetPickupableMode(pickupStyle == PickupStyle.SmoothedLookAt);

	private void OnShowInCameraChanged(bool value)
	{
		// These layers are directly taken from the game. (I need to find a better alternative to UIInternal as that creates a cutout on menus)
		_mirror.layer                 = value ? CVRLayers.CVRReserved3 : CVRLayers.UI;
		//_controller.frameObject.layer = value ? CVRLayers.UI           : CVRLayers.UI;
	}
	
	// Instance-specific setting callbacks

	private void OnPlayspaceAnchorChanged(bool value)
	{
		transform.SetParent(value ? PlayerSetup.Instance.transform : null, true);
		transform.localScale = Vector3.one;
	}

	private void OnShowFrameChanged(bool value) => _controller.SetFrameVisibility(value);

	private void OnGrabbableChanged(bool value) => _controller.SetPickupable(value);

	private void SetLayersEnabled(int mask, bool value)
	{
		int layers = _controller.mirrorComponent.m_ReflectLayers;
		layers = (layers & (~mask)) | (value ? mask : 0);
		_controller.mirrorComponent.m_ReflectLayers = layers;
	}

	private void OnShowWorldChanged(bool value)
	{
		SetLayersEnabled(-61473 & (~(32 | 256 | 1024)), value);
		try
		{
			typeof(PersonalMirrorController).GetMethod("SetCutoutMode", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(_controller, new object[] {!value});
		}
		catch (Exception e)
		{
			BetterInternalMirrorMod.Logger?.Error(e.Message);
		}
	}

	private void OnShowOthersChanged(bool value) => SetLayersEnabled(1024, value);

	private void OnShowSelfChanged(bool value) => SetLayersEnabled(256, value);

	private void OnShowUIChanged(bool value) => SetLayersEnabled(32, value);

	private void OnTransparencyChanged(float value) => _controller.SetMirrorTransparency(value);

	private void UpdateSize()
	{
		Transform oTrans = _controller.offsetTransform;
		float size = Settings.Size;
		oTrans.localScale = new Vector3(size * (1.0f/Settings.Aspect), size, oTrans.localScale.z);
	}

	private void OnSizeChanged(float _) => UpdateSize();

	private void OnAspectChanged(float _) => UpdateSize();

	private void OnDistanceChanged(float value) => _controller.SetMirrorDistance(value);
}
