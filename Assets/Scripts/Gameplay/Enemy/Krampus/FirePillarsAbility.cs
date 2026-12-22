using UnityEngine;

public class FirePillarsAbility : MonoBehaviour
{
    public FirePillarAttack FirePillar1;
    public FirePillarAttack FirePillar2;

    public void ActivateFirePillars()
    {
        if (FirePillar1 != null)
        {
            FirePillar1.Spawn();
        }
        if (FirePillar2 != null)
        {
            FirePillar2.Spawn();
        }
    }
}
