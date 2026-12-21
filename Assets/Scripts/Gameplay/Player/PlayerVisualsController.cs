using AfterImages;
using Animancer;
using Player;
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

	[FoldoutGroup("After Image Settings")]
	[SerializeField]
	private AfterimageSettings _dashAfterimageSettings;

	[FoldoutGroup("After Image Settings")]
	[SerializeField]
	private AfterimageSettings _doubleJumpAfterimageSettings;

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
		_myCharacterController.OnDashStart += StartDashAfterimages;
		_myCharacterController.OnAirJump += StartDoubleJumpAfterimages;
		_myCharacterController.OnDashEnd += StopAfterimages;
		_playerHealth.OnIFramesStart += PlayDamageEffect;
		_playerHealth.OnDeath += PlayDeathEffect;
		_playerHealth.OnDamage += ShowDamageVfx;
		_playerHealth.OnRegen += HideDamageVfx;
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
			_myCharacterController.OnDashStart -= StartDashAfterimages;
			_myCharacterController.OnAirJump -= StartDoubleJumpAfterimages;
			_myCharacterController.OnDashEnd -= StopAfterimages;
		}

		if (_playerHealth)
		{
			_playerHealth.OnIFramesStart -= PlayDamageEffect;
			_playerHealth.OnDeath -= PlayDeathEffect;
			_playerHealth.OnDamage -= ShowDamageVfx;
			_playerHealth.OnRegen -= HideDamageVfx;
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

	private void ShowDamageVfx(float _, float _2, float _3)
	{
		_hurtVfxTween.Stop();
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

	private void HideDamageVfx(float deltaRegen, float currentHealth, float maxHealth)
	{
		if (currentHealth >= maxHealth)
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
		// _spriteColorSequence = HurtSequence(); // Uncomment when we have a death sprite, for now just paint it red
		_spriteColorSequence = Sequence
			.Create()
			.Chain(
				Tween.Custom(
					_spriteGroup,
					startValue: Color.white,
					endValue: _hurtFlashColor,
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
					endValue: _hurtFlashColor,
					onValueChange: (sg, val) => sg.Color = val,
					duration: _playerSettings.HitStunDuration * (1 - _hurtHold) / 2
				)
			)
			.ChainDelay(_playerSettings.HitStunDuration * _hurtHold)
			.Chain(
				Tween.Custom(
					_spriteGroup,
					startValue: _hurtFlashColor,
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
