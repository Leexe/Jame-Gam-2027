using System.Collections.Generic;
using Animancer;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// base class for enemies.
// we are making a LOT of assumptions about shared behavior between all enemies here.
// but its allg we can refactor later.

// notes:
// - animation + bullet pattern + audio?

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


	protected State CurrentState;
	protected bool IsAlerted = false;
	protected float AttackTimer;

    private AnimancerState _currentAnimationState;

	private void Awake()
	{
		CurrentState = State.Idle;
		IsAlerted = false;
	}

	private void OnEnable()
	{
		_allEnemies.Add(this);
	}

	private void OnDisable()
	{
		_allEnemies.Remove(this);
	}

    // state machine...
	protected override void OnFixedUpdate(float fixedDt)
	{
        if (CurrentState == State.Idle)
        {
            // check if player in range.
            Vector2 playerPos = GameManager.Instance.Player.Rb.position;
            if (Vector2.Distance(playerPos, Rb.position) < DetectionRadius)
            {
                AttackTimer = Random.Range(AttackWaitTime[0], AttackWaitTime[1]);
                Alert(); // changes state to State.Active
            }
        }
        else if (CurrentState == State.Active)
        {
            FacePlayer();
            AttackTimer -= fixedDt;

            if (AttackTimer <= 0f)
            {
                _currentAnimationState = Animancer.Play(AttackAnim);
                ChangeState(State.Attacking);
            }
        }
        else if (CurrentState == State.Attacking)
        {
            if (_currentAnimationState.NormalizedTime >= 1f)
            {
                AttackTimer = Random.Range(AttackWaitTime[0], AttackWaitTime[1]);
                _currentAnimationState = Animancer.Play(IdleAnim);
                ChangeState(State.Active);
            }
        }
        else if (CurrentState == State.Damaged)
        {
            if (_currentAnimationState.NormalizedTime >= 1f) {
                AttackTimer = Mathf.Max(DamageRecoveryTime, AttackTimer);
                ChangeState(State.Active);
            }
        }
        else if (CurrentState == State.Dead)
        {
            // do nothing...
        }
	}


	public void TakeDamage()
	{
		Alert();

		ChangeState(State.Damaged);
	}

    protected void ChangeState(State to)
	{
		CurrentState = to;
	}

	// alerting

	public void Alert(bool alertOthers = true)
	{
		if (!IsAlerted)
		{
			IsAlerted = true;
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
