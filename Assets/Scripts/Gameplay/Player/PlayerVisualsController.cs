using AfterImages;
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
	private MyCharacterController _myCharacterController;

	[SerializeField]
	private PlayerSettingsSO _playerSettings;

	[SerializeField]
	private HealthEventChannelSO _playerHealth;

	[SerializeField]
	private SpriteGroup _spriteGroup;

	[SerializeField]
	private AnimancerComponent _animancerComponent;

	[SerializeField]
	private AfterImagesVfx _afterImages;

	[Header("After Image Settings")]
	[SerializeField]
	private AfterimageSettings _dashAfterimageSettings;

	[SerializeField]
	private AfterimageSettings _doubleJumpAfterimageSettings;

	[Header("IFrame Settings")]
	[SerializeField]
	private Color _hurtColor = Color.red;

	[SerializeField]
	[Tooltip("How long to hold the hurtColor, before lerping back to the default color")]
	[Range(0f, 1f)]
	private float _hurtHold = 0.5f;

	[SerializeField]
	private float _startIframeAlpha = 1f;

	[SerializeField]
	private float _endIframeAlpha = 0.3f;

	[SerializeField]
	[Min(0.01f)]
	private float _iframeBlinkInterval = 0.08f;

	private Sequence _spriteColorSequence;

	private void OnEnable()
	{
		_myCharacterController.OnDashStart += StartDashAfterimages;
		_myCharacterController.OnAirJump += StartDoubleJumpAfterimages;
		_myCharacterController.OnDashEnd += StopAfterimages;
		_playerHealth.OnIFramesStart += PlayDamageEffect;
		_playerHealth.OnDeath += PlayDeathEffect;
	}

	private void OnDisable()
	{
		_spriteColorSequence.Stop();
		if (_spriteGroup)
		{
			_spriteGroup.Alpha = 1f;
			_spriteGroup.Color = Color.white;
		}

		if (_myCharacterController)
		{
			_myCharacterController.OnDashStart -= StartDashAfterimages;
			_myCharacterController.OnAirJump -= StartDoubleJumpAfterimages;
			_myCharacterController.OnDashEnd -= StopAfterimages;
		}

		if (_playerHealth)
		{
			_playerHealth.OnIFramesStart -= PlayDamageEffect;
			_playerHealth.OnDeath -= PlayDeathEffect;
		}
	}

	private void Update()
	{
		SwapDirections();
	}

	private void SwapDirections()
	{
		if (_myCharacterController.MovementState == MovementStates.Shoot)
		{
			return;
		}

		Vector3 localScale = _root.localScale;
		_root.localScale = new Vector3(
			(_myCharacterController.LookDir == 1 ? 1 : -1) * Mathf.Abs(localScale.x),
			localScale.y,
			localScale.z
		);
	}

	private void PlayDamageEffect()
	{
		_spriteColorSequence.Stop();
		float blinkDuration = _playerSettings.HitInvincibility - _playerSettings.HitStunDuration;
		int blinkingCycles = Mathf.CeilToInt(blinkDuration / _iframeBlinkInterval);
		_spriteColorSequence = Sequence
			.Create()
			.Chain(HurtSequence())
			.Chain(
				Tween
					.Custom(
						_spriteGroup,
						startValue: _startIframeAlpha,
						endValue: _endIframeAlpha,
						onValueChange: (sg, val) => sg.Alpha = val,
						duration: _iframeBlinkInterval,
						cycleMode: CycleMode.Yoyo,
						cycles: blinkingCycles
					)
					.OnComplete(_spriteGroup, sg => sg.Alpha = 1f)
			);
	}

	private void PlayDeathEffect()
	{
		_spriteColorSequence.Stop();
		// _spriteColorSequence = HurtSequence(); // Uncomment when we have a death sprite, for now just paint it red
		_spriteColorSequence = Sequence
			.Create()
			.Chain(
				Tween.Custom(
					_spriteGroup,
					startValue: Color.white,
					endValue: _hurtColor,
					onValueChange: (sg, val) => sg.Color = val,
					duration: _playerSettings.HitStunDuration * (1 - _hurtHold) / 2
				)
			);
	}

	private Sequence HurtSequence()
	{
		return Sequence
			.Create()
			.Chain(
				Tween.Custom(
					_spriteGroup,
					startValue: Color.white,
					endValue: _hurtColor,
					onValueChange: (sg, val) => sg.Color = val,
					duration: _playerSettings.HitStunDuration * (1 - _hurtHold) / 2
				)
			)
			.ChainDelay(_playerSettings.HitStunDuration * _hurtHold)
			.Chain(
				Tween.Custom(
					_spriteGroup,
					startValue: _hurtColor,
					endValue: Color.white,
					onValueChange: (sg, val) => sg.Color = val,
					duration: _playerSettings.HitStunDuration * (1 - _hurtHold) / 2
				)
			);
	}

	private void SetSpriteGroupColor(Color color)
	{
		_spriteGroup.Color = color;
	}

	private void StartDashAfterimages()
	{
		_afterImages.StartImages(_dashAfterimageSettings);
	}

	private void StartDoubleJumpAfterimages()
	{
		_afterImages.StartImages(_doubleJumpAfterimageSettings);
	}

	private void StopAfterimages()
	{
		_afterImages.EndImages();
	}
}
