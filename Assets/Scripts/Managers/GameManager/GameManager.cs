using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoSingleton<GameManager>
{
    [HideInInspector]
    public UnityEvent OnPlayerDeath;

    [SerializeField]
    private CharacterController _player;

    public CharacterController Player => _player;

}
