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

	[Header("Dash Lines")]
	[SerializeField]
	private Vector2 _dashLineSpeedRange = new(4f, 8f);

	private ParticleSystem.MainModule _snowMain;
	private ParticleSystem.MainModule _dashMain;
	private ParticleSystem.VelocityOverLifetimeModule _dashVel;

	private void OnEnable()
	{
		_characterController.OnDashStart += HandleDashStart;
		_characterController.OnDashEnd += HandleDashEnd;
		_snowMain = _snowParticles.main;
		_dashMain = _dashLineParticles.main;
		_dashVel = _dashLineParticles.velocityOverLifetime;
		DisableEmitting();
	}

	private void OnDisable()
	{
		if (_characterController)
		{
			_characterController.OnDashStart -= HandleDashStart;
			_characterController.OnDashEnd -= HandleDashEnd;
		}
	}

	private void Update()
	{
		float simSpeed = TimeManager.Instance.GetTimestoppedTimeScale(0f);

		_snowMain.simulationSpeed = simSpeed;
		_dashMain.simulationSpeed = simSpeed;
	}

	private void HandleDashStart()
	{
		_dashVel.enabled = true;
		_dashVel.space = ParticleSystemSimulationSpace.World;

		float dir = -_characterController.LookDir;
		_dashVel.x = new ParticleSystem.MinMaxCurve(dir * _dashLineSpeedRange.x, dir * _dashLineSpeedRange.y);
		_dashVel.y = new ParticleSystem.MinMaxCurve(0f, 0f);
		_dashVel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

		_snowParticles.Play();
		_dashLineParticles.Play();
	}

	private void HandleDashEnd()
	{
		DisableEmitting();
	}

	private void DisableEmitting()
	{
		_snowParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
		_dashLineParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
	}
}
