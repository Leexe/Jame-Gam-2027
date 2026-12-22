using UnityEngine;

// allows the player to be hit by melee attacks
public class PlayerMeleeAttackHandler : MonoBehaviour
{
	public PlayerController Player;
	public LayerMask MeleeLayerMask;

	private void OnTriggerEnter2D(Collider2D c)
	{
		if (((1 << c.gameObject.layer) & MeleeLayerMask.value) != 0)
		{
			if (c.TryGetComponent(out MeleeAttackData d))
			{
				Vector2 kbDirection = d.UsePlayerDirection
					? Vector2.right * -Mathf.Sign(Player.PlayerMovement.Rb.linearVelocityX)
					: d.KbDirection;

				Player.TakeHit(kbDirection, d.KbStrength);
			}
		}
	}
}
