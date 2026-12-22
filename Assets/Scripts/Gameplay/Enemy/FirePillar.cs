using Animancer;
using Sirenix.OdinInspector;
using UnityEngine;

public class FirePillar : TimeScaleBehaviour
{
    public SpriteRenderer SpriteRenderer;
    public AnimancerComponent Animancer;
    public AnimationClip PillarClip;

    private bool _isActive = false;
    private float _timer;

    private float _duration;
    private AnimancerState _animancerState;

    protected override void OnFixedUpdate(float fixedDt)
    {
        if (!_isActive)
        {
            return;
        }

        if (_timer > 0f)
        {
            _timer -= fixedDt;
            return;
        }
        
        if (_animancerState == null)
        {
            SpriteRenderer.enabled = true;
            _animancerState = Animancer.Play(PillarClip);
        }

        float baseSpeed = PillarClip.length / _duration;
        _animancerState.Speed = baseSpeed * CurrentTimeScale;

        if (_animancerState.NormalizedTime >= 1f)
        {
            if (Application.isEditor)
            {
                DestroyImmediate(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }

    [Button]
    public void Trigger(float duration, float direction = 1f, float delay = 0f)
    {
        _isActive = true;
        transform.localScale = new(direction * transform.localScale.x, transform.localScale.y, transform.localScale.z);
        SpriteRenderer.enabled = false;
        
        _timer = delay;
        _duration = duration;
    }
}
