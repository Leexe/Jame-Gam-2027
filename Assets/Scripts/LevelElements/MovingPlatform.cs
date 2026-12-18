using UnityEngine;

// platform that moves back and forth in a straight line.
// the position is computed analytically so hopefully platforms
// don't go out of sync when you mess with time?
public class MovingPlatform : TimeScaleBehaviour
{
    [Header("Params")]
    public Rigidbody2D Rb;

    public Vector2 Direction = new(1f, 0f);
    public float Length = 5f;
    public float InitialPosition = 0f;
    public bool IsInitialForward = true;
    public float MoveSpeed = 1f;
    public float StopTime = 1f;

    private Vector3 _basePosition;
    private Vector3 _direction;

    private float _t;
    private float _moveTime;
    private float _cycleTime;

    private void Start()
    {
        _basePosition = transform.position;
        _direction = Direction.normalized;

        _moveTime = Length / MoveSpeed;
        _cycleTime = 2f * (_moveTime + StopTime);
        _t = IsInitialForward
            ? (InitialPosition / MoveSpeed)
            : (_cycleTime * 0.5f) + ((Length - InitialPosition) / MoveSpeed);
    }

	protected override void OnFixedUpdate(float fixedDt)
	{
        _t = (_t + fixedDt) % _cycleTime;
        Vector3 pos;

        if (_t < _cycleTime * 0.5f)
        {
            pos = _basePosition + (Mathf.Min(_t, _moveTime) * MoveSpeed * _direction);
        }
        else
        {
            float distance = Length - (Mathf.Min(_t - (_cycleTime * 0.5f), _moveTime) * MoveSpeed);
            pos = _basePosition + (distance * _direction);
        }
        
		Rb.MovePosition(pos);
	}

    private void OnDrawGizmos()
    {
        Vector3 root = Application.isPlaying ? _basePosition : transform.position;
        Vector3 dir = Direction.normalized;

        Vector3 p0 = root;
        Vector3 p1 = root + (dir * Length);
        Vector3 pStart = root + (dir * InitialPosition);

        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(p0, 0.5f);
        Gizmos.DrawWireSphere(p1, 0.5f);
        Gizmos.DrawLine(p0, p1);

        Gizmos.color = Color.limeGreen;
        Gizmos.DrawWireSphere(pStart, 0.3f);
    }
}
