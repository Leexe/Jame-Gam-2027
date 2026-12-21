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
				Player.TakeHit(d.KbDirection, d.KbStrength);
			}
		}
	}
}
