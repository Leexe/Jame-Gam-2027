using UnityEngine;

public class PlayerParticleController : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private MyCharacterController _characterController;

	[SerializeField]
	private PlayerShootingController _shootingController;

	[SerializeField]
	private HealthController _playerHealth;

	[SerializeField]
	private ParticleSystem _snowParticles;

	[SerializeField]
	private ParticleSystem _dashLineParticles;

	[SerializeField]
	private ParticleSystem _shotgunBurst;

	[SerializeField]
	private ParticleSystem _bleedParticles;

	[Header("Emission")]
	[SerializeField]
	[Tooltip("Initial burst count on dash start")]
	private int _snowBurstCount = 8;

	[SerializeField]
	[Tooltip("Initial burst count on dash start")]
	private int _dashLineBurstCount = 8;

	[SerializeField]
	[Tooltip("Particles spawned per unit of distance traveled while dashing")]
	private float _snowPerUnit = 4f;

	[SerializeField]
	[Tooltip("Particles spawned per unit of distance traveled while dashing")]
	private float _dashLinesPerUnit = 4f;

	[Header("Dash Lines")]
	[SerializeField]
	private Vector2 _dashLineSpeedRange = new(4f, 8f);

	private ParticleSystem.MainModule[] _mainModules;
	private ParticleSystem.VelocityOverLifetimeModule _dashVelocity;
	private float _lastSimulationSpeed;

	private bool _isDashing;
	private Vector2 _lastPosition;
	private float _snowDistanceAccum;
	private float _dashLineDistanceAccum;

	private void Awake()
	{
		ParticleSystem[] systems = GetComponentsInChildren<ParticleSystem>(true);
		_mainModules = System.Array.ConvertAll(systems, system => system.main);
	}

	private void OnEnable()
	{
		_characterController.OnDashStart += HandleDashStart;
		_characterController.OnDashEnd += HandleDashEnd;
		_shootingController.OnShoot += HandleShoot;
		_playerHealth.OnDamage += ShowDamageVfx;
		_playerHealth.OnRegen += HideDamageVfx;
		_playerHealth.OnDeath += HideDamageVfx;

		_dashVelocity = _dashLineParticles.velocityOverLifetime;
		_lastSimulationSpeed = -1f;
	}

	private void OnDisable()
	{
		if (_characterController)
		{
			_characterController.OnDashStart -= HandleDashStart;
			_characterController.OnDashEnd -= HandleDashEnd;
		}
		if (_shootingController)
		{
			_shootingController.OnShoot -= HandleShoot;
		}
		if (_playerHealth)
		{
			_playerHealth.OnDamage -= ShowDamageVfx;
			_playerHealth.OnRegen -= HideDamageVfx;
			_playerHealth.OnDeath -= HideDamageVfx;
		}

		_isDashing = false;
	}

	private void Update()
	{
		float simulationSpeed = TimeManager.Instance.GetTimestoppedTimeScale(0f);
		if (!Mathf.Approximately(simulationSpeed, _lastSimulationSpeed))
		{
			for (int i = 0; i < _mainModules.Length; i++)
			{
				_mainModules[i].simulationSpeed = simulationSpeed;
			}
			_lastSimulationSpeed = simulationSpeed;
		}

		if (!_isDashing)
		{
			return;
		}

		Vector2 currentPos = _characterController.transform.position;
		float dist = Vector2.Distance(currentPos, _lastPosition);
		_lastPosition = currentPos;

		EmitOverDistance(_snowParticles, dist, _snowPerUnit, ref _snowDistanceAccum);
		EmitOverDistance(_dashLineParticles, dist, _dashLinesPerUnit, ref _dashLineDistanceAccum);
	}

	private void EmitOverDistance(ParticleSystem ps, float dist, float ratePerUnit, ref float accumulator)
	{
		if (ratePerUnit <= 0f)
		{
			return;
		}

		accumulator += dist * ratePerUnit;
		int count = Mathf.FloorToInt(accumulator);
		if (count > 0)
		{
			ps.Emit(count);
			accumulator -= count;
		}
	}

	private void HandleShoot(Vector3 origin, float angle)
	{
		_shotgunBurst.Stop(true, ParticleSystemStopBehavior.StopEmitting);
		_shotgunBurst.transform.SetPositionAndRotation(origin, Quaternion.Euler(0f, 0f, angle));
		_shotgunBurst.Play(true);
	}

	private void HandleDashStart()
	{
		float dir = -_characterController.LookDir;
		_dashVelocity.x = new ParticleSystem.MinMaxCurve(dir * _dashLineSpeedRange.x, dir * _dashLineSpeedRange.y);

		_isDashing = true;
		_lastPosition = _characterController.transform.position;
		_snowDistanceAccum = 0f;
		_dashLineDistanceAccum = 0f;

		if (_snowBurstCount > 0)
		{
			_snowParticles.Emit(_snowBurstCount);
		}

		if (_dashLineBurstCount > 0)
		{
			_dashLineParticles.Emit(_dashLineBurstCount);
		}
	}

	private void HandleDashEnd()
	{
		_isDashing = false;
	}

	private void ShowDamageVfx(float _, float _2, float _3)
	{
		_bleedParticles.Play(true);
	}

	private void HideDamageVfx(float _, float _2, float _3)
	{
		HideDamageVfx();
	}

	private void HideDamageVfx()
	{
		_bleedParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
	}
}
