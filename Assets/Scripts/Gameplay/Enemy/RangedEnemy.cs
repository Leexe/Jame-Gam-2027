using System.Collections.Generic;
using Animancer;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public partial class RangedEnemy : TimeScaleBehaviour
{
	// man
	[AutoStaticsCleanup]
	private static List<RangedEnemy> _allEnemies = new();

	[Header("References")]
	public Rigidbody2D Rb;
	public Transform Root;
	public AnimancerComponent Animancer;
	public HealthController Health;
	public BulletShooter BulletShooter;

	[Header("Params")]
	[Tooltip("Enemies with the same group id will all become alerted when one of them is alerted")]
	public string GroupId;
	public float DetectionRadius = 10f;
    public Vector2 InitialAttackWaitTime = new(1f, 3f);
    public Vector2 AttackWaitTime = new(3f, 5f);
	[Tooltip("Minimum time before this enemy can attack, after being hit by the player")]
    public float DamageRecoveryTime = 1f;

	[Header("Animations")]
	public AnimationClip IdleAnim;
	public AnimationClip WalkingAnim;
	public AnimationClip AttackAnim;
	public AnimationClip DamageAnim;
    public AnimationClip DeathAnim;

    //

	private State _currentState;
	private bool _isAlerted = false;
	private float _attackTimer;

    private AnimancerState _currentAnimationState;

	private void Awake()
	{
        _currentAnimationState = Animancer.Play(IdleAnim);
		_currentState = State.Idle;
		_isAlerted = false;
	}

	private void OnEnable()
	{
		_allEnemies.Add(this);
	}

	private void OnDisable()
	{
		_allEnemies.Remove(this);
	}

	protected override void OnFixedUpdate(float fixedDt)
	{
        if (_currentAnimationState != null)
        {
            _currentAnimationState.Speed = CurrentTimeScale;
        }

        // state machine...
        if (_currentState == State.Idle)
        {
            // check if player in range.
            Vector2 playerPos = GameManager.Instance.Player.Rb.position;
            if (Vector2.Distance(playerPos, Rb.position) < DetectionRadius)
            {
                _attackTimer = Random.Range(AttackWaitTime[0], AttackWaitTime[1]);
                Alert(); // changes state to State.Active
            }
        }
        else if (_currentState == State.Active)
        {
            FacePlayer();
            _attackTimer -= fixedDt;

            if (_attackTimer <= 0f)
            {
                _currentAnimationState = Animancer.Play(AttackAnim);
                ChangeState(State.Attacking);
            }
        }
        else if (_currentState == State.Attacking)
        {
            if (_currentAnimationState.NormalizedTime >= 1f)
            {
                _attackTimer = Random.Range(AttackWaitTime[0], AttackWaitTime[1]);
                _currentAnimationState = Animancer.Play(IdleAnim);
                ChangeState(State.Active);
            }
        }
        else if (_currentState == State.Damaged)
        {
            if (_currentAnimationState.NormalizedTime >= 1f) {
                _attackTimer = Mathf.Max(DamageRecoveryTime, _attackTimer);
                _currentAnimationState = Animancer.Play(IdleAnim);
                ChangeState(State.Active);
            }
        }
        else if (_currentState == State.Dead)
        {
            // do nothing...
        }
	}


	public void TakeDamage()
	{
        if (_currentState is State.Damaged or State.Dead)
        {
            return;
        }
        
		Alert();

        _currentAnimationState = Animancer.Play(DamageAnim);
		ChangeState(State.Damaged);
	}

    private void ChangeState(State to)
	{
		_currentState = to;
	}

	// alerting

	public void Alert(bool alertOthers = true)
	{
		if (!_isAlerted)
		{
			_isAlerted = true;
			Debug.Log("YOOOOOOOO!");

			// alert enemies in same group
			if (alertOthers && !string.IsNullOrWhiteSpace(GroupId))
			{
				foreach (RangedEnemy enemy in _allEnemies)
				{
					if (enemy.GroupId == GroupId)
					{
						enemy.Alert(false);
					}
				}
			}

            ChangeState(State.Active);
		}
	}


    public void FacePlayer()
    {
        Vector2 playerPos = GameManager.Instance.Player.Rb.position;
        float dir = playerPos.x > Rb.position.x ? 1f : -1f;
        Root.localScale = new(dir, Root.localScale.y, Root.localScale.z);
    }

	//

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(Rb.position, DetectionRadius);
	}

	//

	public enum State
	{
		Idle,
		Damaged,
		Active,
		Attacking,
		Dead,
	}
}
