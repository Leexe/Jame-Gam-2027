using UnityEngine;

[SelectionBase]
public class LevelExit : TimeScaleBehaviour
{
    [SerializeField]
    private string _nextSceneName;

    //

    private void OnTriggerEnter2D(Collider2D other)
    {
        // todo
        LevelManager.Instance.SwitchScenes(_nextSceneName);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.pink;
        Gizmos.DrawWireSphere(transform.position, 1f);
    }
}
