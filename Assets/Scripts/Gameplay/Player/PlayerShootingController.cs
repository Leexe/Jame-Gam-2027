using System;
using Player;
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

	private float _fireCooldown;

	// Events
	public Action OnShoot;

	private void OnEnable()
	{
		InputManager.Instance.OnShootingPerformed += Shoot;
	}

	private void OnDisable()
	{
		if (InputManager.Instance)
		{
			InputManager.Instance.OnShootingPerformed -= Shoot;
		}
	}

	private void Update()
	{
		_fireCooldown -= Time.deltaTime;
	}

	private void Shoot()
	{
		if (
			_fireCooldown >= 0
			&& (
				_movement.MovementState != MovementStates.Stunned
				|| _movement.MovementState != MovementStates.AirDash
				|| _movement.MovementState != MovementStates.GroundDash
			)
		)
		{
			return;
		}

		float lookAngle = _movement.LookDir == 1 ? 0f : 180f;

		BulletManager.Instance.FireAttack(
			_playerSettings.AttackSO,
			_shootPoint.position,
			rotation: 0f,
			team: BulletTeam.Player,
			speedOverride: _playerSettings.AttackSO.BaseSpeed,
			directionOverride: lookAngle
		);
		OnShoot?.Invoke();

		_fireCooldown = _playerSettings.FireRate;
	}
}
