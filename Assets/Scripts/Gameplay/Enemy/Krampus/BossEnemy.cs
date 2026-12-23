using System;
using System.Collections.Generic;
using Animancer;
using PrimeTween;
using UnityEngine;

public partial class BossEnemy : EnemyBase
{
	[Header("References")]
	public AnimancerComponent Animancer;
	public BulletShooter[] BulletShooters = new BulletShooter[0];
	public SpriteGroup VisualSpriteGroup;

	[Header("Damage Flash")]
	public Color DamageFlashColor = Color.red;
	public float DamageFlashTime = 0.3f;

	[Header("Movement")]
	public float MoveSpeed = 3f;
	public LayerMask WallLayerMask;
	public bool AlwaysFacePlayer = false;
	public float MovementSharpness = 1f;

	[Header("Attacks")]
	public Vector2 AttackWaitTime = new(3f, 5f);
	public Vector2 AttackWaitTimePhase2 = new(2f, 3f);
	public float Phase2HealthThreshold = 0.5f;
	public Attack[] Phase1Attacks;
	public Attack[] Phase2Attacks;

	[Header("Animations")]
	public AnimationClip IdleAnim;
	public AnimationClip PhaseChangeAnim;
	public AnimationClip DeathAnim;

	//

	private float _attackTimer;
	private readonly List<Attack> _previousAttacks = new();
	private bool _isPhase2 = false;

	private float _damageFlashTimer;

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

	protected override void OnUpdate(float dt)
	{
		_damageFlashTimer -= dt;
		float t = Mathf.Clamp01(_damageFlashTimer / DamageFlashTime);
		VisualSpriteGroup.Color = Color.Lerp(Color.white, DamageFlashColor, t);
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
				// check for phase change.
				if (Health.GetNormalizedHealth < Phase2HealthThreshold && !_isPhase2)
				{
					_isPhase2 = true;
					PlayAnim(PhaseChangeAnim);
					ChangeState(State.Damaged);
				}
				else if (PickRandomAttack(out Attack atk))
				{
					if (atk.FacePlayer)
					{
						FacePlayer();
					}
					PlayAnim(atk.Anim);
					Vector2 waitTime = _isPhase2 ? AttackWaitTimePhase2 : AttackWaitTime;
					_attackTimer = UnityEngine.Random.Range(waitTime[0], waitTime[1]);
					ChangeState(State.Attacking);
				}
			}
		}
		// we're using this state as the phase change state.
		else if (CurrentState == State.Damaged)
		{
			if (_currentAnimationState.NormalizedTime >= 1f)
			{
				ChangeState(State.Active);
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

		if (_currentAnimationState != null)
		{
			_currentAnimationState.Speed = CurrentTimeScale;
		}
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

	private bool PickRandomAttack(out Attack attack)
	{
		attack = default;
		int attackIdx = -1;
		int numValidAttacks = 0;

		Attack[] attacks = _isPhase2 ? Phase2Attacks : Phase1Attacks;

		for (int i = 0; i < attacks.Length; i++)
		{
			int lastUsedAt = _previousAttacks.IndexOf(attacks[i]);
			if (lastUsedAt == -1 || lastUsedAt >= attacks[i].RepeatAfter)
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

			_previousAttacks.Insert(0, attack);
			if (_previousAttacks.Count > 20)
			{
				_previousAttacks.RemoveAt(_previousAttacks.Count - 1);
			}
		}

		return attackIdx != -1;
	}

	protected override void OnTakeDamage(Bullet b)
	{
		// doesn't take damage during phase transition
		if (CurrentState is State.Dead or State.Damaged)
		{
			return;
		}

		// deal knockback
		Health.TakeDamage(b.Damage, false);
		_damageFlashTimer = DamageFlashTime;

		if (Health.IsDead)
		{
			PlayAnim(DeathAnim);
			ChangeState(State.Dead);

			// stop bullets
			foreach (BulletShooter bs in BulletShooters)
			{
				bs.StopShooting();
			}

			// delay so the enemy gets hit by every shotgun shot, even though
			// only like one of them was needed to kill the guy
			_deathSequence = Sequence.Create().ChainDelay(0.05f).ChainCallback(() => AcceptsHits = false);
		}
	}

	//

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(Rb.position, DetectionRadius);
	}

	[Serializable]
	public class Attack
	{
		public AnimationClip Anim;
		public bool FacePlayer;

		[Tooltip("How many other attacks must happen before this attack can appear again")]
		public int RepeatAfter = 1;
		public bool StopMovement;
		public float RecoveryTime;
	}
}
