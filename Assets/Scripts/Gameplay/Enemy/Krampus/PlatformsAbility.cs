using PrimeTween;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlatformsAbility : TimeScaleBehaviour
{
    public float DisableDuration = 10f;
    public Renderer Renderer;
    public TilemapCollider2D Collider;

    private Sequence _platformFadeSequence;
    
    private void OnDestroy()
    {
        _platformFadeSequence.Stop();
    }

    public void RestorePlatforms()
    {
        _platformFadeSequence.Stop();
        Collider.enabled = true;
        Renderer.material.SetFloat("_Alpha", 1f);
    }

    private void Update()
    {
        if (_platformFadeSequence.isAlive)
        {
            _platformFadeSequence.timeScale = CurrentTimeScale;
        }
    }

    [Button]
    // if DisableDuration is >0, platforms will automatically reappear after duration.
    public void DisablePlatforms()
    {
        _platformFadeSequence.Stop();

        _platformFadeSequence = Sequence.Create()
            .Chain(Tween.Custom(1f, 0.3f, 0.3f, (v) => {
                Renderer.material.SetFloat("_Alpha", v);
            }, cycles: 3, cycleMode: CycleMode.Yoyo))
            .ChainCallback(() => {
                Collider.enabled = false;
            })
            .Chain(Tween.Custom(1f, 0f, 0.3f, (v) => {
                Renderer.material.SetFloat("_Alpha", v);
            }));

        if (DisableDuration > 0f)
        {
            _platformFadeSequence.ChainDelay(DisableDuration)
                .ChainCallback(() => {
                    Collider.enabled = true;
                })
                .Chain(Tween.Custom(0f, 1f, 0.6f, (v) => {
                    Renderer.material.SetFloat("_Alpha", v);
                }));
        }
    }

    [Button]
    public void EnablePlatforms()
    {
        _platformFadeSequence.Stop();
        _platformFadeSequence = Sequence.Create()
            .ChainCallback(() => {
                Collider.enabled = true;
            })
            .Chain(Tween.Custom(0f, 1f, 0.6f, (v) => {
                Renderer.material.SetFloat("_Alpha", v);
            }));
    }
}
