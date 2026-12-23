using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// shared enemy base class. mainly contains:
// - shared State facilities (very minimal; mostly for shared debug stuff)
// - shared Alert system (enemies can alert other enemies in the same group)
// - interface for taking damage
// - shared helper functions (ex. face player)
public abstract partial class EnemyBase : TimeScaleBehaviour
{
	// man
	[AutoStaticsCleanup]
	private static readonly List<EnemyBase> AllEnemies = new();

	[Header("EnemyBase Refs")]
	public Rigidbody2D Rb;
	public Transform Root;
	public HealthController Health;
	public Collider2D EntityCollider;

	[Header("EnemyBase Params")]
	[Tooltip("Enemies with the same group id will all become alerted when one of them is alerted")]
	public string GroupId;
	public float DetectionRadius = 10f;

    //

	protected State CurrentState = State.Idle;
	protected bool IsAlerted = false;
	protected bool AcceptsHits = true; // to be set by inheriting script

	public bool CanBeHit => AcceptsHits;

    // lifecycle

	private void Awake()
	{
		IsAlerted = false;
        OnInit();
	}

	private void OnEnable()
	{
		AllEnemies.Add(this);
	}

	private void OnDisable()
	{
		AllEnemies.Remove(this);
	}

    // main virtual funcs

    protected virtual void OnInit()
    {

    }

	protected override void OnFixedUpdate(float fixedDt)
	{

	}

    protected virtual void OnTakeDamage(Bullet b)
    {
		
    }

    protected virtual void OnAlert()
    {

    }

    // private methods

    protected void ChangeState(State to)
	{
		CurrentState = to;
	}

    protected bool PlayerInDetectionRange()
    {
        Vector2 playerPos = GameManager.Instance.Player.Rb.position;
        return Vector2.Distance(playerPos, Rb.position) < DetectionRadius;
    }

    protected float HorzDistFromPlayer()
    {
        Vector2 playerPos = GameManager.Instance.Player.Rb.position;
        return Mathf.Abs(playerPos.x - Rb.position.x);
    }

    protected float TowardPlayer()
    {
        Vector2 playerPos = GameManager.Instance.Player.Rb.position;
        return playerPos.x > Rb.position.x ? 1f : -1f;
    }

    protected bool WithinHorzRange(Vector2 range, float buffer = 0f)
    {
        float offset = HorzDistFromPlayer();
        return offset >= range[0] - buffer && offset <= range[1] + buffer;
    }

	protected void Face(float dir)
	{
        Root.localScale = new(Mathf.Sign(dir), Root.localScale.y, Root.localScale.z);
	}

    // public methods

	public void TakeDamage(Bullet b)
	{
        OnTakeDamage(b);
	}

	public void Alert(bool alertOthers = true)
	{
		if (!IsAlerted)
		{
			IsAlerted = true;
            OnAlert();

			if (alertOthers && !string.IsNullOrWhiteSpace(GroupId))
			{
				foreach (EnemyBase enemy in AllEnemies)
				{
					if (enemy.GroupId == GroupId)
					{
						enemy.Alert(false);
					}
				}
			}
		}
	}

    // public so anims can trigger this as well.
    public void FacePlayer()
    {
		Face(TowardPlayer());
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
