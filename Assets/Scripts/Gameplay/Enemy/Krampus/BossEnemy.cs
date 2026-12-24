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

	[SerializeField]
	private GameObject _visual;

	[SerializeField]
	private IciclesAbility _icicles;

	[SerializeField]
	private FirePillarsAbility _firePillars;

	[SerializeField]
	private PlatformsAbility _platforms;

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
	public AnimationClip SpawnAnim;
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
	private Vector3 _spawnPosition;
	private float _phase1SlowedScale;

	public bool IsPhase2 => Health.GetNormalizedHealth <= Phase2HealthThreshold;

#if UNITY_EDITOR
	private void OnValidate()
	{
		if (!_icicles)
		{
			TryGetComponent(out _icicles);
		}
		if (!_firePillars)
		{
			TryGetComponent(out _firePillars);
		}
		if (!_platforms)
		{
			TryGetComponent(out _platforms);
		}
	}
#endif

	protected override void OnInit()
	{
		_spawnPosition = transform.position;
		_phase1SlowedScale = SlowedScale;
		if (TryGetComponent(out _teleport))
		{
			_teleport.Teleported += OnTeleported;
		}
	}

	private void OnDestroy()
	{
		if (_teleport)
		{
			_teleport.Teleported -= OnTeleported;
		}
	}

	public void Spawn()
	{
		// A reset can interrupt the teleport while the body is hidden.
		_visual.SetActive(true);
		gameObject.SetActive(true);
		AcceptsHits = false;
		EntityCollider.enabled = false;
		FacePlayer();
		ChangeState(State.Idle);
		AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Teleport_Sfx);
		AudioManager.Instance.PlayMusic(FMODEvents.Instance.Boss_Bgm);
		PlayAnim(SpawnAnim);
	}

	public void ResetFight()
	{
		if (_currentAnimationState == null)
		{
			return;
		}

		StopAttacks();
		AfterImages.EndImages(0f);
		_currentAnimationState.Stop();
		_currentAnimationState = null;
		AcceptsHits = false;
		EntityCollider.enabled = false;
		_currentAttack = null;
		_previousAttacks.Clear();
		_isPhase2 = false;
		SlowedScale = _phase1SlowedScale;
		_damageFlashTimer = 0f;
		VisualSpriteGroup.Color = Color.white;
		_targetIndex = 0;
		_direction = 1;
		_moveProgress = 0f;
		_pointPauseRemaining = 0f;
		Rb.linearVelocity = Vector2.zero;
		Health.Revive();
		gameObject.SetActive(false);
		transform.position = _spawnPosition;
	}

	protected override void OnUpdate(float dt)
	{
		_damageFlashTimer -= dt;
		float t = Mathf.Clamp01(_damageFlashTimer / DamageFlashTime);
		VisualSpriteGroup.Color = Color.Lerp(Color.white, DamageFlashColor, t);
	}

	protected override void OnFixedUpdate(float fixedDt)
	{
		// The spawn and death clips play at normal speed even during time slow.
		if (CurrentState == State.Idle)
		{
			if (_currentAnimationState.NormalizedTime >= 1f)
			{
				_attackTimer = UnityEngine.Random.Range(AttackWaitTime.x, AttackWaitTime.y);
				AcceptsHits = true;
				EntityCollider.enabled = true;
				PlayAnim(IdleAnim);
				ChangeState(State.Active);
				AfterImages.StartImages(_afterImageSettings);
			}
			return;
		}
		if (CurrentState == State.Dead)
		{
			return;
		}

		if (CurrentState == State.Active)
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
				PlayAnim(IdleAnim);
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

		if (_currentAttack?.StopMovement != true)
		{
			MoveBetweenPoints(fixedDt);
		}

		_currentAnimationState.Speed = CurrentTimeScale;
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

	private void PlayAnim(AnimationClip clip)
	{
		_currentAnimationState?.Stop();
		_currentAnimationState = Animancer.Play(clip);
		_currentAnimationState.Time = 0f;
		_currentAnimationState.Speed = 1f;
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
		if (!AcceptsHits || CurrentState == State.Damaged || _currentAttack?.Invincible == true)
		{
			return;
		}

		if (Health.TakeDamage(b.Damage, false))
		{
			AudioManager.Instance.PlayOneShot(FMODEvents.Instance.EnemyHurt_Sfx);
			_damageFlashTimer = DamageFlashTime;

			if (!_isPhase2 && IsPhase2 && !Health.IsDead)
			{
				EnterPhase2();
			}
		}
	}

	public AnimancerState PlayDeath()
	{
		AcceptsHits = false;
		EntityCollider.enabled = false;
		Rb.linearVelocity = Vector2.zero;
		ChangeState(State.Dead);
		AudioManager.Instance.PlayOneShot(FMODEvents.Instance.BossDeath_Sfx);
		AudioManager.Instance.StopMusic();
		StopAttacks();
		AfterImages.EndImages();
		PlayAnim(DeathAnim);
		return _currentAnimationState;
	}

	private void StopAttacks()
	{
		foreach (BulletShooter shooter in BulletShooters)
		{
			if (shooter)
			{
				shooter.StopShooting();
			}
		}

		if (_icicles)
		{
			_icicles.ClearIcicles();
		}
		if (_firePillars)
		{
			_firePillars.ClearPillars();
		}
		if (_platforms)
		{
			_platforms.RestorePlatforms();
		}
	}

	private void EnterPhase2()
	{
		_isPhase2 = true;
		SlowedScale = Phase2SlowedScale;

		_currentAttack = null;
		_attackTimer = 0f;

		ChangeState(State.Damaged);
		PlayAnim(PhaseChangeAnim);
		AudioManager.Instance.PlayOneShot(FMODEvents.Instance.SecondPhase_Sfx);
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
		public bool Invincible;
		public float RecoveryTime;
	}
}
