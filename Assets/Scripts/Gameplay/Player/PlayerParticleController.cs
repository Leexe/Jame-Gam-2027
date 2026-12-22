using UnityEngine;

public class PlayerParticleController : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private MyCharacterController _characterController;

	[SerializeField]
	private ParticleSystem _snowParticles;

	[SerializeField]
	private ParticleSystem _dashLineParticles;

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

	private ParticleSystem.MainModule _snowMain;
	private ParticleSystem.MainModule _dashMain;
	private ParticleSystem.VelocityOverLifetimeModule _dashVel;

	private bool _isDashing;
	private Vector2 _lastPosition;
	private float _snowDistanceAccum;
	private float _dashLineDistanceAccum;

	private void OnEnable()
	{
		_characterController.OnDashStart += HandleDashStart;
		_characterController.OnDashEnd += HandleDashEnd;
		_snowMain = _snowParticles.main;
		_dashMain = _dashLineParticles.main;
		_dashVel = _dashLineParticles.velocityOverLifetime;

		var snowEmission = _snowParticles.emission;
		snowEmission.enabled = false;
		var dashEmission = _dashLineParticles.emission;
		dashEmission.enabled = false;
	}

	private void OnDisable()
	{
		if (_characterController)
		{
			_characterController.OnDashStart -= HandleDashStart;
			_characterController.OnDashEnd -= HandleDashEnd;
		}
		_isDashing = false;
	}

	private void Update()
	{
		float simSpeed = TimeManager.Instance.GetTimestoppedTimeScale(0f);

		_snowMain.simulationSpeed = simSpeed;
		_dashMain.simulationSpeed = simSpeed;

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

	private void HandleDashStart()
	{
		_dashVel.enabled = true;
		_dashVel.space = ParticleSystemSimulationSpace.World;

		float dir = -_characterController.LookDir;
		_dashVel.x = new ParticleSystem.MinMaxCurve(dir * _dashLineSpeedRange.x, dir * _dashLineSpeedRange.y);
		_dashVel.y = new ParticleSystem.MinMaxCurve(0f, 0f);
		_dashVel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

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
}
