using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoSingleton<GameManager>
{
	[Header("References")]
	[HideInInspector]
	public UnityEvent OnPlayerDeath;

	[SerializeField]
	private MyCharacterController _player;

	[Header("Settings")]
	[SerializeField]
	private List<Checkpoint> _checkPoints = new();

	private PlayerController _playerController;
	private TransitionUI _transition;
	private Checkpoint _activeCheckpoint;
	private Vector2 _levelStart;

	public MyCharacterController Player => _player;
	public Vector2 RespawnPosition => _activeCheckpoint ? _activeCheckpoint.SpawnPosition : _levelStart;

	public event Action OnResumeGame;
	public event Action OnPauseGame;
	public event Action OnLevelReset;

	private void Start()
	{
		if (_player)
		{
			_playerController = _player.GetComponent<PlayerController>();
			_transition = FindAnyObjectByType<TransitionUI>();
			_levelStart = _player.transform.position;
		}
	}

	public void ActivateCheckpoint(Checkpoint checkpoint)
	{
		if (!_playerController || !_playerController.IsAlive)
		{
			Debug.Log("No Player Detected Buh");
			return;
		}

		if (!checkpoint || checkpoint == _activeCheckpoint || !_checkPoints.Contains(checkpoint))
		{
			Debug.Log("No Checkpoint Detected");
			return;
		}

		if (_activeCheckpoint)
		{
			_activeCheckpoint.SetActiveMarker(false);
		}

		_activeCheckpoint = checkpoint;
		_activeCheckpoint.SetActiveMarker(true);
	}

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

	public void RequestRespawn()
	{
		if (_playerController.IsAlive)
		{
			return;
		}

		FadeOut(ResetLevel);
	}

	public void ExitLevel(string nextSceneName)
	{
		if (!_playerController.IsAlive)
		{
			return;
		}

		FadeOut(() => LevelManager.Instance.SwitchScenes(nextSceneName));
	}

	private void FadeOut(Action onComplete)
	{
		if (_transition && _transition.isActiveAndEnabled)
		{
			_transition.FadeOut(onComplete);
		}
		else
		{
			onComplete();
		}
	}

	public void ResetLevel()
	{
		BulletManager.Instance.ClearAllBullets();
		OnLevelReset?.Invoke();
		if (_transition && _transition.isActiveAndEnabled)
		{
			_transition.FadeIn();
		}
	}
}
