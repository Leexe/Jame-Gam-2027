using PrimeTween;
using UnityEngine;

public class TimeVfxUI : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private PlayerTimeStopController _timeStopController;

	[SerializeField]
	private CanvasGroup _canvasGroup;

	[Header("Settings")]
	[SerializeField]
	private float _fadeInDuration = 0.25f;

	[SerializeField]
	private float _fadeOutDuration = 0.5f;

	private Tween _fadeTween;

	private void OnEnable()
	{
		_timeStopController.OnTimeStopStart += EnableEffect;
		_timeStopController.OnTimeStopEnd += DisableEffect;
	}

	private void OnDisable()
	{
		_fadeTween.Stop();

		if (_timeStopController)
		{
			_timeStopController.OnTimeStopStart -= EnableEffect;
			_timeStopController.OnTimeStopEnd -= DisableEffect;
		}
	}

	private void EnableEffect()
	{
		_fadeTween.Stop();
		FadeTo(1f, _fadeInDuration);
	}

	private void DisableEffect()
	{
		_fadeTween.Stop();
		FadeTo(0f, _fadeOutDuration);
	}

	private void FadeTo(float targetAlpha, float duration)
	{
		_fadeTween.Stop();
		_fadeTween = Tween.Alpha(_canvasGroup, targetAlpha, duration);
	}
}
