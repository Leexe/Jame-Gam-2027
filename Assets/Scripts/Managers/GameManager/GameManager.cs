using UnityEngine;
using UnityEngine.Events;

public class GameManager : PersistentMonoSingleton<GameManager>
{
    [HideInInspector]
    public UnityEvent OnPlayerDeath;
}
