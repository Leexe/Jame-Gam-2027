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
	private float _fireRate;

	[SerializeField]
	[Tooltip("Multiplier for the time between attacks.")]
	private float _attackDelayMultiplier = 1f;

	private int _patternIndex;
	private int _attackIndex;
	private int _shootPointIndex;
	private float _delayTimer;
	private bool _isWaitingForDelay;

	[SerializeField]
	private bool _enableShooting;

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
		if (entry.Attack != null)
		{
			Vector2 origin = _shootPoints[_shootPointIndex].position;
			float rotation = _shootPoints[_shootPointIndex].rotation.eulerAngles.z;
			BulletManager.Instance.FireAttack(entry.Attack, origin, rotation);
			_shootPointIndex = (_shootPointIndex + 1) % _shootPoints.Count;
		}

		// Advance to the next attack
		_attackIndex++;
		if (_attackIndex >= currentPattern.Attacks.Count)
		{
			_attackIndex = 0;
			_patternIndex = (_patternIndex + 1) % _patterns.Count;
		}

		// Apply delay after this attack
		if (entry.DelayAfter > 0f)
		{
			_delayTimer = entry.DelayAfter * _attackDelayMultiplier;
			_isWaitingForDelay = true;
		}
	}

	/* Public Methods */

	[Button]
	public void StartShooting()
	{
		_enableShooting = true;
		_patternIndex = 0;
		_attackIndex = 0;
		_isWaitingForDelay = false;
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
        Gizmos.color = Color.red;
        foreach (Transform t in _shootPoints)
        {
            Gizmos.DrawWireSphere(t.position, 0.2f);
            Gizmos.DrawRay(t.position, t.right);
        }
    }
}
