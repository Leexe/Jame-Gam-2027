using System;
using System.Collections.Generic;
using AfterImages;
using Animancer;
using PrimeTween;
using Sirenix.OdinInspector;
using UnityEngine;

public partial class BossEnemy : EnemyBase
{
	[Header("References")]
	public AnimancerComponent Animancer;
	public BulletShooter[] BulletShooters = new BulletShooter[0];
	public SpriteGroup VisualSpriteGroup;
	public AfterImagesVfx AfterImages;

	[Header("Damage Flash")]
	public Color DamageFlashColor = Color.red;
	public float DamageFlashTime = 0.3f;

	[Title("Movement")]
	[Tooltip("Average units per second between the Teleport Ability's points")]
	[Min(0f)]
	public float MoveSpeed = 3f;

	[Tooltip("Seconds to wait at each movement point. Set to 0 for continuous movement")]
	[Min(0f)]
	public float PointPauseDuration = 0.5f;

	public LayerMask WallLayerMask;
	public bool AlwaysFacePlayer = false;

	[Tooltip("0 moves at constant speed, 1 eases in and out at each point")]
	[Range(0f, 1f)]
	public float MovementSharpness = 1f;

	[Min(0f)]
	public float BobAmplitude = 0.5f;

	[Min(1)]
	public int BobCycles = 2;

	[Header("Attacks")]
	public Vector2 AttackWaitTime = new(3f, 5f);
	public Vector2 AttackWaitTimePhase2 = new(2f, 3f);
	public float Phase2HealthThreshold = 0.5f;
	public Attack[] Phase1Attacks;
	public Attack[] Phase2Attacks;

	[Header("Animations")]
	[Range(0f, 1f)]
	public float Phase2SlowedScale = 0.5f;
	public AnimationClip IdleAnim;
	public AnimationClip PhaseChangeAnim;
	public AnimationClip DeathAnim;

	[Header("After Image Settings")]
	[SerializeField]
	private AfterimageSettings _afterImageSettings;

	//

	private float _attackTimer;
	private Attack _currentAttack;
	private readonly List<Attack> _previousAttacks = new();
	private bool _isPhase2 = false;

	private TeleportAbility _teleport;
	private int _targetIndex;
	private int _direction = 1;
	private Vector2 _moveStart;
	private float _moveProgress;
	private float _pointPauseRemaining;

	private float _damageFlashTimer;

	private AnimancerState _currentAnimationState;
	private Sequence _deathSequence;

	public bool IsPhase2 => Health.GetNormalizedHealth <= Phase2HealthThreshold;

	protected override void OnInit()
	{
		if (TryGetComponent(out _teleport))
		{
			_teleport.Teleported += OnTeleported;
		}

		_attackTimer = UnityEngine.Random.Range(AttackWaitTime[0], AttackWaitTime[1]);
		AcceptsHits = true;
		PlayAnim(IdleAnim);
		ChangeState(State.Idle);
		AfterImages.StartImages(_afterImageSettings);
	}

	private void OnDestroy()
	{
		if (_teleport)
		{
			_teleport.Teleported -= OnTeleported;
		}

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
					SlowedScale = Phase2SlowedScale;

					PlayAnim(PhaseChangeAnim);
					ChangeState(State.Damaged);
				}
				else if (PickRandomAttack(out Attack atk))
				{
					_currentAttack = atk;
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
				_currentAttack = null;
				PlayAnim(IdleAnim);
				ChangeState(State.Active);
			}
		}

		if (CurrentState != State.Dead && _currentAttack?.StopMovement != true)
		{
			MoveBetweenPoints(fixedDt);
		}

		if (_currentAnimationState != null)
		{
			_currentAnimationState.Speed = CurrentTimeScale;
		}
	}

	private void OnTeleported(Transform point)
	{
		// Restart from the landing point instead of continuing the old tween.
		_moveProgress = 0f;
		_pointPauseRemaining = 0f;
		_targetIndex = Mathf.Max(0, Array.IndexOf(_teleport.TeleportPoints, point));
	}

	private void MoveBetweenPoints(float fixedDt)
	{
		if (fixedDt <= 0f || MoveSpeed <= 0f || !_teleport)
		{
			return;
		}

		if (_pointPauseRemaining > 0f)
		{
			_pointPauseRemaining -= fixedDt;
			return;
		}

		Transform[] points = _teleport.TeleportPoints;
		if (points.Length < 2)
		{
			return;
		}

		Transform target = points[_targetIndex];
		if (target)
		{
			if (!MoveToPoint(target.position, fixedDt))
			{
				return;
			}

			_pointPauseRemaining = PointPauseDuration;
		}

		_moveProgress = 0f;
		if (_targetIndex == 0 || _targetIndex == points.Length - 1)
		{
			_direction = _targetIndex == 0 ? 1 : -1;
		}
		_targetIndex += _direction;
	}

	private bool MoveToPoint(Vector2 end, float fixedDt)
	{
		if (_moveProgress == 0f)
		{
			_moveStart = Rb.position;
		}

		float distance = Vector2.Distance(_moveStart, end);
		if (distance == 0f)
		{
			return true;
		}

		// Advance with the same scaled physics time as the boss's attacks
		_moveProgress = Mathf.Min(1f, _moveProgress + (fixedDt * MoveSpeed / distance));
		float eased = PrimeTween.Easing.Evaluate(_moveProgress, Ease.InOutSine);
		float t = Mathf.Lerp(_moveProgress, eased, MovementSharpness);
		var position = Vector2.Lerp(_moveStart, end, t);
		float yOffset = Mathf.Sin(_moveProgress * Mathf.PI * 2f * BobCycles) * BobAmplitude;
		position.y += yOffset;
		Rb.MovePosition(position);
		return _moveProgress >= 1f;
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
		// Can't take damage in certain states
		if (CurrentState is State.Dead or State.Damaged || _currentAttack?.Invincible == true)
		{
			return;
		}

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
			AfterImages.EndImages();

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

	private void OnReset() { }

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
		public bool Invincible;
		public float RecoveryTime;
	}
}
