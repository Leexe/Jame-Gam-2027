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
				// Only add platform velocity if it's going upwards
				float platformVelocityAdd = Mathf.Max(0, PlatformVelocity.y);
				_rb.linearVelocity = new Vector2(_rb.linearVelocityX, PlayerSettings.JumpPower + platformVelocityAdd);
				_jumpBufferCounter = 0f;
				_coyoteTimeCounter = 0f;
				_jumpCooldownCounter = PlayerSettings.JumpCooldown;
				OnGroundJump?.Invoke();
				AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Jump_Sfx);
				break;
			}

			case MovementStates.AirJump:
			{
				_rb.linearVelocity = new Vector2(
					_rb.linearVelocityX,
					PlayerSettings.JumpPower * PlayerSettings.AirJumpPowerMult
				);
				_numAirJumps--;
				_jumpCooldownCounter = PlayerSettings.JumpCooldown;
				OnAirJump?.Invoke();
				AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Jump_Sfx);
				break;
			}

			case MovementStates.GroundDash:
			{
				_applyHorFriction = false;
				SetHorSpeed(PlayerSettings.DashPowerMult * PlayerSettings.BaseMoveSpeed * LookDir);
				SetGravity(PlayerSettings.DashGravityMult * PlayerSettings.DefaultGravityScale);
				// Reset dash only if not already in a dash state
				if (_dashActiveCounter <= 0f)
				{
					_dashDir = LookDir;
					OnGroundDash?.Invoke();
					OnDashStart?.Invoke();
					AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Dash_Sfx);
					_dashActiveCounter = PlayerSettings.DashActive;
					_dashStunCounter = PlayerSettings.DashStun;
					_dashCooldownCounter = PlayerSettings.DashCooldown;
					_dashBufferCounter = 0f;
				}
				break;
			}

			case MovementStates.AirDash:
			{
				_applyHorFriction = false;
				SetHorSpeed(PlayerSettings.AirDashPowerMult * PlayerSettings.BaseMoveSpeed * LookDir);
				SetVertSpeed(PlatformVelocity.y + (Rb.linearVelocityY * PlayerSettings.AirDashVertVelocityCut));
				SetGravity(PlayerSettings.DashGravityMult * PlayerSettings.DefaultGravityScale);
				// Reset dash only if not already in a dash state
				if (_dashActiveCounter <= 0f)
				{
					_numAirDash--;
					_dashDir = LookDir;
					OnAirDash?.Invoke();
					OnDashStart?.Invoke();
					AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Dash_Sfx);
					_dashActiveCounter = PlayerSettings.DashActive;
					_dashStunCounter = PlayerSettings.DashStun;
					_dashCooldownCounter = PlayerSettings.DashCooldown;
					_dashBufferCounter = 0f;
				}
				break;
			}

			case MovementStates.ShootPrep:
			{
				_applyHorFriction = false;
				SetGravity(PlayerSettings.ShootingGravityMult * PlayerSettings.DefaultGravityScale);
				_fireDelayCounter = PlayerSettings.FireDelay;
				_fireBufferCounter = 0f;
				// AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Prefire_Sfx);
				break;
			}

			case MovementStates.Shoot:
			{
				OnShoot?.Invoke();
				Vector2 relVel = _rb.linearVelocity - PlatformVelocity;
				SetHorSpeed(
					PlatformVelocity.x
						+ (relVel.x * PlayerSettings.FireVelocityMult.x)
						- (AimDirection.x * PlayerSettings.FireKnockback)
				);
				SetVertSpeed(PlatformVelocity.y + (relVel.y * PlayerSettings.FireVelocityMult.y));
				_fireRateCounter = 1f / PlayerSettings.FireRate;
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
				ResetGravity();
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
				ResetGravity();
				_applyHorFriction = true;
				_dashActiveCounter = 0f;
				_dashStunCounter = 0f;
				OnDashEnd?.Invoke();
				break;
			}

			case MovementStates.ShootPrep:
			{
				if (
					_fireDelayCounter > 0f
					&& newState is MovementStates.Stable or MovementStates.Running or MovementStates.InAir
				)
				{
					return false;
				}

				_applyHorFriction = true;
				_fireDelayCounter = Mathf.Infinity;
				ResetGravity();
				break;
			}
		}

		return true;
	}

	private void HandleStates()
	{
		// Stunned
		if (_stunCounter > 0f)
		{
			TransitionState(MovementStates.Stunned);
		}
		// Shoot Prep
		else if (CanPrepareToShoot)
		{
			TransitionState(MovementStates.ShootPrep);
		}
		// Shoot
		else if (_fireDelayCounter <= 0f)
		{
			TransitionState(MovementStates.Shoot);
		}
		else if (IsGrounded)
		{
			// Relative velocity accounting for moving platforms
			Vector2 relativeVelocity = _rb.linearVelocity - PlatformVelocity;
			// Ground Jump: If buffered and is grounded / coyote time
			if (
				_jumpCooldownCounter <= 0f
				&& _jumpBufferCounter > 0f
				&& _coyoteTimeCounter > 0f
				&& relativeVelocity.y <= 0.01f
			)
			{
				TransitionState(MovementStates.GroundJump);
			}
			// Ground Dash
			else if (_dashCooldownCounter <= 0f && _dashBufferCounter > 0f)
			{
				TransitionState(MovementStates.GroundDash);
			}
			// Running
			else if (Mathf.Abs(relativeVelocity.x) > 0.05f)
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
			// Coyote Junp
			if (_jumpCooldownCounter <= 0f && _jumpBufferCounter > 0f && _coyoteTimeCounter > 0f)
			{
				TransitionState(MovementStates.GroundJump);
			}
			// Air Jump: If player has air jumps and in the air
			else if (_jumpCooldownCounter <= 0f && _jumpBufferCounter > 0f && _numAirJumps != 0)
			{
				TransitionState(MovementStates.AirJump);
			}
			// Air Dashing
			else if (
				PlayerSettings.AllowAirDash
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
