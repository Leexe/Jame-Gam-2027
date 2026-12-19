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
	private HealthEventChannelSO _playerHealth;

	[SerializeField]
	private SpriteGroup _spriteGroup;

	[SerializeField]
	private AnimancerComponent _animancerComponent;

	[SerializeField]
	private AfterImagesVfx _afterImages;

	[Header("After Image Settings")]
	[SerializeField]
	private Gradient _dashColor;

	[SerializeField]
	private Gradient _doubleJumpColor;

	[SerializeField]
	private float _doubleJumpFadeDuration;

	[Header("IFrame Settings")]
	[SerializeField]
	private float _startIframeAlpha = 1f;

	[SerializeField]
	private float _endIframeAlpha = 0.3f;

	[SerializeField]
	[Tooltip("How long to show hurt color before blinking iframes")]
	private float _damageDuration = 0.1f;

	[SerializeField]
	private Color _hurtColor = Color.red;

	[SerializeField]
	private float _iframeBlinkInterval = 0.08f;

	private Sequence _spriteColorSequence;

	private void OnEnable()
	{
		_myCharacterController.OnDashStart += StartDashAfterimages;
		_myCharacterController.OnAirJump += StartDoubleJumpAfterimages;
		_playerHealth.OnIFramesStart += PlayDamageEffect;
		_myCharacterController.OnDashEnd += StopAfterimages;
	}

	private void OnDisable()
	{
		if (_myCharacterController)
		{
			_myCharacterController.OnDashStart -= StartDashAfterimages;
			_myCharacterController.OnAirJump -= StartDoubleJumpAfterimages;
			_myCharacterController.OnDashEnd -= StopAfterimages;
		}

		if (_playerHealth)
		{
			_playerHealth.OnIFramesStart -= PlayDamageEffect;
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

	private void PlayDamageEffect(float duration)
	{
		_spriteColorSequence.Stop();
		int cycles = Mathf.CeilToInt(duration / _iframeBlinkInterval);
		_spriteColorSequence = Sequence
			.Create()
			.ChainCallback(() => SetSpriteGroupColor(_hurtColor))
			.ChainDelay(_damageDuration)
			.ChainCallback(() => SetSpriteGroupColor(Color.white))
			.Chain(
				Tween
					.Custom(
						_spriteGroup,
						startValue: _startIframeAlpha,
						endValue: _endIframeAlpha,
						onValueChange: (sg, val) => sg.Alpha = val,
						duration: _iframeBlinkInterval,
						cycleMode: CycleMode.Yoyo,
						cycles: cycles
					)
					.OnComplete(_spriteGroup, sg => sg.Alpha = 1f)
			);
		;
	}

	private void SetSpriteGroupColor(Color color)
	{
		_spriteGroup.Color = color;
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
