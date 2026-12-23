using AfterImages;
using Animancer;
using PrimeTween;
using Sirenix.OdinInspector;
using UnityEngine;

public class PlayerVisualsController : MonoBehaviour
{
	[FoldoutGroup("References")]
	[SerializeField]
	private Transform _root;

	[FoldoutGroup("References")]
	[SerializeField]
	private MyCharacterController _myCharacterController;

	[FoldoutGroup("References")]
	[SerializeField]
	private PlayerSettingsSO _playerSettings;

	[FoldoutGroup("References")]
	[SerializeField]
	private HealthEventChannelSO _playerHealth;

	[FoldoutGroup("References")]
	[SerializeField]
	private PlayerTimeStopController _timeSlow;

	[FoldoutGroup("References")]
	[SerializeField]
	private SpriteGroup _spriteGroup;

	[FoldoutGroup("References")]
	[SerializeField]
	private AnimancerComponent _animancerComponent;

	[FoldoutGroup("References")]
	[SerializeField]
	private AfterImagesVfx _afterImages;

	[FoldoutGroup("References")]
	[SerializeField]
	private CanvasGroup _hurtVfx;

	[FoldoutGroup("Dash Settings")]
	[SerializeField]
	[ColorUsage(false)]
	private Color _dashTint = new(0.5f, 0.85f, 1f);

	[FoldoutGroup("After Image Settings")]
	[SerializeField]
	private AfterimageSettings _doubleJumpAfterimageSettings;

	[FoldoutGroup("After Image Settings")]
	[SerializeField]
	private AfterimageSettings _timeSlowAfterimageSettings;

	[FoldoutGroup("Hurt Vfx")]
	[SerializeField]
	private float _hurtFadeInDuration = 0.1f;

	[FoldoutGroup("Hurt Vfx")]
	[SerializeField]
	private float _hurtFadeOutDuration = 0.4f;

	[FoldoutGroup("Hurt Vfx")]
	[SerializeField]
	private Vector2 _pulseRange = new(0.7f, 1f);

	[FoldoutGroup("Hurt Vfx")]
	[SerializeField]
	private float _pulsePeriod = 0.5f;

	[FoldoutGroup("IFrame Settings")]
	[SerializeField]
	private Color _hurtFlashColor = Color.red;

	[FoldoutGroup("IFrame Settings")]
	[SerializeField]
	[Tooltip("How long to hold the hurtColor, before lerping back to the default color")]
	[Range(0f, 1f)]
	private float _hurtHold = 0.5f;

	[FoldoutGroup("IFrame Settings")]
	[SerializeField]
	private float _startIframeAlpha = 1f;

	[FoldoutGroup("IFrame Settings")]
	[SerializeField]
	private float _endIframeAlpha = 0.3f;

	[FoldoutGroup("IFrame Settings")]
	[SerializeField]
	[Min(0.01f)]
	private float _iframeBlinkInterval = 0.08f;

	private Tween _hurtVfxTween;
	private Sequence _spriteColorSequence;

	private void OnEnable()
	{
		_myCharacterController.OnAirJump += StartDoubleJumpAfterimages;
		_myCharacterController.OnDashStart += StartDashTint;
		_myCharacterController.OnDashEnd += EndDashTint;
		_playerHealth.OnIFramesStart += PlayDamageEffect;
		_playerHealth.OnDeath += PlayDeathEffect;
		_playerHealth.OnDamage += ShowDamageVfx;
		_playerHealth.OnHealthChanged += HideDamageVfx;
		_timeSlow.OnTimeStopStart += ShowTimeSlowAfterimages;
		_timeSlow.OnTimeStopEnd += StopTimeSlowAfterimages;
	}

	private void OnDisable()
	{
		_spriteColorSequence.Stop();
		_hurtVfxTween.Stop();

		if (_spriteGroup)
		{
			_spriteGroup.Alpha = 1f;
			_spriteGroup.Color = Color.white;
		}

		if (_myCharacterController)
		{
			_myCharacterController.OnAirJump -= StartDoubleJumpAfterimages;
			_myCharacterController.OnDashStart -= StartDashTint;
			_myCharacterController.OnDashEnd -= EndDashTint;
		}

		if (_playerHealth)
		{
			_playerHealth.OnIFramesStart -= PlayDamageEffect;
			_playerHealth.OnDeath -= PlayDeathEffect;
			_playerHealth.OnDamage -= ShowDamageVfx;
			_playerHealth.OnHealthChanged -= HideDamageVfx;
		}

		if (_timeSlow)
		{
			_timeSlow.OnTimeStopStart -= ShowTimeSlowAfterimages;
			_timeSlow.OnTimeStopEnd -= StopTimeSlowAfterimages;
		}
	}

	private void Update()
	{
		SwapDirections();
	}

	private void SwapDirections()
	{
		Vector3 localScale = _root.localScale;
		_root.localScale = new Vector3(
			(_myCharacterController.LookDir == 1 ? 1 : -1) * Mathf.Abs(localScale.x),
			localScale.y,
			localScale.z
		);
	}

	private void StartDashTint() => _spriteGroup.Color = _dashTint;

	private void EndDashTint() => _spriteGroup.Color = Color.white;

	private void ShowDamageVfx(float _, float _2, float _3)
	{
		_hurtVfxTween.Stop();
		AudioManager.Instance.PlayOneShot(FMODEvents.Instance.EnemyHurt_Sfx);
		_hurtVfxTween = Tween
			.Alpha(_hurtVfx, 1f, _hurtFadeInDuration)
			.OnComplete(
				this,
				self =>
				{
					self._hurtVfxTween = Tween.Alpha(
						self._hurtVfx,
						startValue: self._pulseRange.x,
						endValue: self._pulseRange.y,
						duration: self._pulsePeriod / 2,
						ease: Ease.InOutSine,
						cycles: -1,
						cycleMode: CycleMode.Yoyo
					);
				}
			);
	}

	private void HideDamageVfx(float _, float currentHealth, float maxHealth)
	{
		if (currentHealth >= maxHealth && _hurtVfxTween.isAlive)
		{
			_hurtVfxTween.Stop();
			_hurtVfxTween = Tween.Alpha(_hurtVfx, 0f, _hurtFadeOutDuration);
		}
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
		_spriteColorSequence = HurtSequence();
	}

	private Sequence HurtSequence()
	{
		float fadeDuration = _playerSettings.HitStunDuration * (1 - _hurtHold) / 2;
		return Sequence
			.Create()
			.Chain(
				Tween.Custom(_spriteGroup, Color.white, _hurtFlashColor, fadeDuration, (sg, color) => sg.Color = color)
			)
			.ChainDelay(_playerSettings.HitStunDuration * _hurtHold)
			.Chain(
				Tween.Custom(_spriteGroup, _hurtFlashColor, Color.white, fadeDuration, (sg, color) => sg.Color = color)
			);
	}

	private void StartDoubleJumpAfterimages()
	{
		if (_timeSlow.IsActive)
		{
			return;
		}

		_afterImages.StartImages(_doubleJumpAfterimageSettings);
	}

	private void ShowTimeSlowAfterimages()
	{
		_afterImages.StartImages(_timeSlowAfterimageSettings);
	}

	private void StopTimeSlowAfterimages()
	{
		_afterImages.EndImages(0.2f);
	}
}
