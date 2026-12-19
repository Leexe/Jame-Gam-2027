using UnityEngine;

// base class for enemies.
// we are making a LOT of assumptions about shared behavior between all enemies here.
// but its allg we can refactor later.
public class EnemyBase : TimeScaleBehaviour
{
    [Header("Params")]
    [SerializeField]
    private Rigidbody2D _rb;

    [SerializeField]
    private HealthController _health;

    [SerializeField]
    [Tooltip("Enemeis with the same group id will all become alerted when one of them is alerted")]
    private string _groupId;

    public HealthController Health => _health;

    private State _state;
    private bool _isAlerted = false;

    protected void Awake()
    {
        _state = State.Idle;
        _isAlerted = false;
    }

	protected override void OnFixedUpdate(float fixedDt)
	{
		base.OnFixedUpdate(fixedDt);
	}

    public void Alert()
    {
        if (_isAlerted)
        {
            return;
        }

        _isAlerted = true;
    }

    public enum State
    {
        Idle,
        Alerted,
        Active,
        Dead,
    }
}
