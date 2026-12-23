using UnityEngine;

public class MeleeAttackData : MonoBehaviour
{
    public float KbStrength = 1f;
    public bool UsePlayerDirection = false;
    [Tooltip("Hit again when the player's invincibility ends if they are still touching this attack.")]
    public bool RepeatWhileTouching;

    public Vector2 KbDirection => transform.TransformDirection(Vector2.right);

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawRay(transform.position, KbDirection * KbStrength);
    }
}
