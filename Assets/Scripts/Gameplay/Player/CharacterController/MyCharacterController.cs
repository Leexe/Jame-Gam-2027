using System;
using Player;
using Sirenix.OdinInspector;
using UnityEngine;

public partial class MyCharacterController : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private Rigidbody2D _rb;

	[SerializeField]
	[InlineEditor]
	private PlayerSettingsSO _playerSettings;

	[Header("Ground Check")]
	[SerializeField]
	private Transform _groundCheckTransform;

	[SerializeField]
	private Vector2 _groundCheckSize;

	[SerializeField]
	private LayerMask _groundCheckLayerMask;

	[Header("Debugging")]
	[SerializeField]
	private bool _enableDebugging = true;

	private float HorizontalMovement => _movementInput.x;
	public int LookDir => _isLookingRight ? 1 : -1;

	// Jumps
	private int _numAirJumps;
	private float _jumpBufferCounter;
	private float _jumpCooldownCounter;
	private float _coyoteTimeCounter;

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

	// Misc
	private Vector2 _movementInput;
	private bool _isLookingRight = true;
	private bool _applyHorFriction = true;
	public MovementStates MovementState { get; private set; }
	private bool _prevIsGrounded; // Was the player grounded in the last check

	public Rigidbody2D Rb => _rb;

	// Events
	public Action OnAirJump;
	public Action OnDashStart;
	public Action OnDashEnd;
	public Action OnGroundJump;
	public Action OnGroundDash;
	public Action OnAirDash;
	public Action OnLand;

	private void OnEnable()
	{
		InputManager.Instance.OnMovement += OnMovementInput;
		InputManager.Instance.OnJumpPerformed += OnVerticalMovementInput;
		InputManager.Instance.OnDashPerformed += OnDashInput;
	}

	private void OnDisable()
	{
		if (InputManager.Instance)
		{
			InputManager.Instance.OnMovement -= OnMovementInput;
			InputManager.Instance.OnJumpPerformed -= OnVerticalMovementInput;
			InputManager.Instance.OnDashPerformed -= OnDashInput;
		}
	}

	private void FixedUpdate()
	{
		float deltaTime = Time.fixedDeltaTime;
		HandleStun(deltaTime);
		HandleStates();
		HandleHorizontalFriction();
		HandleJump(deltaTime);
		HandleDash(deltaTime);
		HandleGravity(deltaTime);
	}

	private void HandleHorizontalFriction()
	{
		if (_applyHorFriction)
		{
			float speedDiff = (HorizontalMovement * _playerSettings.BaseMoveSpeed) - _rb.linearVelocityX;
			float accelRate =
				HorizontalMovement != 0f
					? _playerSettings.HorizontalAcceleration
					: _playerSettings.HorizontalDeacceleration;
			float movement = Mathf.Abs(speedDiff) * accelRate * Mathf.Sign(speedDiff);
			_rb.AddForceX(movement);
		}
	}

	private void HandleGravity(float deltaTime)
	{
		// If the player is grounded, reset values
		if (IsGrounded() && _rb.linearVelocityY < 0.01f)
		{
			HandleGrounded();
		}
		// If the player is around the apex of their jump, reduce gravity
		else if (Mathf.Abs(_rb.linearVelocityY) < _playerSettings.JumpHangInterval)
		{
			_rb.gravityScale = _playerSettings.DefaultGravityScale * _playerSettings.JumpHangGravityMult;
		}
		// If the player is falling, increase gravity
		else if (_rb.linearVelocityY < 0f)
		{
			_rb.gravityScale = _playerSettings.DefaultGravityScale * _playerSettings.FallingGravityMult;
			// Imposes a max fall speed
			_rb.linearVelocity = new Vector2(
				_rb.linearVelocityX,
				Mathf.Max(_rb.linearVelocityY, -_playerSettings.MaxFallSpeed)
			);
		}
		// Else, reset their gravity to the default
		else
		{
			_rb.gravityScale = _playerSettings.DefaultGravityScale;
		}
	}

	private void HandleGrounded()
	{
		_numAirJumps = _playerSettings.MaxAirJumps;
		_numAirDash = _playerSettings.MaxAirDash;
		_coyoteTimeCounter = _playerSettings.CoyoteTime;
		_rb.gravityScale = _playerSettings.DefaultGravityScale;
	}

	private void HandleJump(float deltaTime)
	{
		// Decreases the time coyoteTimeCounter when the player is airborne
		if (!IsGrounded() && _coyoteTimeCounter >= 0)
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

	private void OnVerticalMovementInput()
	{
		if (!_canInput)
		{
			return;
		}

		_jumpBufferCounter = _playerSettings.JumpBuffer;
	}

	private void OnDashInput()
	{
		if (!_canInput)
		{
			return;
		}

		_dashBufferCounter = _playerSettings.DashBuffer;
	}

	private void OnMovementInput(Vector2 movement)
	{
		_movementInput = movement;

		if (!_canInput)
		{
			return;
		}

		if (HorizontalMovement != 0f)
		{
			_isLookingRight = HorizontalMovement > 0f;
		}
	}

	private void SetBuffersZero()
	{
		_jumpBufferCounter = 0;
		_dashBufferCounter = 0;
	}

	private bool IsGrounded()
	{
		bool isGrounded = Physics2D.BoxCast(
			_groundCheckTransform.position,
			_groundCheckSize,
			0f,
			transform.up,
			0,
			_groundCheckLayerMask
		);

		if (!_prevIsGrounded && isGrounded)
		{
			OnLand?.Invoke();
		}

		_prevIsGrounded = isGrounded;
		return isGrounded;
	}

	public void SetHorSpeed(float force)
	{
		_rb.linearVelocityX = force;
	}

	public void Stun(float duration)
	{
		_stunCounter = duration;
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
