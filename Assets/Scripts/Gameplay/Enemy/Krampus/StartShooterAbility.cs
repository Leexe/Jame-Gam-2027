using UnityEngine;

// to keep things organized, boss will have a child gameobject for each
// bullet pattern that it does.
// since animations can only call functions on the same gameobject as the
// animator, we use this script to trigger the correct shooting script.
public class StartShooterAbility : MonoBehaviour
{
    // should be set by animation prior to activation
    public BulletShooter BulletShooter;

    public void ActivateShooter()
    {
        BulletShooter.StartShooting();
    }
}
