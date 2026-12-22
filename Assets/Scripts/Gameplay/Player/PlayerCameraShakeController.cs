using Sirenix.OdinInspector;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerCameraShakeController : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private MyCharacterController _movement;

	[SerializeField]
	private PlayerShootingController _playerShootingController;

	[SerializeField]
	private CinemachineImpulseSource _shootImpulse;

	[SerializeField]
	private CinemachineImpulseSource _hurtImpulse;

	[Header("Settings")]
	[SerializeField]
	private float _shootShakeStrength = 0.15f;

	[Title("Debugging")]
	private void OnEnable()
	{
		_playerShootingController.OnShoot += ShootShake;
	}

	private void OnDisable() { }

	[Button]
	private void ShootShake(Vector3 origin, float lookAngle)
	{
		_shootImpulse.GenerateImpulseWithVelocity(-_movement.AimDirection * _shootShakeStrength);
	}

	[Button]
	private void HurtShake()
	{
		// _hurtImpulse.GenerateImpulseWithVelocity(_movement.knockback.normalized * 0.15f);
	}
}
