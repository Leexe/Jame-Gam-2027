using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class FirePillarAttack : MonoBehaviour
{
	public FirePillar FirePillarPrefab;
	public LayerMask TerrainLayerMask;

	[Min(0)]
	public int PillarCount = 3;
	public float StartDistance = 1f;
	public float PillarDuration = 1f;
	public float PillarTimeSpacing = 0.6f;
	public float PillarSpacing = 1f;
	public Vector2 PillarScale = new(1f, 1f);

	[Header("Ground Check")]
	public float GroundCastOffset = 0.1f;
	public float GroundCastDistance = 0.2f;

	private Stack<FirePillar> _firePillars;
	private FirePillar[] _allPillars;

	public bool HasActivePillars => _firePillars != null && _firePillars.Count < _allPillars.Length;

	private void Awake()
	{
		_allPillars = new FirePillar[Mathf.Max(0, PillarCount)];
		_firePillars = new Stack<FirePillar>(_allPillars.Length);
		for (int i = 0; i < _allPillars.Length; i++)
		{
			FirePillar pillar = Instantiate(FirePillarPrefab, transform);
			pillar.gameObject.SetActive(false);
			pillar.Finished += _firePillars.Push;
			_allPillars[i] = pillar;
			_firePillars.Push(pillar);
		}

		if (GameManager.Instance)
		{
			GameManager.Instance.OnLevelReset += ClearPillars;
		}
	}

	private void OnDestroy()
	{
		if (GameManager.Instance)
		{
			GameManager.Instance.OnLevelReset -= ClearPillars;
		}
	}

	public void ClearPillars()
	{
		if (!HasActivePillars)
		{
			return;
		}

		foreach (FirePillar pillar in _allPillars)
		{
			pillar.Finish();
		}
	}

	[Button, DisableInEditorMode]
	public void Spawn() => SpawnInDirection(transform.right.x);

	public void SpawnInDirection(float facing)
	{
		bool isRight = facing > 0f;
		Vector2 dir = isRight ? Vector3.right : Vector3.left;

		int actualPillarCount = PillarCount;

		// forward raycast
		Vector2 castStart = (Vector2)transform.position + (Vector2.up * GroundCastOffset);
		float castDist = (PillarSpacing * (PillarCount - 1)) + StartDistance;
		RaycastHit2D hit = Physics2D.Raycast(castStart, dir, castDist, TerrainLayerMask);
		if (hit)
		{
			actualPillarCount = Mathf.Max(0, 1 + Mathf.FloorToInt((hit.distance - StartDistance) / PillarSpacing));
		}

		for (int i = 0; i < actualPillarCount && _firePillars.Count > 0; i++)
		{
			float dist = StartDistance + (i * PillarSpacing);
			Vector2 groundCheckPos = (Vector2)transform.position + (dist * dir) + (Vector2.up * GroundCastOffset);
			RaycastHit2D groundHit = Physics2D.Raycast(
				groundCheckPos,
				Vector2.down,
				GroundCastDistance,
				TerrainLayerMask
			);

			if (!groundHit)
			{
				continue;
			}

			FirePillar pillar = _firePillars.Pop();
			pillar.transform.SetPositionAndRotation(groundHit.point, Quaternion.identity);
			pillar.transform.localScale = new(PillarScale.x, PillarScale.y, 1f);
			pillar.Trigger(PillarDuration, dir.x, PillarTimeSpacing * i);
		}
	}

	private void OnDrawGizmos()
	{
		Vector2 rightVec = transform.TransformDirection(Vector3.right);
		bool isRight = rightVec.x > 0f;
		Vector2 dir = isRight ? Vector2.right : Vector2.left;

		Gizmos.color = Color.white;
		Gizmos.DrawRay(transform.position, rightVec);

		Gizmos.color = Color.red;
		for (int i = 0; i < PillarCount; i++)
		{
			Vector2 pos = (Vector2)transform.position + (((i * PillarSpacing) + StartDistance) * dir);
			Gizmos.DrawWireSphere(pos, 0.3f);
		}
	}
}
