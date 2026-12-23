using Sirenix.OdinInspector;
using UnityEngine;

public class IcicleSpawner : TimeScaleBehaviour
{
    public Icicle IciclePrefab;

    [Header("Spawning")]
    public float SpawnDuration = 3f;
    public float SpawnRate = 20f;
    public float HorizontalExtent = 5f;

    private float _icicleAttackTimer = 0f;
    private float _icicleSpawnTimer = 0f;

    public void ClearIcicles()
    {
        _icicleAttackTimer = 0f;
        _icicleSpawnTimer = 0f;
        foreach (Icicle icicle in GetComponentsInChildren<Icicle>())
        {
            icicle.gameObject.SetActive(false);
            Destroy(icicle.gameObject);
        }
    }

    [Button]
    public void TriggerIcicles()
    {
        _icicleAttackTimer = SpawnDuration;
        _icicleSpawnTimer = 0f;
    }

	protected override void OnFixedUpdate(float fixedDt)
	{
		if (_icicleAttackTimer <= 0f)
        {
            return;
        }

        _icicleAttackTimer -= fixedDt;
        _icicleSpawnTimer -= fixedDt;

        while (_icicleSpawnTimer <= 0f)
        {
            _icicleSpawnTimer += 1f / SpawnRate;
            SpawnIcicle();
        }
	}

    //

    private void SpawnIcicle()
    {
        Vector2 pos = (Vector2)transform.position + (Random.Range(-HorizontalExtent, HorizontalExtent) * Vector2.right);
        Icicle go = Instantiate(IciclePrefab, transform);
        go.Init(pos);
    }

    private void OnDrawGizmos()
    {
        Vector3 d = Vector3.right * HorizontalExtent;
        Gizmos.color = Color.lightBlue;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        Gizmos.DrawLine(transform.position - d, transform.position + d);
    }
}
