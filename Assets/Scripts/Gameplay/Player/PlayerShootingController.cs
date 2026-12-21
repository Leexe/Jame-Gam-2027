using System;
using UnityEngine;

public class PlayerShootingController : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private MyCharacterController _movement;

	[SerializeField]
	private Transform _shootPoint;

	[SerializeField]
	private PlayerSettingsSO _playerSettings;

	// Events
	public Action OnShoot;

	private void OnEnable()
	{
		_movement.OnShoot += Shoot;
	}

	private void OnDisable()
	{
		if (_movement)
		{
			_movement.OnShoot -= Shoot;
		}
	}

	private void Shoot()
	{
		float lookAngle = _movement.LookDir == 1 ? 0f : 180f;

		AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Gunshot_Sfx);
		BulletManager.Instance.FireAttack(
			_playerSettings.AttackSO,
			_shootPoint.position,
			rotation: 0f,
			team: BulletTeam.Player,
			speedOverride: _playerSettings.AttackSO.BaseSpeed,
			directionOverride: lookAngle
		);
		OnShoot?.Invoke();
	}
}
