using PrimeTween;
using Sirenix.OdinInspector;
using UnityEngine;

// collection of public methods that can be called from animator events.
// it's a bit annoying since you can only call methods from components
// on the same gameobject as the animator component.
public class BossMoveset : MonoBehaviour
{
    public BossEnemy Boss;

    [Header("Inputs")]
    public BulletShooter SelectedShooter;

    [Header("Environment")]
    public Renderer Renderer;
    public FirePillarAttack FirePillarLeft;
    public FirePillarAttack FirePillarRight;

    //

    private Sequence _platformFadeSequence;

    public void Shoot()
    {
        SelectedShooter.StartShooting();
    }

    // attacks

    public void SummonFirePillars()
    {
        FirePillarLeft.Spawn();
        FirePillarRight.Spawn();
    }

    public void SummonFireEnemies()
    {
        
    }

    [Button]
    public void DisablePlatforms()
    {
        _platformFadeSequence = Sequence.Create()
            .Chain(Tween.Custom(1f, 0f, 1f, (v) => {
                Renderer.material.SetFloat("_Alpha", v);
            }, cycles: 3, cycleMode: CycleMode.Yoyo))
            .ChainCallback(() => {

            });
        // todo: tween opacity or something
        
    }
}
