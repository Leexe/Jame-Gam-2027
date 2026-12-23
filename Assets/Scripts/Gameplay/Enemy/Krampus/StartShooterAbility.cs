using UnityEngine;

// to keep things organized, boss will have a child gameobject for each
// bullet pattern that it does.
// since animations can only call functions on the same gameobject as the
// animator, we use this script to trigger the correct shooting script.

// YOU CAN'T ANIMATE COMPONENT REFERENCES, SO YOU JUST HAVE TO HARDCODE
// EVERY BULLETSHOOTER THAT YOU USE HERE.
public class StartShooterAbility : MonoBehaviour
{
    public BulletShooter HomingBulletShooter;
    public BulletShooter HomingBulletShooterPhase2;
    public BulletShooter OtherShooter;

    public void ActivateHomingShooter()
    {
        HomingBulletShooter.StartShooting();
    }
    public void ActivateHomingShooterPhase2()
    {
        HomingBulletShooterPhase2.StartShooting();
    }

    public void ActivateOtherShooter()
    {
        OtherShooter.StartShooting();
    }
}
