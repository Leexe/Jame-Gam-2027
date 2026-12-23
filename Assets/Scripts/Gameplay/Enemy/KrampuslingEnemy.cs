using Animancer;
using FMODUnity;
using UnityEngine;

public sealed class KrampuslingEnemy : EnemyBase
{
	[Header("Attack")]
	[SerializeField]
	private BulletShooter _bulletShooter;

	[SerializeField]
	private FirePillarAttack _wave;

	[SerializeField, Min(0f)]
	private float _attackCooldown = 2f;

	[Header("Animations")]
	[SerializeField]
	private AnimancerComponent _animancer;

	[SerializeField]
	private AnimationClip _idle;

	[SerializeField]
	private AnimationClip _cast;

	[SerializeField]
	private AnimationClip _hurt;

	[SerializeField]
	private AnimationClip _death;

	[Header("Sfx")]
	[SerializeField]
	private EventReference _attackSfx;

	private PlayerController _player;
	private AnimancerState _animation;
	private float _cooldown;

	private bool CanTargetPlayer =>
		_player && _player.isActiveAndEnabled && _player.IsAlive && PlayerInDetectionRange();

	protected override void OnInit()
	{
		Play(State.Idle, _idle);
	}

	private void Start()
	{
		MyCharacterController player = GameManager.Instance.Player;
		_player = player.GetComponent<PlayerController>();
	}

	private void OnEnable()
	{
		GameManager.Instance.OnLevelReset += Respawn;
	}

	private void OnDisable()
	{
		if (GameManager.Instance)
		{
			GameManager.Instance.OnLevelReset -= Respawn;
		}
	}

	protected override void OnFixedUpdate(float fixedDt)
	{
		_animation.Speed = CurrentTimeScale;
		if (fixedDt <= 0f)
		{
			return;
		}

		if (CurrentState != State.Idle)
		{
			if (_animation.NormalizedTime < 1f)
			{
				return;
			}

			if (CurrentState == State.Dead)
			{
				return;
			}

			Play(State.Idle, _idle);
		}

		if (CurrentState != State.Attacking)
		{
			_cooldown -= fixedDt;
		}
		if (CanTargetPlayer)
		{
			FacePlayer();
			if (_cooldown <= 0f)
			{
				Play(State.Attacking, _cast);
				_cooldown = _attackCooldown;
			}
		}
	}

	public void PlayAttackSound()
	{
		AudioManager.Instance.PlayOneShot(_attackSfx);
	}

	public void ReleaseWave()
	{
		if (CurrentState != State.Attacking || !CanTargetPlayer)
		{
			return;
		}

		_wave.SpawnInDirection(Root.localScale.x);
	}

	protected override void OnTakeDamage(Bullet bullet)
	{
		if (!Health.TakeDamage(bullet.Damage, false))
		{
			return;
		}

		if (_bulletShooter)
		{
			_bulletShooter.StopShooting();
		}

		if (Health.IsDead)
		{
			AcceptsHits = false;
			EntityCollider.enabled = false;
			Play(State.Dead, _death);
			AudioManager.Instance.PlayOneShot(FMODEvents.Instance.EnemyDeath_Sfx);
		}
		else
		{
			Play(State.Damaged, _hurt);
			AudioManager.Instance.PlayOneShot(FMODEvents.Instance.EnemyHurt_Sfx);
		}
	}

	private void Respawn()
	{
		Play(State.Idle, _idle);
		Health.Revive();
		AcceptsHits = true;
		EntityCollider.enabled = true;
		_cooldown = 0f;
	}

	private void Play(State state, AnimationClip clip)
	{
		ChangeState(state);
		_animation = _animancer.Play(clip);
		_animation.Time = 0f;
	}
}
