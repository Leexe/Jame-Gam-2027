using Sirenix.OdinInspector;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerCameraShakeController : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private MyCharacterController _movement;

	[SerializeField]
	private HealthController _health;

	[SerializeField]
	private PlayerShootingController _playerShootingController;

	[SerializeField]
	private PlayerAnimationsController _playerAnimationsController;

	[SerializeField]
	private CinemachineImpulseSource _shootImpulse;

	[SerializeField]
	private CinemachineImpulseSource _hurtImpulse;

	[Header("Settings")]
	[SerializeField]
	private float _shootShakeStrength = 0.08f;

	[SerializeField]
	private float _hurtShakeStrength = 0.15f;

	private void OnEnable()
	{
		_playerShootingController.OnShoot += ShootShake;
		_health.OnDamage += HandleDamage;
		_playerAnimationsController.OnDeathExplosion += HurtShake;
	}

	private void OnDisable()
	{
		if (_playerShootingController)
		{
			_playerShootingController.OnShoot -= ShootShake;
		}
		if (_health)
		{
			_health.OnDamage -= HandleDamage;
		}
		if (_playerAnimationsController)
		{
			_playerAnimationsController.OnDeathExplosion -= HurtShake;
		}
	}

	private void HandleDamage(float _, float _1, float _2) => HurtShake();

	[Title("Debugging")]
	[Button]
	private void ShootShake(Vector3 origin, float lookAngle)
	{
		_shootImpulse.GenerateImpulseWithVelocity(-_movement.AimDirection * _shootShakeStrength);
	}

	[Button]
	private void HurtShake()
	{
		_hurtImpulse.GenerateImpulseWithVelocity(Vector3.right * _hurtShakeStrength);
	}
}
