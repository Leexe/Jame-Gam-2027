using UnityEngine;

// collection of public methods that can be called from animator events.
// it's a bit annoying since you can only call methods from components
// on the same gameobject as the animator component.
public class BossMoveset : MonoBehaviour
{
    public BossEnemy Boss;

    [Header("Inputs")]
    public Transform TeleportTarget;
    public BulletShooter Shooter;

    // movement

    public void Teleport()
    {
        transform.position = TeleportTarget.position;
    }

    public void Shoot()
    {
        Shooter.StartShooting();
    }

    // attacks

    public void SummonFirePillars()
    {
        
    }

    public void SummonFireEnemies()
    {
        
    }
}
