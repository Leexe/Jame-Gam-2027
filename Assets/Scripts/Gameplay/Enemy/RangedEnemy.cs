using System;
using Animancer;
using PrimeTween;
using UnityEngine;

public partial class ElfEnemy : EnemyBase
{
	[Header("References")]
	public AnimancerComponent Animancer;
	public BulletShooter BulletShooter;

	[Header("Movement")]
	public Vector2 PreferredDistance = new(0f, 10000f); // enemy will move so horz distance is within this range
	public float PreferredDistanceBuffer = 2f; // enemy won't start moving until this distance outside of preferredDistance
	public Vector2 WanderDistance = new(1f, 2f); // random movement dist even while in range
	public Vector2 WanderWaitTime = new(1f, 3f);
	public float MoveSpeed = 3f;
	public float WallAvoidanceDist = 1f;
	public float WallClipDist = 0.8f;
	public LayerMask WallLayerMask;
	public bool AlwaysFacePlayer = false;
	public float MovementSharpness = 10f;

	[Header("Attacks")]
	public Vector2 AttackWaitTime = new(3f, 5f);
	public Attack[] Attacks;

	[Header("Knockback")]
	public float KbVelMult = 0.7f;
	public float KbDeathVelMult = 1.5f;
	public float KbTime = 0.5f;
	public float KbMovementSharpness = 4f;

	[Tooltip("Minimum time before this enemy can attack, after being hit by the player")]
	public float DamageRecoveryTime = 1f;

	[Header("Animations")]
	public AnimationClip IdleAnim;
	public AnimationClip WalkingAnim;
	public AnimationClip DamageAnim;
	public AnimationClip DeathAnim;

	//

	private float _goalHVel;
	private float _hVel;

	private float _kbTimer;
	private float _attackTimer;
	private float _attackRecoveryTimer;
	private bool _isRepositioning;

	private AnimancerState _currentAnimationState;
	private Sequence _deathSequence;

	protected override void OnInit()
	{
		_goalHVel = 0f;
		_hVel = 0f;
		_attackTimer = UnityEngine.Random.Range(AttackWaitTime[0], AttackWaitTime[1]);
		AcceptsHits = true;
		PlayAnim(IdleAnim);
		ChangeState(State.Idle);
	}

	private void OnDestroy()
	{
		_deathSequence.Stop();
	}

	protected override void OnFixedUpdate(float fixedDt)
	{
		_kbTimer -= fixedDt;

		// state machine...
		if (CurrentState == State.Idle)
		{
			_goalHVel = 0f;
			if (PlayerInDetectionRange())
			{
				_attackTimer = UnityEngine.Random.Range(AttackWaitTime[0], AttackWaitTime[1]);
				Alert(); // changes state to State.Active
			}
		}
		else if (CurrentState == State.Active)
		{
			if (AlwaysFacePlayer)
			{
				FacePlayer();
			}

			_attackRecoveryTimer -= fixedDt;

			// move toward player
			if (_attackRecoveryTimer > 0f)
			{
				_isRepositioning = false;
			}
			else
			{
				if (!WithinHorzRange(PreferredDistance, PreferredDistanceBuffer))
				{
					_isRepositioning = true;
				}
				else if (WithinHorzRange(PreferredDistance))
				{
					_isRepositioning = false;
				}
			}

			_goalHVel = _isRepositioning
				? TowardPlayer() * (HorzDistFromPlayer() > PreferredDistance[1] ? MoveSpeed : -MoveSpeed)
				: 0f;
			// animations handled at bottom...

			// attack
			if (_attackRecoveryTimer < 0f)
			{
				_attackTimer -= fixedDt;
				if (_attackTimer <= 0f)
				{
					if (PickRandomAttack(out Attack atk))
					{
						if (atk.FacePlayer)
						{
							FacePlayer();
						}
						PlayAnim(atk.Anim);
						_goalHVel = 0f;
						_attackTimer = UnityEngine.Random.Range(AttackWaitTime[0], AttackWaitTime[1]);
						_attackRecoveryTimer = atk.RecoveryTime;
						ChangeState(State.Attacking);
					}
				}
			}
		}
		else if (CurrentState == State.Attacking)
		{
			if (_currentAnimationState.NormalizedTime >= 1f)
			{
				PlayAnim(IdleAnim);
				ChangeState(State.Active);
			}
		}
		else if (CurrentState == State.Damaged)
		{
			if (_currentAnimationState.NormalizedTime >= 1f)
			{
				_attackTimer = Mathf.Max(DamageRecoveryTime, _attackTimer);
				PlayAnim(IdleAnim);
				ChangeState(State.Active);
			}
		}
		else if (CurrentState == State.Dead)
		{
			// do nothing...
			_goalHVel = 0f;
		}

		AdjustGoalVelForWalls();

		// handle active state animation after goalvel adjustment
		if (CurrentState == State.Active)
		{
			AnimationClip targetClip = _goalHVel != 0f ? WalkingAnim : IdleAnim;
			if (_currentAnimationState == null || _currentAnimationState.Clip != targetClip)
			{
				PlayAnim(targetClip);
			}
			if (!AlwaysFacePlayer && _goalHVel != 0f)
			{
				Face(Mathf.Sign(_goalHVel));
			}
		}

		if (_currentAnimationState != null)
		{
			_currentAnimationState.Speed = CurrentTimeScale;
		}

		Move(fixedDt);
	}

