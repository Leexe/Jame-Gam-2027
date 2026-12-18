using UnityEngine;

[SelectionBase]
public class LevelEntrance : MonoBehaviour
{
    [SerializeField]
    private CharacterController _player;

    private void Start()
    {
        DoEnterAnim();
    }

    private void DoEnterAnim()
    {
        // for now, just teleport the player here...
        _player.transform.position = transform.position;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.orange;
        Gizmos.DrawWireSphere(transform.position, 1f);
    }
}
