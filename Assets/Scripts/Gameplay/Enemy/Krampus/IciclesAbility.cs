using UnityEngine;

public class IciclesAbility : MonoBehaviour
{
    public IcicleSpawner Spawner;
    public IcicleSpawner Phase2Spawner; // chopped

    public void ActivateIcicles()
    {
        Spawner.TriggerIcicles();
    }

    public void ActivatePhase2Icicles()
    {
        Phase2Spawner.TriggerIcicles();
    }
}
