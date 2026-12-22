using Animancer;
using PrimeTween;
using Sirenix.OdinInspector;
using UnityEngine;

public class FirePillar : MonoBehaviour
{
    public SpriteRenderer SpriteRenderer;
    public AnimancerComponent Animancer;
    public AnimationClip PillarClip;

    private Sequence _pillarSequence;

    private void OnDestroy()
    {
        _pillarSequence.Stop();
    }

    [Button]
    public void Trigger(float duration, float direction = 1f, float delay = 0f)
    {
        transform.localScale = new(direction * transform.localScale.x, transform.localScale.y, transform.localScale.z);
        SpriteRenderer.enabled = false;

        _pillarSequence = Sequence.Create()
            .ChainDelay(delay)
            .ChainCallback(() => {
                SpriteRenderer.enabled = true;
				AnimancerState state = Animancer.Play(PillarClip);
                state.Duration = duration;
            })
            .ChainDelay(duration)
            .ChainCallback(() => {
                // totally unnecessary but i accidentally clicked the button in edit mode and it did weird stuff
                if (Application.isEditor)
                {
                    DestroyImmediate(gameObject);
                }
                else
                {
                    Destroy(gameObject);
                }
            });
    }
}
