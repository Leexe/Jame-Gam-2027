using Animancer;
using Sirenix.OdinInspector;
using UnityEngine;

public class Icicle : TimeScaleBehaviour
{
    public Rigidbody2D Rb; // kinematic
    public Collider2D Collider;
    public LayerMask GroundLayerMask;
    public AnimancerComponent Animancer;
    public AnimationClip BreakClip;

    [Header("Grow")]
    public float GrowTime = 0.7f;
    public float GrowOffset = 1f;
    [Header("Shake")]
    public float ShakeTime = 0.5f;
    public float ShakeFrequency = 6f;
    public float ShakeStrength = 0.1f;
    [Header("Fall")]
    public float FallSpeed = 2f;
    public float FallAccel = 6f;
    
    private Vector2 _startPos;
    private bool _isActive = false;
    private bool _isBreaking = false;
    private float _age = 0f;
    private float _fallPos = 0f;
    private float _fallSpeed = 0f;
    private float _floorHeight;
    private AnimancerState _animancerState;

    [Button]
    public void Init(Vector2 position)
    {
        _floorHeight = -100f;

        RaycastHit2D hit = Physics2D.Raycast(position, Vector2.down, 100f, GroundLayerMask);
        if (hit)
        {
            _floorHeight = hit.point.y;
        }

        // randomize flip
        if (Random.value < 0.5f)
        {
            transform.localScale = new(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }

        _startPos = position;
        _isActive = true;
        _isBreaking = false;
        _fallPos = _startPos.y;
        _fallSpeed = 0f;
        _age = 0f;
        Rb.position = position + (Vector2.up * GrowOffset);
    }

	protected override void OnFixedUpdate(float fixedDt)
	{
		if (!_isActive)
        {
            return;
        }

        if (_isBreaking)
        {
            if (_animancerState.NormalizedTime >= 1f)
            {
                Destroy(gameObject);
            }
        }

        _age += fixedDt;

        if (_age < GrowTime)
        {
            Vector2 targetPos = _startPos + (Vector2.up * (GrowOffset * (1f - (_age / GrowTime))));
            Rb.MovePosition(targetPos);
        }
        else if (_age < GrowTime + ShakeTime)
        {
            float shakeT = _age - GrowTime;
            float offset = ShakeStrength * Mathf.Sin(shakeT);
            Rb.MovePosition(_startPos + (Vector2.right * offset));
        }
        else
        {
            _fallSpeed = Mathf.MoveTowards(FallSpeed, _fallSpeed, fixedDt * FallAccel);
            _fallPos -= _fallSpeed * fixedDt;

            if (_fallPos <= _floorHeight)
            {
                _animancerState = Animancer.Play(BreakClip);
                _isBreaking = true;
                Collider.enabled = false;
            }

            Vector2 finalPos = new(_startPos.x, Mathf.Max(_floorHeight, _fallPos));
            Rb.MovePosition(finalPos);
        }
	}
}
