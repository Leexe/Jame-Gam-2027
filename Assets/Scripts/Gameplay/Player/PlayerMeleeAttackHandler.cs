using UnityEngine;

public class PlayerMeleeAttackHandler : MonoBehaviour
{
	public PlayerController Player;
	public LayerMask MeleeLayerMask;

	private void OnTriggerEnter2D(Collider2D other)
	{
		TryTakeHit(other, isStay: false);
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (!Player.Health.IsInvincible)
		{
			TryTakeHit(other, isStay: true);
		}
	}

	private void TryTakeHit(Collider2D other, bool isStay)
	{
		if (((1 << other.gameObject.layer) & MeleeLayerMask.value) == 0)
		{
			return;
		}

		if (!other.TryGetComponent(out MeleeAttackData attack) || (isStay && !attack.RepeatWhileTouching))
		{
			return;
		}

		Vector2 knockbackDirection = attack.UsePlayerDirection
			? Vector2.right * -Mathf.Sign(Player.PlayerMovement.Rb.linearVelocityX)
			: attack.KbDirection;

		Player.TakeHit(knockbackDirection, attack.KbStrength);
	}
}
