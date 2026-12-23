using System;
using Player;
using PrimeTween;
using Sirenix.OdinInspector;
using UnityEngine;

public partial class MyCharacterController : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private Rigidbody2D _rb;

	[SerializeField]
	private Collider2D _playerCollider;

	[SerializeField]
	[InlineEditor]
	public PlayerSettingsSO PlayerSettings;

	[Header("Ground Check")]
	[SerializeField]
	private Transform _groundCheckTransform;

	[SerializeField]
	private Vector2 _groundCheckSize;

	[SerializeField]
	private LayerMask _groundCheckLayerMask;

	[SerializeField]
	[Tooltip("One-way platforms the player can drop through.")]
	private LayerMask _platformLayerMask;

	[SerializeField]
	[Tooltip("Solid ground that carries the player using its MovingObject velocity.")]
	private LayerMask _movingObjectLayerMask;

	[Header("Debugging")]
	[SerializeField]
	private bool _enableDebugging = true;

	// Jumps
	private int _numAirJumps;
	private float _jumpBufferCounter;
	private float _jumpCooldownCounter;
	private float _coyoteTimeCounter;

	// Gravity
	private float _gravity;

	// Stun
	private float _stunCounter;
	private bool _canInput = true;

	// Dash
	private int _numAirDash;
	private float _dashBufferCounter;
	private float _dashCooldownCounter;
	private float _dashActiveCounter;
	private float _dashStunCounter;
	private int _dashDir;

	// Shooting
	private float _fireDelayCounter = Mathf.Infinity;
	private float _fireRateCounter;
	private float _fireBufferCounter;

	// Misc
	private Collider2D _lastGroundCollider;
	private Collider2D _droppingPlatform;
	private Tween _dropThroughTween;
	private MovingObject _movingGround;
	private Vector2 _movementInput;
	private RigidbodyConstraints2D _unlockedConstraints;
	private bool _isLookingRight = true;
	private bool _applyHorFriction = true;
	public MovementStates MovementState { get; private set; }
	public bool IsMovementLocked { get; private set; }

	private float HorizontalMovement => _movementInput.x;
	public int LookDir => _isLookingRight ? 1 : -1;
	public Rigidbody2D Rb => _rb;
	public bool IsGrounded => _lastGroundCollider != null;
	public Vector2 PlatformVelocity => _movingGround == null ? Vector2.zero : _movingGround.Velocity;
	public bool CanPrepareToShoot =>
		_fireRateCounter <= 0
		&& _fireBufferCounter > 0
		&& MovementState is not (MovementStates.Stunned or MovementStates.ShootPrep);

	public AimPose CurrentAim { get; private set; }
	public Vector2 AimDirection =>
		CurrentAim switch
		{
			AimPose.Vertical => Vector2.up,
			AimPose.Diagonal => new Vector2(LookDir, 1f).normalized,
			_ => new Vector2(LookDir, 0f),
		};

	// Events
	public Action OnAirJump;
	public Action OnDashStart;
	public Action OnDashEnd;
	public Action OnGroundJump;
	public Action OnGroundDash;
	public Action OnAirDash;
	public Action OnLand;
	public Action OnShoot;

	private void OnEnable()
	{
		InputManager.Instance.OnMovement += OnMovementInput;
		InputManager.Instance.OnJumpPerformed += OnVerticalMovementInput;
		InputManager.Instance.OnDashPerformed += OnDashInput;
		InputManager.Instance.OnShootingPerformed += OnShootInput;

		_gravity = PlayerSettings.DefaultGravityScale;
	}

	private void OnDisable()
	{
		if (InputManager.Instance)
		{
			InputManager.Instance.OnMovement -= OnMovementInput;
			InputManager.Instance.OnJumpPerformed -= OnVerticalMovementInput;
			InputManager.Instance.OnDashPerformed -= OnDashInput;
			InputManager.Instance.OnShootingPerformed -= OnShootInput;
		}

		_dropThroughTween.Stop();
		EndDropThrough();
	}

	private void FixedUpdate()
	{
		if (IsMovementLocked)
		{
			return;
		}

		float deltaTime = Time.fixedDeltaTime;
		CheckIsGrounded();
		HandleStun(deltaTime);
		HandleStates();
		HandleHorizontalFriction();
		HandleJump(deltaTime);
		HandleDash(deltaTime);
		HandleGravity();
		HandleShooting(deltaTime);
	}

	private void HandleHorizontalFriction()
	{
		float movingPlatformHorVelocity = PlatformVelocity.x;

		// Input Friction
		if (_applyHorFriction)
		{
			float intendedVelocity = HorizontalMovement * PlayerSettings.BaseMoveSpeed;
			float currentVelocity = _rb.linearVelocityX;
			float speedDiff = intendedVelocity - currentVelocity + movingPlatformHorVelocity;
			float accelRate =
				HorizontalMovement != 0f
					? PlayerSettings.HorizontalAcceleration
					: PlayerSettings.HorizontalDeacceleration;
			float movement = Mathf.Abs(speedDiff) * accelRate * Mathf.Sign(speedDiff);
			_rb.AddForceX(movement);
		}
		// Adds ground drag on stun
		else if (MovementState == MovementStates.Stunned && IsGrounded && _rb.linearVelocityY <= 0.01f)
		{
			float dragForce = -_rb.linearVelocityX * PlayerSettings.StunHorDrag;
			_rb.AddForceX(dragForce);
		}
	}

	private void HandleGravity()
	{
		// If the player is grounded, reset values
		if (IsGrounded && _rb.linearVelocityY - PlatformVelocity.y < 0.01f)
		{
			HandleGrounded();

			// Move at the same speed as a downwards platform
			if (PlatformVelocity.y < 0f)
			{
				_rb.linearVelocityY = PlatformVelocity.y;
			}
		}
		// If the player is in a dash, reduce gravity
		// If the player is around the apex of their jump, reduce gravity
		else if (Mathf.Abs(_rb.linearVelocityY) < PlayerSettings.JumpHangInterval)
		{
			_rb.gravityScale = _gravity * PlayerSettings.JumpHangGravityMult;
		}
		// If the player is falling, increase gravity
		else if (_rb.linearVelocityY < 0f)
		{
			_rb.gravityScale = _gravity * PlayerSettings.FallingGravityMult;
			// Imposes a max fall speed
			_rb.linearVelocity = new Vector2(
				_rb.linearVelocityX,
				Mathf.Max(_rb.linearVelocityY, -PlayerSettings.MaxFallSpeed)
			);
		}
		// Else, reset their gravity to the default
		else
		{
			_rb.gravityScale = _gravity;
		}
	}

	private void HandleGrounded()
	{
		_numAirJumps = PlayerSettings.MaxAirJumps;
		_numAirDash = PlayerSettings.MaxAirDash;
		_coyoteTimeCounter = PlayerSettings.CoyoteTime;
		_rb.gravityScale = _gravity;
	}

	private void HandleJump(float deltaTime)
	{
		// Decreases the time coyoteTimeCounter when the player is airborne
		if (!IsGrounded && _coyoteTimeCounter >= 0)
		{
			_coyoteTimeCounter -= deltaTime;
		}

		// Decrease Jump Cooldowns
		if (_jumpBufferCounter >= 0f)
		{
			_jumpBufferCounter -= deltaTime;
		}

		if (_jumpCooldownCounter >= 0f)
		{
			_jumpCooldownCounter -= deltaTime;
		}
	}

	private void HandleStun(float deltaTime)
	{
		if (_stunCounter >= 0f)
		{
			_stunCounter -= deltaTime;
		}
	}

	private void HandleDash(float deltaTime)
	{
		if (_dashBufferCounter >= 0f)
		{
			_dashBufferCounter -= deltaTime;
		}

		if (_dashCooldownCounter >= 0f)
		{
			_dashCooldownCounter -= deltaTime;
		}

		if (_dashActiveCounter >= 0f)
		{
			_dashActiveCounter -= deltaTime;
		}

		if (_dashStunCounter >= 0f)
		{
			_dashStunCounter -= deltaTime;
		}
	}

	private void HandleShooting(float deltaTime)
	{
		if (_fireDelayCounter >= 0f)
		{
			_fireDelayCounter -= deltaTime;
		}

		if (_fireRateCounter >= 0f)
		{
			_fireRateCounter -= deltaTime;
		}

		if (_fireBufferCounter >= 0f)
		{
			_fireBufferCounter -= deltaTime;
		}
	}

	private void OnVerticalMovementInput()
	{
		if (!_canInput)
		{
			return;
		}

		_jumpBufferCounter = PlayerSettings.JumpBuffer;
	}

	private void OnDashInput()
	{
		if (!_canInput)
		{
			return;
		}

		_dashBufferCounter = PlayerSettings.DashBuffer;
	}

	private void OnMovementInput(Vector2 movement)
	{
		if (IsMovementLocked)
		{
			return;
		}

		_movementInput = movement;

		if (!_canInput)
		{
			return;
		}

		// Handle Shooting Direction
		if (MovementState is not (MovementStates.ShootPrep or MovementStates.Shoot))
		{
			if (movement.x != 0f)
			{
				_isLookingRight = movement.x > 0f;
			}

			CurrentAim = movement switch
			{
				{ y: <= 0f } => AimPose.Horizontal,
				{ x: 0f } => AimPose.Vertical,
				_ => AimPose.Diagonal,
			};
		}

		// Try to drop through platforms
		TryDropThrough();
	}

	private void OnShootInput()
	{
		if (!_canInput)
		{
			return;
		}

		_fireBufferCounter = PlayerSettings.FireBuffer;
	}

	private void TryDropThrough()
	{
		if (_droppingPlatform || !IsGrounded || _movementInput.y >= 0 || !_lastGroundCollider)
		{
			return;
		}

		int layerBit = 1 << _lastGroundCollider.gameObject.layer;
		if ((layerBit & _platformLayerMask) == 0)
		{
			return;
		}

		_droppingPlatform = _lastGroundCollider;
		Physics2D.IgnoreCollision(_playerCollider, _droppingPlatform, true);
		_dropThroughTween.Stop();
		_dropThroughTween = Tween.Delay(this, 0.25f, self => self.EndDropThrough());
	}

	private void EndDropThrough()
	{
		if (_playerCollider && _droppingPlatform)
		{
			Physics2D.IgnoreCollision(_playerCollider, _droppingPlatform, false);
		}
		_droppingPlatform = null;
	}

	private void SetBuffersZero()
	{
		_jumpBufferCounter = 0;
		_dashBufferCounter = 0;
		_fireBufferCounter = 0;
		_fireDelayCounter = Mathf.Infinity;
	}

	private void CheckIsGrounded()
	{
		RaycastHit2D hit = Physics2D.BoxCast(
			_groundCheckTransform.position,
			_groundCheckSize,
			0f,
			transform.up,
			0,
			_groundCheckLayerMask
		);

		// Check if this is a new ground collider
		if (hit && hit.collider != _lastGroundCollider)
		{
			if (!_lastGroundCollider)
			{
				OnLand?.Invoke();
				// AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Land_Sfx);
			}
			_lastGroundCollider = hit.collider;
			int layerBit = 1 << _lastGroundCollider.gameObject.layer;
			_movingGround =
				(layerBit & _movingObjectLayerMask) != 0
					? _lastGroundCollider.GetComponentInParent<MovingObject>()
					: null;
		}
		// If player in the air, clear variables
		else if (!hit)
		{
			_lastGroundCollider = null;
			_movingGround = null;
		}
	}

	public void SetHorSpeed(float speed)
	{
		_rb.linearVelocityX = speed;
	}

	public void SetVertSpeed(float speed)
	{
		_rb.linearVelocityY = speed;
	}

	public void SetGravity(float gravity)
	{
		_gravity = gravity;
	}

	public void ResetGravity()
	{
		_gravity = PlayerSettings.DefaultGravityScale;
	}

	public void SetMovementLocked(bool locked)
	{
		if (IsMovementLocked == locked)
		{
			return;
		}

		IsMovementLocked = locked;
		if (locked)
		{
			_movementInput = Vector2.zero;
			SetBuffersZero();
			_rb.linearVelocity = Vector2.zero;
			_unlockedConstraints = _rb.constraints;
			_rb.constraints = RigidbodyConstraints2D.FreezeAll;
		}
		else
		{
			_rb.constraints = _unlockedConstraints;
		}
	}

	public void RespawnAt(Vector2 position)
	{
		_dropThroughTween.Stop();
		EndDropThrough();
		_lastGroundCollider = null;
		_movingGround = null;
		SetBuffersZero();
		_rb.linearVelocity = Vector2.zero;
		_rb.position = position;
		TransitionState(MovementStates.Stable);
		ResetGravity();
		HandleGrounded();
	}

	public void TakeKnockback(Vector2 knockbackVelocity)
	{
		_rb.linearVelocity = knockbackVelocity;
	}

	public void TurnPlayer(bool facingRight)
	{
		_isLookingRight = facingRight;
	}

	public void Stun(float duration)
	{
		TransitionState(MovementStates.Stunned);
		_stunCounter = Mathf.Max(_stunCounter, duration);
	}

	public void Stun()
	{
		TransitionState(MovementStates.Stunned);
		_stunCounter = Mathf.Infinity;
	}

	public void UnStun()
	{
		_stunCounter = 0f;
	}

	// Debug

	private void OnDrawGizmos()
	{
		if (_enableDebugging)
		{
			Gizmos.DrawCube(_groundCheckTransform.position, _groundCheckSize);
		}
	}
}
