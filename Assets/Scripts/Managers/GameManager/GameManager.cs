using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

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
	private bool _hasWon;

	public MyCharacterController Player => _player;
	public bool IsPlayerActive => _playerController && _playerController.IsAlive && !_player.IsInputLocked && !_hasWon;
	public Vector2 RespawnPosition => _activeCheckpoint ? _activeCheckpoint.SpawnPosition : _levelStart;

	public event Action OnResumeGame;
	public event Action OnPauseGame;
	public event Action OnLevelReset;
	public event Action OnGameWin;

	private void Start()
	{
		if (_player)
		{
			_playerController = _player.GetComponent<PlayerController>();
			_transition = FindAnyObjectByType<TransitionUI>();
			_levelStart = _player.transform.position;
			FadeIn();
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

		PlaySongsOnLevel();
	}

	private void OnDisable()
	{
		if (InputManager.Instance != null)
		{
			InputManager.Instance.OnEscapePerformed -= ToggleGame;
		}
	}

	private void PlaySongsOnLevel()
	{
		if (SceneManager.GetActiveScene().name is "MainMenu")
		{
			AudioManager.Instance.PlayMusic(FMODEvents.Instance.MainMenu_Bgm);
		}
		else if (SceneManager.GetActiveScene().name is "Boss")
		{
			AudioManager.Instance.StopMusic();
		}
		else
		{
			AudioManager.Instance.PlayMusic(FMODEvents.Instance.Level_Bgm);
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
		if (_hasWon || TimeManager.Instance.IsPaused || (_transition && _transition.IsTransitioning))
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
		if (_hasWon || !TimeManager.Instance.IsPaused)
		{
			return;
		}

		TimeManager.Instance.SetPaused(false);
		if (!_player.IsInputLocked)
		{
			InputManager.Instance.EnablePlayerInput();
		}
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
		if (!IsPlayerActive)
		{
			return;
		}

		FadeOut(() => LevelManager.Instance.SwitchScenes(nextSceneName));
	}

	public bool TryBeginVictory()
	{
		if (!IsPlayerActive)
		{
			return false;
		}

		// Prevent further hits and encounter triggers while the player can still move.
		_hasWon = true;
		return true;
	}

	public void FinishVictory()
	{
		LockPlayer();
		TimeManager.Instance.SetPaused(true);
		OnGameWin?.Invoke();
		AudioManager.Instance.PlayOneShot(FMODEvents.Instance.EndingJingle_Sfx);
	}

	private void LockPlayer()
	{
		InputManager.Instance.DisablePlayerInput();
		_player.SetInputLocked(true);
	}

	private void UnlockPlayer()
	{
		_player.SetInputLocked(false);
		if (!TimeManager.Instance.IsPaused)
		{
			InputManager.Instance.EnablePlayerInput();
		}
	}

	private void FadeIn()
	{
		if (_transition && _transition.isActiveAndEnabled)
		{
			LockPlayer();
			_transition.FadeIn(onComplete: UnlockPlayer);
		}
		else
		{
			UnlockPlayer();
		}
	}

	private void FadeOut(Action onComplete)
	{
		LockPlayer();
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
		if (_hasWon)
		{
			_hasWon = false;
			TimeManager.Instance.SetPaused(false);
		}

		BulletManager.Instance.ClearAllBullets();
		OnLevelReset?.Invoke();
		FadeIn();
	}
}
