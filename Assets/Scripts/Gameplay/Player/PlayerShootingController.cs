using System;
using Player;
using UnityEngine;

public class PlayerShootingController : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private MyCharacterController _movement;

	[SerializeField]
	private PlayerSettingsSO _playerSettings;

	[Header("Shoot Points")]
	[SerializeField]
	private Transform _horizontalShootPoint;

	[SerializeField]
	private Transform _diagonalShootPoint;

	[SerializeField]
	private Transform _verticalShootPoint;

	public event Action<Vector3, float> OnShoot; // Origin, Look Angle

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
		Transform shootPoint = _movement.CurrentAim switch
		{
			AimPose.Vertical => _verticalShootPoint,
			AimPose.Diagonal => _diagonalShootPoint,
			_ => _horizontalShootPoint,
		};
		Vector3 origin = shootPoint.position;
		Vector2 aim = _movement.AimDirection;
		float lookAngle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;

		AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Gunshot_Sfx);
		BulletManager.Instance.FireAttack(
			_playerSettings.AttackSO,
			origin,
			rotation: 0f,
			team: BulletTeam.Player,
			speedOverride: _playerSettings.AttackSO.BaseSpeed,
			directionOverride: lookAngle
		);
		OnShoot?.Invoke(origin, lookAngle);
	}
}
