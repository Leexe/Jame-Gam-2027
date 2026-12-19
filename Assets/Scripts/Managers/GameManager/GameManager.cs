using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoSingleton<GameManager>
{
	[HideInInspector]
	public UnityEvent OnPlayerDeath;

	[SerializeField]
	private MyCharacterController _player;

	public MyCharacterController Player => _player;
}
