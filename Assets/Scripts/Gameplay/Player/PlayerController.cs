using Unity.Cinemachine;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
	[Header("References")]
	public HealthController Health;
	public MyCharacterController PlayerMovement;

	private bool _isHitInvincible;
	private bool _isDashInvincible;
	public bool IsAlive => Health.IsAlive;

	private void OnEnable()
	{
		BulletManager.Instance.OnPlayerCollision += HandleBulletHit;
		Health.OnStartIFrames += StartIFrames;
		Health.OnEndIFrames += EndIFrames;
		Health.OnDeath += HandleDeath;
		Health.OnRevive += HandleRevive;
		PlayerMovement.OnDashStart += StartDashIFrames;
		PlayerMovement.OnDashEnd += EndDashIFrames;
		GameManager.Instance.OnLevelReset += Respawn;

		_isHitInvincible = Health.IsInvincible;
		_isDashInvincible = false;
		UpdatePlayerHitbox();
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

		if (PlayerMovement)
		{
			PlayerMovement.OnDashStart -= StartDashIFrames;
			PlayerMovement.OnDashEnd -= EndDashIFrames;
		}

		if (GameManager.Instance)
		{
			GameManager.Instance.OnLevelReset -= Respawn;
		}

		_isDashInvincible = false;
	}

	private void HandleBulletHit(Bullet bullet)
	{
		TakeHit(bullet.Velocity, bullet.Knockback);
	}

	// Makes the player take damage and knocks them back 45 degrees in the direction of the attack
	public void TakeHit(Vector2 attackVelocity, float knockbackForce, bool activateIframes = true)
	{
		if (_isDashInvincible || !GameManager.Instance.IsPlayerActive)
		{
			return;
		}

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
		_isHitInvincible = true;
		UpdatePlayerHitbox();
	}

	private void EndIFrames()
	{
		_isHitInvincible = false;
		UpdatePlayerHitbox();
	}

	private void StartDashIFrames()
	{
		_isDashInvincible = true;
		UpdatePlayerHitbox();
	}

	private void EndDashIFrames()
	{
		_isDashInvincible = false;
		UpdatePlayerHitbox();
	}

	private void UpdatePlayerHitbox()
	{
		if (_isHitInvincible || _isDashInvincible)
		{
			BulletManager.Instance.DisablePlayerHitbox();
		}
		else
		{
			BulletManager.Instance.EnablePlayerHitbox();
		}
	}

	private void HandleDeath()
	{
		PlayerMovement.Stun();
		GameManager.Instance.OnPlayerDeath?.Invoke();
	}

	public void PlayExplosionSound()
	{
		AudioManager.Instance.PlayOneShot(FMODEvents.Instance.PlayerDeath_Sfx);
	}

	// Animation event on the final frame of UpperPlayerDeath.
	public void OnDeathAnimationEnd()
	{
		GameManager.Instance.RequestRespawn();
	}

	private void Respawn()
	{
		if (IsAlive)
		{
			return;
		}

		Vector2 position = GameManager.Instance.RespawnPosition;
		Vector2 delta = position - PlayerMovement.Rb.position;
		PlayerMovement.RespawnAt(position);
		CinemachineCore.OnTargetObjectWarped(transform, delta);
		Health.Revive();
	}

	private void HandleRevive(float _, float _2)
	{
		PlayerMovement.UnStun();
		UpdatePlayerHitbox();
	}
}
