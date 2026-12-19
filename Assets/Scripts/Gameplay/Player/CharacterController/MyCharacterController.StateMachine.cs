using Player;
using UnityEngine;

public partial class MyCharacterController
{
	private void TransitionState(MovementStates newState)
	{
		// Don't transition if the states are the same
		if (newState == MovementState)
		{
			return;
		}

		// If you can't exit the state cancle the transtion
		if (!ExitState(MovementState, newState))
		{
			return;
		}

		// Enter the requested state
		EnterState(MovementState, newState);
		MovementState = newState;
	}

	private void EnterState(MovementStates oldState, MovementStates newState)
	{
		switch (newState)
		{
			case MovementStates.Stable:
			{
				break;
			}

			case MovementStates.Stunned:
			{
				_canInput = false;
				_applyHorFriction = false;
				SetBuffersZero();
				break;
			}

			case MovementStates.GroundJump:
			{
				_rb.linearVelocity = new Vector2(_rb.linearVelocityX, _playerSettings.JumpPower);
				_jumpBufferCounter = 0f;
				_coyoteTimeCounter = 0f;
				_jumpCooldownCounter = _playerSettings.JumpCooldown;
				OnGroundJump?.Invoke();
				break;
			}

			case MovementStates.AirJump:
			{
				_rb.linearVelocity = new Vector2(
					_rb.linearVelocityX,
					_playerSettings.JumpPower * _playerSettings.AirJumpPowerMult
				);
				_numAirJumps--;
				_jumpCooldownCounter = _playerSettings.JumpCooldown;
				OnAirJump?.Invoke();
				break;
			}

			case MovementStates.GroundDash:
			{
				_applyHorFriction = false;
				SetHorSpeed(_playerSettings.DashPowerMult * _playerSettings.BaseMoveSpeed * LookDir);
				// Reset dash only if not already in a dash state
				if (_dashActiveCounter <= 0f)
				{
					_dashDir = LookDir;
					OnGroundDash?.Invoke();
					OnDashStart?.Invoke();
					_dashActiveCounter = _playerSettings.DashActive;
					_dashStunCounter = _playerSettings.DashStun;
					_dashCooldownCounter = _playerSettings.DashCooldown;
					_dashBufferCounter = 0f;
				}
				break;
			}

			case MovementStates.AirDash:
			{
				_applyHorFriction = false;
				SetHorSpeed(_playerSettings.AirDashPowerMult * _playerSettings.BaseMoveSpeed * LookDir);
				// Reset dash only if not already in a dash state
				if (_dashActiveCounter <= 0f)
				{
					_numAirDash--;
					_dashDir = LookDir;
					OnAirDash?.Invoke();
					OnDashStart?.Invoke();
					_dashActiveCounter = _playerSettings.DashActive;
					_dashStunCounter = _playerSettings.DashStun;
					_dashCooldownCounter = _playerSettings.DashCooldown;
					_dashBufferCounter = 0f;
				}
				break;
			}
		}
	}

	private bool ExitState(MovementStates oldState, MovementStates newState)
	{
		switch (oldState)
		{
			case MovementStates.Stable:
			{
				break;
			}

			case MovementStates.Stunned:
			{
				_canInput = true;
				_applyHorFriction = true;
				break;
			}

			case MovementStates.GroundDash:
			{
				if (_dashActiveCounter > 0f)
				{
					// Enter the air dash state but don't reset dash counters
					if (newState == MovementStates.AirDash)
					{
						return true;
					}
					// If the player doesn't input opposite, then continue the dash
					else if (newState is MovementStates.Stable or MovementStates.Running)
					{
						if (_dashStunCounter > 0f)
						{
							return false;
						}

						if (LookDir == _dashDir)
						{
							return false;
						}
					}
					// Transition to air dash if suddenly in air
					else if (newState is MovementStates.InAir)
					{
						TransitionState(MovementStates.AirDash);
						return false;
					}
				}
				_applyHorFriction = true;
				_dashActiveCounter = 0f;
				_dashStunCounter = 0f;
				OnDashEnd?.Invoke();
				break;
			}

			case MovementStates.AirDash:
			{
				if (_dashActiveCounter > 0f)
				{
					// Enter the ground dash state but don't reset dash counters
					if (newState == MovementStates.GroundDash)
					{
						return true;
					}
					// If the player doesn't input opposite, then continue the air dash
					else if (newState is MovementStates.InAir)
					{
						if (_dashStunCounter > 0f)
						{
							return false;
						}

						if (LookDir == _dashDir)
						{
							return false;
						}
					}
					// Transition to ground dash if suddenly on ground
					else if (newState is MovementStates.Running or MovementStates.Stable)
					{
						TransitionState(MovementStates.GroundDash);
						return false;
					}
				}
				_applyHorFriction = true;
				_dashActiveCounter = 0f;
				_dashStunCounter = 0f;
				OnDashEnd?.Invoke();
				break;
			}
		}

		return true;
	}

	private void HandleStates()
	{
		if (_stunCounter > 0f)
		{
			TransitionState(MovementStates.Stunned);
		}
		else if (IsGrounded())
		{
			// Ground Jump: If buffered and is grounded / coyote time
			if (
				_jumpCooldownCounter <= 0f
				&& _jumpBufferCounter > 0f
				&& _coyoteTimeCounter > 0f
				&& _rb.linearVelocityY <= 0.01f
			)
			{
				TransitionState(MovementStates.GroundJump);
			}
			// Ground Dash
			else if (_dashCooldownCounter <= 0f && _dashBufferCounter > 0f)
			{
				TransitionState(MovementStates.GroundDash);
			}
			else if (Mathf.Abs(_rb.linearVelocityX) > 0f)
			{
				TransitionState(MovementStates.Running);
			}
			// Stable
			else
			{
				TransitionState(MovementStates.Stable);
			}
		}
		else
		{
			// Air Jump: If player has air jumps and in the air
			if (_jumpCooldownCounter <= 0f && _jumpBufferCounter > 0f && _numAirJumps != 0)
			{
				TransitionState(MovementStates.AirJump);
			}
			// Air Dashing
			else if (
				_playerSettings.AllowAirDash
				&& _dashCooldownCounter <= 0f
				&& _dashBufferCounter > 0f
				&& _numAirDash > 0
			)
			{
				TransitionState(MovementStates.AirDash);
			}
			// In Air
			else
			{
				TransitionState(MovementStates.InAir);
			}
		}
	}
}
