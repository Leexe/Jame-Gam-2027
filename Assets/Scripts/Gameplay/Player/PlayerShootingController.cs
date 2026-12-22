using System;
using UnityEngine;

public class PlayerShootingController : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private MyCharacterController _movement;

	[Header("Shoot Points")]
	[SerializeField]
	private Transform _horizontalShootPoint;

	[SerializeField]
	private Transform _diagonalShootPoint;

	[SerializeField]
	private Transform _verticalShootPoint;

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
		Vector2 aim = _movement.AimDirection;
		float lookAngle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
		Transform fireAngle;

		if (aim.y <= 0f)
		{
			fireAngle = _horizontalShootPoint;
		}
		else if (Mathf.Abs(aim.x) > 0f)
		{
			fireAngle = _diagonalShootPoint;
		}
		else
		{
			fireAngle = _verticalShootPoint;
		}

		AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Gunshot_Sfx);
		BulletManager.Instance.FireAttack(
			_playerSettings.AttackSO,
			fireAngle.position,
			rotation: 0f,
			team: BulletTeam.Player,
			speedOverride: _playerSettings.AttackSO.BaseSpeed,
			directionOverride: lookAngle
		);
		OnShoot?.Invoke();
	}
}
