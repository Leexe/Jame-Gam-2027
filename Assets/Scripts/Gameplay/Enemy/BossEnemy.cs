using System;
using Animancer;
using PrimeTween;
using UnityEngine;

public partial class BossEnemy : EnemyBase
{
	[Header("References")]
	public AnimancerComponent Animancer;
	public BulletShooter BulletShooter;

	[Header("Movement")]
	public Vector2 PreferredDistance = new(0f, 10000f); // enemy will move so horz distance is within this range
	public float PreferredDistanceBuffer = 2f; // enemy won't start moving until this distance outside of preferredDistance
	public float MoveSpeed = 3f;
	public LayerMask WallLayerMask;
	public bool AlwaysFacePlayer = false;
	public float MovementSharpness = 1f;

	[Header("Attacks")]
	public Vector2 AttackWaitTime = new(3f, 5f);
	public float Phase2HealthThreshold = 0.5f;
	public Attack[] Phase1Attacks;
	public Attack[] Phase2Attacks;

	[Header("Animations")]
	public AnimationClip IdleAnim;
	public AnimationClip DeathAnim;

	//

	private float _attackTimer;

	private AnimancerState _currentAnimationState;
	private Sequence _deathSequence;

	public bool IsPhase2 => Health.GetNormalizedHealth <= Phase2HealthThreshold;

	protected override void OnInit()
	{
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
		// state machine...
		if (CurrentState == State.Idle)
		{
			Alert();
		}
		else if (CurrentState == State.Active)
		{
			if (AlwaysFacePlayer)
			{
				FacePlayer();
			}

			// attack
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
					_attackTimer = UnityEngine.Random.Range(AttackWaitTime[0], AttackWaitTime[1]);
					ChangeState(State.Attacking);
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
		else if (CurrentState == State.Dead)
		{
			// do nothing...
		}

		AdjustGoalVelForWalls();

		// handle active state animation after goalvel adjustment
		// if (CurrentState == State.Active)
		// {
		// 	AnimationClip targetClip = _goalHVel != 0f ? WalkingAnim : IdleAnim;
		// 	if (_currentAnimationState == null || _currentAnimationState.Clip != targetClip)
		// 	{
		// 		PlayAnim(targetClip);
		// 	}
		// 	if (!AlwaysFacePlayer && _goalHVel != 0f)
		// 	{
		// 		Face(Mathf.Sign(_goalHVel));
		// 	}
		// }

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

	private void AdjustGoalVelForWalls() { }

	private void Move(float fixedDt) { }

	private bool PickRandomAttack(out Attack attack)
	{
		attack = default;
		int attackIdx = -1;
		int numValidAttacks = 0;

		Attack[] attacks = true ? Phase1Attacks : Phase2Attacks;

		for (int i = 0; i < attacks.Length; i++)
		{
			if (WithinHorzRange(attacks[i].RequiredDistance))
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
			attack = attacks[attackIdx];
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
			PlayAnim(DeathAnim);
			ChangeState(State.Dead);

			// delay so the enemy gets hit by every shotgun shot, even though
			// only like one of them was needed to kill the guy
			_deathSequence = Sequence.Create().ChainDelay(0.05f).ChainCallback(() => AcceptsHits = false);
		}
		else
		{
			// PlayAnim(DamageAnim);
			// ChangeState(State.Damaged);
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
