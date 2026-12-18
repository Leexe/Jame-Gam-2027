using System;
using UnityEngine;

public class CharacterController : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private Rigidbody2D _rb;

	[Header("Horizontal Movement")]
	[SerializeField]
	private float _moveSpeed = 5f;

	[SerializeField]
	private float _horizontalAcceleration = 5f;

	[SerializeField]
	private float _horizontalDeacceleration = 5f;

	[Header("Jumping")]
	[SerializeField]
	private int _maxAirJumps;

	[SerializeField]
	private float _jumpPower = 7f;

	[SerializeField]
	private float _maxFallSpeed = 15;

	[SerializeField]
	private float _coyoteTime = 0.1f;

	[SerializeField]
	[Tooltip("Time it takes before the next jump, should be longer than jump buffer")]
	private float _jumpCooldown = 0.12f;

	[SerializeField]
	[Tooltip("Time it takes to buffer a jump input")]
	private float _jumpBuffer = 0.1f;

	[Header("Gravity")]
	[SerializeField]
	private float _defaultGravityScale = 1f;

	[SerializeField]
	private float _fallingGravityMult = 1.15f;

	[SerializeField]
	private float _jumpHangGravityMult = 0.8f;

	[SerializeField]
	private float _jumpHangInterval = 0.2f;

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

	private float _groundCheckDisplacement;
	private float _coyoteTimeCounter;
	private float _jumpBufferCounter;
	private float _jumpCooldownCounter;
	private int _numJumps;
	private Vector2 _movementInput;
	private bool _isLookingRight;
	private bool _prevIsGrounded; // Was the player grounded in the last check

	// Events
	[HideInInspector]
	public Action OnAirJump;

	[HideInInspector]
	public Action OnGroundJump;

	[HideInInspector]
	public Action OnDash;

	[HideInInspector]
	public Action OnLand;

	private float HorizontalMovement => _movementInput.x;

	private void OnEnable()
	{
		InputManager.Instance.OnMovement += OnMovementInput;
		InputManager.Instance.OnJumpPerformed += VerticalMovementInput;
	}

	private void OnDisable()
	{
		if (InputManager.Instance)
		{
			InputManager.Instance.OnMovement -= OnMovementInput;
			InputManager.Instance.OnJumpPerformed -= VerticalMovementInput;
		}
	}

	private void FixedUpdate()
	{
		float deltaTime = Time.fixedDeltaTime;
		HandleHorizontalMovement(deltaTime);
		HandleJumping();
		HandleGravity(deltaTime);
	}

	private void HandleHorizontalMovement(float deltaTime)
	{
		float speedDiff = (HorizontalMovement * _moveSpeed) - _rb.linearVelocityX;
		float accelRate = HorizontalMovement != 0f ? _horizontalAcceleration : _horizontalDeacceleration;
		float movement = Mathf.Abs(speedDiff) * accelRate * Mathf.Sign(speedDiff);
		_rb.AddForceX(movement);
	}

	private void HandleJumping()
	{
		// Don't jump if cooldown
		if (_jumpCooldownCounter > 0f || _jumpBufferCounter <= 0f)
		{
			return;
		}

		// Normal Grounded Jump
		if (_coyoteTimeCounter > 0f && _rb.linearVelocityY <= 0.01f)
		{
			_rb.linearVelocity = new Vector2(_rb.linearVelocityX, _jumpPower);
			_jumpBufferCounter = 0f;
			_coyoteTimeCounter = 0f;
			_jumpCooldownCounter = _jumpCooldown;
			OnGroundJump?.Invoke();
		}
		// Air Jumps
		else if (!IsGrounded() && _numJumps != 0)
		{
			_rb.linearVelocity = new Vector2(_rb.linearVelocityX, _jumpPower);
			_numJumps--;
			_jumpCooldownCounter = _jumpCooldown;
			OnAirJump?.Invoke();
		}
	}

	private void HandleGravity(float deltaTime)
	{
		// If the player is grounded, reset values
		if (IsGrounded())
		{
			if (_rb.linearVelocityY < 0.01f)
			{
				_numJumps = _maxAirJumps;
			}
			_rb.gravityScale = _defaultGravityScale;
			_coyoteTimeCounter = _coyoteTime;
		}
		// If the player is around the apex of their jump, reduce gravity
		else if (Mathf.Abs(_rb.linearVelocityY) < _jumpHangInterval)
		{
			_rb.gravityScale = _defaultGravityScale * _jumpHangGravityMult;
		}
		// If the player is falling, increase gravity
		else if (_rb.linearVelocityY < 0f)
		{
			_rb.gravityScale = _defaultGravityScale * _fallingGravityMult;
			// Imposes a max fall speed
			_rb.linearVelocity = new Vector2(_rb.linearVelocityX, Mathf.Max(_rb.linearVelocityY, -_maxFallSpeed));
		}
		// Else, reset their gravity to the default
		else
		{
			_rb.gravityScale = _defaultGravityScale;
		}

		// Decreases the time coyoteTimeCounter when the player is airborne
		if (!IsGrounded() && _coyoteTimeCounter >= 0)
		{
			_coyoteTimeCounter -= deltaTime;
		}

		if (_jumpBufferCounter >= 0f)
		{
			_jumpBufferCounter -= deltaTime;
		}

		if (_jumpCooldownCounter >= 0f)
		{
			_jumpCooldownCounter -= deltaTime;
		}
	}

	private void VerticalMovementInput()
	{
		_jumpBufferCounter = _jumpBuffer;
	}

	private void OnMovementInput(Vector2 movement)
	{
		_movementInput = movement;
		if (HorizontalMovement != 0f)
		{
			_isLookingRight = HorizontalMovement > 0f;
		}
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

	private void OnDrawGizmos()
	{
		if (_enableDebugging)
		{
			Gizmos.DrawCube(_groundCheckTransform.position, _groundCheckSize);
		}
	}
}
