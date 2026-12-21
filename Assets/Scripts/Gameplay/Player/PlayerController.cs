using PrimeTween;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
	[Header("References")]
	public HealthController Health;
	public MyCharacterController PlayerMovement;

	private void OnEnable()
	{
		BulletManager.Instance.OnPlayerCollision += HandleBulletHit;
		Health.OnStartIFrames += StartIFrames;
		Health.OnEndIFrames += EndIFrames;
		Health.OnDeath += HandleDeath;
		Health.OnRevive += HandleRevive;

		if (Health.IsInvincible)
		{
			StartIFrames();
		}
	}

	private void OnDisable()
	{
		if (BulletManager.Instance != null)
		{
			BulletManager.Instance.OnPlayerCollision -= HandleBulletHit;
		}

		if (Health)
		{
			Health.OnStartIFrames -= StartIFrames;
			Health.OnEndIFrames -= EndIFrames;
			Health.OnDeath -= HandleDeath;
			Health.OnRevive -= HandleRevive;
		}
	}

	private void HandleBulletHit(Bullet bullet)
	{
		TakeHit(bullet.Velocity, bullet.Knockback);
	}

	// Makes the player take damage and knocks them back 45 degrees in the direction of the attack
	public void TakeHit(Vector2 attackVelocity, float knockbackForce, bool activateIframes = true)
	{
		if (Health.TakeDamage(1f, activateIframes))
		{
			Vector2 knockback = new Vector2(1f * Mathf.Sign(attackVelocity.x), 1f).normalized * knockbackForce;
			PlayerMovement.Stun(PlayerMovement.PlayerSettings.HitStunDuration);
			PlayerMovement.TakeKnockback(knockback);
			PlayerMovement.TurnPlayer(attackVelocity.x <= 0f);
		}
	}

	private void StartIFrames()
	{
		BulletManager.Instance.DisablePlayerHitbox();
	}

	private void EndIFrames()
	{
		BulletManager.Instance.EnablePlayerHitbox();
	}

	private void HandleDeath()
	{
		PlayerMovement.Stun();
	}

	private void HandleRevive(float _, float _2)
	{
		PlayerMovement.UnStun();
	}
}