	protected override void OnAlert()
	{
		ChangeState(State.Active);
	}

	//

	private void PlayAnim(AnimationClip clip)
	{
		_currentAnimationState?.Stop();
		_currentAnimationState = Animancer.Play(clip);
	}

	private void AdjustGoalVelForWalls()
	{
		if (Mathf.Abs(_goalHVel) < 0.001f)
		{
			_goalHVel = 0f;
			return;
		}

		Vector2 wallCastStart = Rb.position + (Vector2.up * 0.05f);
		Vector2 wallCastDir = Mathf.Sign(_goalHVel) * Vector2.right;
		RaycastHit2D rh = Physics2D.Raycast(wallCastStart, wallCastDir, WallAvoidanceDist, WallLayerMask);

		if (rh)
		{
			_goalHVel = 0f;

			if (rh.distance < WallClipDist)
			{
				_hVel = 0f;
			}

			return;
		}

		Vector2 floorCastStart = Rb.position + (Mathf.Sign(_goalHVel) * WallAvoidanceDist * Vector2.right);
		Vector2 floorCastStart2 = Rb.position + (Mathf.Sign(_goalHVel) * WallClipDist * Vector2.right);
		RaycastHit2D floorHit = Physics2D.Raycast(floorCastStart, Vector2.down, 0.2f, WallLayerMask);
		RaycastHit2D floorHit2 = Physics2D.Raycast(floorCastStart2, Vector2.down, 0.2f, WallLayerMask);

		if (!floorHit)
		{
			_goalHVel = 0f;

			if (!floorHit2)
			{
				_hVel = 0f;
			}

			return;
		}
	}

	private void Move(float fixedDt)
	{
		float sharpness = _kbTimer > 0f ? KbMovementSharpness : MovementSharpness;
		_hVel = Mathf.Lerp(_goalHVel, _hVel, Mathf.Exp(-fixedDt * sharpness));
		Rb.linearVelocityX = _hVel * CurrentTimeScale;
	}

	private bool PickRandomAttack(out Attack attack)
	{
		attack = default;
		int attackIdx = -1;
		int numValidAttacks = 0;

		for (int i = 0; i < Attacks.Length; i++)
		{
			if (WithinHorzRange(Attacks[i].RequiredDistance))
			{
				numValidAttacks += 1;
				if (UnityEngine.Random.value * numValidAttacks <= 1f)
				{
					attackIdx = i;
				}
			}
		}

		if (attackIdx != -1)
		{
			attack = Attacks[attackIdx];
		}

		return attackIdx != -1;
	}

	protected override void OnTakeDamage(Bullet b)
	{
		if (CurrentState is not (State.Damaged or State.Dead))
		{
			Alert();
		}

		if (CurrentState == State.Dead)
		{
			return;
		}

		if (BulletShooter != null)
		{
			BulletShooter.StopShooting();
		}

		// deal knockback
		Health.TakeDamage(b.Damage, false);
		if (Health.IsDead)
		{
			_hVel = KbDeathVelMult * b.Velocity.x;
			_kbTimer = KbTime;
			PlayAnim(DeathAnim);
			ChangeState(State.Dead);

			// delay so the enemy gets hit by every shotgun shot, even though 
			// only like one of them was needed to kill the guy
			_deathSequence = Sequence.Create()
				.ChainDelay(0.05f)
				.ChainCallback(() => AcceptsHits = false);
		}
		else
		{
			_hVel = KbVelMult * b.Velocity.x;
			_kbTimer = KbTime;
			PlayAnim(DamageAnim);
			ChangeState(State.Damaged);
		}
	}

	//

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(Rb.position, DetectionRadius);
	}

	[Serializable]
	public struct Attack
	{
		public AnimationClip Anim;
		public Vector2 RequiredDistance;
		public bool FacePlayer;
		public float RecoveryTime;
	}
}
