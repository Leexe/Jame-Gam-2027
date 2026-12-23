using Sirenix.OdinInspector;
using UnityEngine;

public class FirePillarAttack : MonoBehaviour
{
    public FirePillar FirePillarPrefab;
    public LayerMask TerrainLayerMask;
    
    public int PillarCount = 3;
    public float StartDistance = 1f;
    public float PillarDuration = 1f;
    public float PillarTimeSpacing = 0.6f;
    public float PillarSpacing = 1f;
    public Vector2 PillarScale = new(1f, 1f);

    [Header("Ground Check")]
    public float GroundCastOffset = 0.1f;
    public float GroundCastDistance = 0.2f;

    [Button]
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

        for (int i = 0; i < actualPillarCount; i++)
        {
            float dist = StartDistance + (i * PillarSpacing);
            Vector2 groundCheckPos = (Vector2)transform.position + (dist * dir) + (Vector2.up * GroundCastOffset);
            RaycastHit2D groundHit = Physics2D.Raycast(groundCheckPos, Vector2.down, GroundCastDistance, TerrainLayerMask);

            if (groundHit)
            {
                FirePillar go = Instantiate(FirePillarPrefab, null);
                // set afterwards so attack gameobject's transform doesn't apply
                go.transform.SetParent(transform);
                
                // fancy editor shenanigans
                go.hideFlags = Application.isEditor ? HideFlags.DontSaveInEditor | HideFlags.NotEditable : HideFlags.None;

                go.transform.position = groundHit.point;
                go.transform.localScale = new(PillarScale.x, PillarScale.y, 1f);
                go.Trigger(PillarDuration, isRight ? 1f : -1f, PillarTimeSpacing * i);
            }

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
            Vector2 pos = (Vector2)transform.position + (((i * PillarSpacing) + StartDistance)* dir);
            Gizmos.DrawWireSphere(pos, 0.3f);
        }
    }
}
