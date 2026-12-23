using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenuUI : MonoBehaviour
{
	[Serializable]
	private sealed class VolumeSlider
	{
		public Slider Slider;
		public AudioManager.AudioBusType Bus;

		public void SetVolume(float value) => AudioManager.Instance.SetVolume(Bus, value);
	}

	[Header("References")]
	[SerializeField]
	private CanvasGroup _canvasGroup;

	[SerializeField]
	private Button _resumeButton;

	[SerializeField]
	private Button _mainMenuButton;

	[SerializeField]
	private VolumeSlider[] _volumeSliders;

	[Header("Settings")]
	[SerializeField, Min(0f)]
	private float _fadeDuration = 0.3f;

	private Tween _fadeTween;
	private GameManager _gameManager;

	private void OnEnable()
	{
		_gameManager = GameManager.Instance;
		_gameManager.OnPauseGame += OpenUI;
		_gameManager.OnResumeGame += CloseUI;
		_resumeButton.onClick.AddListener(PlayClickSound);
		_resumeButton.onClick.AddListener(_gameManager.Resume);
		_mainMenuButton.onClick.AddListener(PlayClickSound);
		_mainMenuButton.onClick.AddListener(_gameManager.GoToMainMenu);

		foreach (var control in _volumeSliders)
		{
			control.Slider.onValueChanged.AddListener(control.SetVolume);
		}

		SetVisible(TimeManager.Instance != null && TimeManager.Instance.IsPaused, immediate: true);
	}

	private void OnDisable()
	{
		_fadeTween.Stop();
		_gameManager.OnPauseGame -= OpenUI;
		_gameManager.OnResumeGame -= CloseUI;
		_resumeButton.onClick.RemoveListener(PlayClickSound);
		_resumeButton.onClick.RemoveListener(_gameManager.Resume);
		_mainMenuButton.onClick.RemoveListener(PlayClickSound);
		_mainMenuButton.onClick.RemoveListener(_gameManager.GoToMainMenu);

		foreach (var control in _volumeSliders)
		{
			control.Slider.onValueChanged.RemoveListener(control.SetVolume);
		}
	}

	private static void PlayClickSound() => AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Click_Sfx);

	private void OpenUI()
	{
		AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Pause_Sfx);
		SetVisible(true);
	}

	private void CloseUI()
	{
		SetVisible(false);
		AudioManager.Instance.SaveAudioPref();
	}

	private void SetVisible(bool visible, bool immediate = false)
	{
		if (visible)
		{
			foreach (var control in _volumeSliders)
			{
				control.Slider.SetValueWithoutNotify(AudioManager.Instance.GetVolume(control.Bus));
			}
		}

		_fadeTween.Stop();
		_canvasGroup.interactable = visible;
		_canvasGroup.blocksRaycasts = visible;
		float alpha = visible ? 1f : 0f;
		if (immediate || _fadeDuration <= 0f)
		{
			_canvasGroup.alpha = alpha;
			return;
		}

		_fadeTween = Tween.Alpha(_canvasGroup, alpha, _fadeDuration, useUnscaledTime: true);
	}
}
