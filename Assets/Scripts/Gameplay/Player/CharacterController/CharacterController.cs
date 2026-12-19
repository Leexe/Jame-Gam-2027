using System;
using Player;
using Sirenix.OdinInspector;
using UnityEngine;

public partial class CharacterController : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private Rigidbody2D _rb;

	[Header("Horizontal Movement")]
	[SerializeField]
	private float _baseMoveSpeed = 5f;

	[SerializeField]
	private float _horizontalAcceleration = 5f;

	[SerializeField]
	private float _horizontalDeacceleration = 5f;

	[Header("Dashing")]
	[SerializeField]
	private bool _allowAirDash;

	[SerializeField]
	[ShowIf("_allowAirDash")]
	[Tooltip("Number of allowed air dashes before having to touch the ground again")]
	private int _maxAirDash = 1;

	[SerializeField]
	[Tooltip("How much of base speed to amplify for ground dash")]
	private float _dashPowerMult = 1.25f;

	[SerializeField]
	[Tooltip("How much of base speed to amplify for air dash")]
	private float _airDashPowerMult = 1.25f;

	[SerializeField]
	private float _dashBuffer = 0.1f;

	[SerializeField]
	private float _dashCooldown = 1f;

	[SerializeField]
	[Tooltip("How long the dash last without any input")]
	private float _dashActive = 0.8f;

	[SerializeField]
	[Tooltip("How long before the dash can be interrupted with an opposite input")]
	private float _dashStun = 0.2f;

	private float _numAirDash;
	private float _dashBufferCounter;
	private float _dashCooldownCounter;
	private float _dashActiveCounter;
	private float _dashStunCounter;
	private int _dashDir;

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

	private int _numAirJumps;
	private float _jumpBufferCounter;
	private float _jumpCooldownCounter;
	private float _coyoteTimeCounter;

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

	private float _groundCheckDisplacement;

	[Header("Debugging")]
	[SerializeField]
	private bool _enableDebugging = true;

	private float HorizontalMovement => _movementInput.x;
	public int LookDir => _isLookingRight ? 1 : -1;

	private Vector2 _movementInput;
	private bool _isLookingRight = true;
	private bool _allowPlayerControl = true;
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
		HandleStates();
		HandleHorizontalFriction();
		HandleJump(deltaTime);
		HandleDash(deltaTime);
		HandleGravity(deltaTime);
	}

	private void HandleHorizontalFriction()
	{
		if (_allowPlayerControl)
		{
			float speedDiff = (HorizontalMovement * _baseMoveSpeed) - _rb.linearVelocityX;
			float accelRate = HorizontalMovement != 0f ? _horizontalAcceleration : _horizontalDeacceleration;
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
	}

	private void HandleGrounded()
	{
		_numAirJumps = _maxAirJumps;
		_numAirDash = _maxAirDash;
		_coyoteTimeCounter = _coyoteTime;
		_rb.gravityScale = _defaultGravityScale;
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
		_jumpBufferCounter = _jumpBuffer;
	}

	private void OnDashInput()
	{
		_dashBufferCounter = _dashBuffer;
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

	public void SetHorSpeed(float force)
	{
		_rb.linearVelocityX = force;
	}

	private void OnDrawGizmos()
	{
		if (_enableDebugging)
		{
			Gizmos.DrawCube(_groundCheckTransform.position, _groundCheckSize);
		}
	}
}
