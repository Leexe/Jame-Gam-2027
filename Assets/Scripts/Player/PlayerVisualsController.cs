using System;
using Animancer;
using Player;
using PrimeTween;
using UnityEngine;

public class PlayerVisualsController : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private Transform _root;

	[SerializeField]
	private CharacterController _characterController;

	[SerializeField]
	private HealthEventChannelSO _playerHealth;

	[SerializeField]
	private SpriteGroup _spriteGroup;

	[SerializeField]
	private AnimancerComponent _animancerComponent;

	[SerializeField]
	private AfterImagesVfx _afterImages;

	[Header("Settings")]
	[SerializeField]
	private Gradient _dashColor;

	[SerializeField]
	private Gradient _doubleJumpColor;

	[SerializeField]
	private float _doubleJumpFadeDuration;

	private Tween _iframeTween;

	private void OnEnable()
	{
		_characterController.OnDashStart += StartDashAfterimages;
		_characterController.OnAirJump += StartDoubleJumpAfterimages;
		_playerHealth.OnIFramesStart += FlashIFrames;
		_characterController.OnDashEnd += StopAfterimages;
	}

	private void OnDisable()
	{
		if (_characterController)
		{
			_characterController.OnDashStart -= StartDashAfterimages;
			_characterController.OnAirJump -= StartDoubleJumpAfterimages;
			_characterController.OnDashEnd -= StopAfterimages;
		}

		if (_playerHealth)
		{
			_playerHealth.OnIFramesStart -= FlashIFrames;
		}
	}

	private void Update()
	{
		SwapDirections();
	}

	private void SwapDirections()
	{
		if (_characterController.MovementState == MovementStates.Shoot)
		{
			return;
		}

		Vector3 localScale = _root.localScale;
		_root.localScale = new Vector3(
			(_characterController.LookDir == 1 ? 1 : -1) * Mathf.Abs(localScale.x),
			localScale.y,
			localScale.z
		);
	}

	private void FlashIFrames(float duration)
	{
		// TODO
	}

	private void StartDashAfterimages()
	{
		_afterImages.StartImages(_dashColor);
	}

	private void StartDoubleJumpAfterimages()
	{
		_afterImages.StartImages(_doubleJumpColor, _doubleJumpFadeDuration);
	}

	private void StopAfterimages()
	{
		_afterImages.EndImages();
	}
}
