using System.Collections.Generic;
using UnityEngine;

public class TeleportAbility : MonoBehaviour
{
    [Header("Inputs")]
    public Transform SelectedTransform;

    [Header("Environment")]
    public Transform[] TeleportPoints = new Transform[0];

    public event System.Action<Transform> Teleported;

    // teleports to SelectedTransform (which you'd set in the animation)
    public void Teleport()
    {
        TeleportTo(SelectedTransform);
    }

    // teleports to random position from TeleportPoints that isn't the current position
    public void TeleportRandom()
    {
        List<Transform> candidates = new();

        foreach (Transform t in TeleportPoints)
        {
            if (t && Vector2.Distance(transform.position, t.position) > 2f)
            {
                candidates.Add(t);
            }
        }

        if (candidates.Count > 0)
        {
            int idx = Random.Range(0, candidates.Count);
            TeleportTo(candidates[idx]);
        }
    }

    private void TeleportTo(Transform point)
    {
        if (TryGetComponent(out Rigidbody2D body))
        {
            body.position = point.position;
        }
        else
        {
            transform.position = point.position;
        }

        Teleported?.Invoke(point);
    }
}
