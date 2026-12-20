using UnityEngine;

// platform that moves back and forth in a straight line.
// the position is computed analytically so hopefully platforms
// don't go out of sync when you mess with time?
public class MovingObject : TimeScaleBehaviour
{
	[Header("Params")]
	public Rigidbody2D Rb;

	[SerializeField]
	private Vector2 _direction = new(1f, 0f);

	[SerializeField]
	private float _length = 5f;

	[SerializeField]
	private float _initialPosition = 0f;

	[SerializeField]
	private bool _isInitialForward = true;

	[SerializeField]
	private float _moveSpeed = 1f;

	[SerializeField]
	private float _stopTime = 1f;

	public Vector2 Velocity { get; private set; }
	private Vector2 _prevPosition;
	private Vector3 _basePosition;
	private Vector3 _normalizedDirection;

	private float _t;
	private float _moveTime;
	private float _cycleTime;

	private void Start()
	{
		_basePosition = transform.position;
		_prevPosition = transform.position;
		_normalizedDirection = _direction.normalized;

		_moveTime = _length / _moveSpeed;
		_cycleTime = 2f * (_moveTime + _stopTime);
		_t = _isInitialForward
			? (_initialPosition / _moveSpeed)
			: (_cycleTime * 0.5f) + ((_length - _initialPosition) / _moveSpeed);
	}

	protected override void OnFixedUpdate(float fixedDt)
	{
		_t = (_t + fixedDt) % _cycleTime;
		Vector3 pos;

		if (_t < _cycleTime * 0.5f)
		{
			pos = _basePosition + (Mathf.Min(_t, _moveTime) * _moveSpeed * _normalizedDirection);
		}
		else
		{
			float distance = _length - (Mathf.Min(_t - (_cycleTime * 0.5f), _moveTime) * _moveSpeed);
			pos = _basePosition + (distance * _normalizedDirection);
		}

		Velocity = CalculateVelocity(Time.fixedDeltaTime, pos);
		Rb.MovePosition(pos);
	}

	private Vector2 CalculateVelocity(float deltaTime, Vector2 position)
	{
		Vector2 vel = deltaTime > 0f ? (position - _prevPosition) / deltaTime : Vector2.zero;
		_prevPosition = position;
		return vel;
	}

	private void OnDrawGizmos()
	{
		Vector3 root = Application.isPlaying ? _basePosition : transform.position;
		Vector3 dir = _direction.normalized;

		Vector3 p0 = root;
		Vector3 p1 = root + (dir * _length);
		Vector3 pStart = root + (dir * _initialPosition);

		Gizmos.color = Color.white;
		Gizmos.DrawWireSphere(p0, 0.5f);
		Gizmos.DrawWireSphere(p1, 0.5f);
		Gizmos.DrawLine(p0, p1);

		Gizmos.color = Color.limeGreen;
		Gizmos.DrawWireSphere(pStart, 0.3f);
	}
}
