using System;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoSingleton<GameManager>
{
	[HideInInspector]
	public UnityEvent OnPlayerDeath;

	[SerializeField]
	private MyCharacterController _player;

	public MyCharacterController Player => _player;

	public event Action OnResumeGame;
	public event Action OnPauseGame;

	private void OnEnable()
	{
		// The main menu also loads the managers, but has no player to pause.
		if (_player != null)
		{
			InputManager.Instance.OnEscapePerformed += ToggleGame;
		}
	}

	private void OnDisable()
	{
		if (InputManager.Instance != null)
		{
			InputManager.Instance.OnEscapePerformed -= ToggleGame;
		}
	}

	public void ToggleGame()
	{
		if (TimeManager.Instance.IsPaused)
		{
			Resume();
		}
		else
		{
			PauseGame();
		}
	}

	public void PauseGame()
	{
		if (TimeManager.Instance.IsPaused)
		{
			return;
		}

		TimeManager.Instance.SetPaused(true);
		InputManager.Instance.DisablePlayerInput();
		LevelManager.Instance.ShowCursor();
		OnPauseGame?.Invoke();
	}

	public void Resume()
	{
		if (!TimeManager.Instance.IsPaused)
		{
			return;
		}

		TimeManager.Instance.SetPaused(false);
		InputManager.Instance.EnablePlayerInput();
		LevelManager.Instance.HideCursor();
		OnResumeGame?.Invoke();
	}

	public void GoToMainMenu()
	{
		Resume();
		LevelManager.Instance.SwitchScenes(LevelManager.Instance.MainMenuSceneName);
	}
}
