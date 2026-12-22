using System.Collections.Generic;
using UnityEngine;

public class TeleportAbility : MonoBehaviour
{
    [Header("Inputs")]
    public Transform SelectedTransform;

    [Header("Environment")]
    public Transform[] TeleportPoints = new Transform[0];

    // teleports to SelectedTransform (which you'd set in the animation)
    public void Teleport()
    {
        transform.position = SelectedTransform.position;
    }

    // teleports to random position from TeleportPoints that isn't the current position
    public void TeleportRandom()
    {
        List<Vector2> candidates = new();

        foreach (Transform t in TeleportPoints)
        {
            if (Vector2.Distance(transform.position, t.position) > 2f)
            {
                candidates.Add(t.position);
            }
        }

        if (candidates.Count > 0)
        {
            int idx = Random.Range(0, candidates.Count);
            transform.position = candidates[idx];
        }
    }
}
