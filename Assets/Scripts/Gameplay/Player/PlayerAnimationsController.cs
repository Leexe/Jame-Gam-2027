using System;
using Animancer;
using Player;
using Sirenix.OdinInspector;
using UnityEngine;

public class PlayerAnimationsController : MonoBehaviour
{
	[FoldoutGroup("References")]
	[SerializeField]
	private AnimancerComponent _animancerComponent;

	[FoldoutGroup("References")]
	[SerializeField]
	private MyCharacterController _characterController;

	[FoldoutGroup("References")]
	[SerializeField]
	private HealthController _healthController;

	[FoldoutGroup("Lower Body Animations")]
	[SerializeField]
	private AnimationClip _lowerIdle;

	[FoldoutGroup("Lower Body Animations")]
	[SerializeField]
	private AnimationClip _lowerRun;

	[FoldoutGroup("Lower Body Animations")]
	[SerializeField]
	private AnimationClip _lowerJump;

	[FoldoutGroup("Lower Body Animations")]
	[SerializeField]
	private AnimationClip _lowerDash;

	[FoldoutGroup("Lower Body Animations")]
	[SerializeField]
	private AnimationClip _lowerHurt;

	[FoldoutGroup("Lower Body Animations")]
	[SerializeField]
	private AnimationClip _lowerDeath;

	[FoldoutGroup("Upper Body Animations")]
	[SerializeField]
	private AnimationClip _upperIdle;

	[FoldoutGroup("Upper Body Animations")]
	[SerializeField]
	private AnimationClip _upperRun;

	[FoldoutGroup("Upper Body Animations")]
	[SerializeField]
	private AnimationClip _upperJump;

	[FoldoutGroup("Upper Body Animations")]
	[SerializeField]
	private AnimationClip _upperDash;

	[FoldoutGroup("Upper Body Animations")]
	[SerializeField]
	private AnimationClip _upperHurt;

	[FoldoutGroup("Upper Body Animations")]
	[SerializeField]
	private AnimationClip _upperAimDiagonal;

	[FoldoutGroup("Upper Body Animations")]
	[SerializeField]
	private AnimationClip _upperAimUp;

	[FoldoutGroup("Upper Body Animations")]
	[SerializeField]
	private AnimationClip _upperShoot;

	[FoldoutGroup("Upper Body Animations")]
	[SerializeField]
	private AnimationClip _upperShootDiagonal;

	[FoldoutGroup("Upper Body Animations")]
	[SerializeField]
	private AnimationClip _upperShootUp;

	[FoldoutGroup("Upper Body Animations")]
	[SerializeField]
	private AnimationClip _upperDeath;

	[FoldoutGroup("Death Settings")]
	[SerializeField]
	[Min(0f)]
	private float _deathHurtDuration = 0.4f;

	private AnimancerLayer _lowerLayer;
	private AnimancerLayer _upperLayer;
	private AnimancerState _shootState;
	private bool _hasDied;
	private float _deathHurtTimer;

	public event Action OnDeathExplosion;

	private void Awake()
	{
		_lowerLayer = _animancerComponent.Layers[0];
		_upperLayer = _animancerComponent.Layers[1];
	}

	private void OnEnable()
	{
		_characterController.OnShoot += PlayShot;
	}

	private void OnDisable()
	{
		if (_characterController)
		{
			_characterController.OnShoot -= PlayShot;
		}
		_shootState = null;
	}

	private void Update()
	{
		HandleAnimations();
	}

	private void HandleAnimations()
	{
		if (_healthController.IsDead)
		{
			// Play the hurt animation before the death animation
			if (!_hasDied)
			{
				_hasDied = true;
				_deathHurtTimer = _deathHurtDuration;
				_lowerLayer.Play(_lowerHurt);
				_upperLayer.Play(_upperHurt);
				return;
			}

			if (_deathHurtTimer > 0f)
			{
				_deathHurtTimer -= Time.deltaTime;
				return;
			}

			if (_upperLayer.CurrentState?.Clip != _upperDeath)
			{
				_lowerLayer.Play(_lowerDeath);
				_upperLayer.Play(_upperDeath);
				OnDeathExplosion?.Invoke();
			}

			return;
		}

		_hasDied = false;

		MovementStates state = _characterController.MovementState;

		AnimationClip lowerClip = state switch
		{
			MovementStates.Running => _lowerRun,
			MovementStates.InAir or MovementStates.GroundJump or MovementStates.AirJump => _lowerJump,
			MovementStates.GroundDash or MovementStates.AirDash => _lowerDash,
			MovementStates.Stunned => _lowerHurt,
			MovementStates.ShootPrep or MovementStates.Shoot => _characterController.IsGrounded
				? _lowerIdle
				: _lowerJump,
			_ => _lowerIdle,
		};

		_lowerLayer.Play(lowerClip);

		if (state is MovementStates.GroundDash or MovementStates.AirDash)
		{
			_upperLayer.Play(_upperDash);
			return;
		}

		if (state == MovementStates.Stunned)
		{
			_upperLayer.Play(_upperHurt);
			return;
		}

		if (_shootState != null && _upperLayer.CurrentState == _shootState && _shootState.NormalizedTime < 1f)
		{
			return;
		}

		AnimationClip upperClip = _characterController.CurrentAim switch
		{
			AimPose.Vertical => _upperAimUp,
			AimPose.Diagonal => _upperAimDiagonal,
			_ when state == MovementStates.Running => _upperRun,
			_ when state is MovementStates.InAir or MovementStates.GroundJump or MovementStates.AirJump => _upperJump,
			_ => _upperIdle,
		};
		_upperLayer.Play(upperClip);
	}

	private void PlayShot()
	{
		AnimationClip clip = _characterController.CurrentAim switch
		{
			AimPose.Vertical => _upperShootUp,
			AimPose.Diagonal => _upperShootDiagonal,
			_ => _upperShoot,
		};
		_shootState = _upperLayer.Play(clip);
		_shootState.Time = 0f;
	}
}
