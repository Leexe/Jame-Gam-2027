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
	private CinemachineImpulseSource _shootImpulse;

	[SerializeField]
	private CinemachineImpulseSource _hurtImpulse;

	private Vector3 _rightHorizontal = new(1, 0, 0);

	[Header("Settings")]
	[SerializeField]
	private float _shootShakeStrength = 0.08f;

	[SerializeField]
	private float _hurtShakeStrength = 0.15f;

	[Title("Debugging")]
	private void OnEnable()
	{
		_playerShootingController.OnShoot += ShootShake;
		_health.OnDamage += HurtShake;
	}

	[Button]
	private void ShootShake(Vector3 origin, float lookAngle)
	{
		_shootImpulse.GenerateImpulseWithVelocity(-_movement.AimDirection * _shootShakeStrength);
	}

	[Button]
	private void HurtShake(float _, float _1, float _2)
	{
		_hurtImpulse.GenerateImpulseWithVelocity(_rightHorizontal * _hurtShakeStrength);
	}
}
