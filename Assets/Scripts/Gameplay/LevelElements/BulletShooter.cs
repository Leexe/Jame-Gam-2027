using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class BulletShooter : TimeScaleBehaviour
{
	[SerializeField]
	private List<PatternSO> _patterns;

	[SerializeField]
	private List<Transform> _shootPoints;

	[SerializeField]
	private BulletTeam _team = BulletTeam.Enemy;

	[SerializeField]
	private bool _loop = true;

	[SerializeField]
	private PositionUpdateMode _positionUpdateMode = PositionUpdateMode.Always;

	[SerializeField]
	[Tooltip("Multiplier for the time between attacks.")]
	private float _attackDelayMultiplier = 1f;

	private int _patternIndex;
	private int _attackIndex;
	private int _shootPointIndex;
	private float _delayTimer;
	private bool _isWaitingForDelay;

	private Vector2 _patternOrigin;
	private float _patternAngle;

	[SerializeField]
	private bool _enableShooting;

	public event System.Action<AttackSO, Vector2> BulletSpawned;

	protected override void OnFixedUpdate(float fixedDt)
	{
		HandleShooting(fixedDt);
	}

	private void HandleShooting(float dt)
	{
		if (!_enableShooting || _patterns == null || _patterns.Count == 0)
		{
			return;
		}

		if (_isWaitingForDelay)
		{
			_delayTimer -= dt;
			if (_delayTimer > 0f)
			{
				return;
			}
			_isWaitingForDelay = false;
		}

		PatternSO currentPattern = _patterns[_patternIndex];
		AttackEntry entry = currentPattern.Attacks[_attackIndex];

		// Fire the attack
		if (entry.Attack)
		{
			if (_positionUpdateMode == PositionUpdateMode.Always)
			{
				UpdateFiringPosition();
			}

			BulletManager.Instance.FireAttack(
				entry.Attack,
				_patternOrigin,
				_patternAngle,
				_team,
				entry.Attack.BaseSpeed,
				onBulletSpawned: BulletSpawned
			);
			_shootPointIndex = (_shootPointIndex + 1) % _shootPoints.Count;
		}

		// Advance to the next attack
		_attackIndex++;
		if (_attackIndex >= currentPattern.Attacks.Count)
		{
			_attackIndex = 0;
			_patternIndex = (_patternIndex + 1) % _patterns.Count;

			if (!_loop && _patternIndex == 0)
			{
				StopShooting();
				return;
			}

			if (_positionUpdateMode == PositionUpdateMode.PerPattern)
			{
				UpdateFiringPosition();
			}
		}

		// Apply delay after this attack
		if (entry.DelayAfter > 0f)
		{
			_delayTimer = entry.DelayAfter * _attackDelayMultiplier;
			_isWaitingForDelay = true;
		}
	}

	private void UpdateFiringPosition()
	{
		Vector2 direction = _shootPoints[_shootPointIndex].TransformDirection(Vector3.right);
		_patternOrigin = _shootPoints[_shootPointIndex].position;
		_patternAngle = Vector2.Angle(direction, Vector2.right);
	}

	/* Public Methods */

	[Button]
	public void StartShooting()
	{
		_enableShooting = true;
		_patternIndex = 0;
		_attackIndex = 0;
		_isWaitingForDelay = false;

		UpdateFiringPosition();
	}

	[Button]
	public void StopShooting()
	{
		_enableShooting = false;
		_isWaitingForDelay = false;
		_delayTimer = 0f;
	}

	//

	private void OnDrawGizmos()
	{
		// shoot points
		if (_shootPoints != null)
		{
			Gizmos.color = Color.red;

			foreach (Transform t in _shootPoints)
			{
				Gizmos.DrawWireSphere(t.position, 0.2f);
				Gizmos.DrawRay(t.position, t.right);
			}
		}
	}

	//

	public enum PositionUpdateMode
	{
		Start,
		PerPattern,
		Always,
	}
}
