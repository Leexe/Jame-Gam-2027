using UnityEngine;

public class IciclesAbility : MonoBehaviour
{
    public IcicleSpawner Spawner;
    public IcicleSpawner Phase2Spawner; // chopped

    public void ClearIcicles()
    {
        if (Spawner)
        {
            Spawner.ClearIcicles();
        }
        if (Phase2Spawner)
        {
            Phase2Spawner.ClearIcicles();
        }
    }

    public void ActivateIcicles()
    {
        Spawner.TriggerIcicles();
    }

    public void ActivatePhase2Icicles()
    {
        Phase2Spawner.TriggerIcicles();
    }
}
