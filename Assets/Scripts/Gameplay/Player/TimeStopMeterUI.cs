using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

public class TimeStopMeterUI : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private PlayerTimeStopController _timeStopController;

	[SerializeField]
	private CanvasGroup _timeMeterCanvasGroup;

	[SerializeField]
	private Image _timeStopBar;

	[Header("Fade Settings")]
	[SerializeField]
	[Tooltip("Duration of inaction before fading out UI")]
	[Min(0f)]
	private float _hideDelay = 1f;

	[SerializeField]
	[Tooltip("How long the fade in is")]
	[Min(0f)]
	private float _fadeInDuration = 0.15f;

	[SerializeField]
	[Tooltip("How long the fade out is")]
	[Min(0f)]
	private float _fadeOutDuration = 0.4f;

	[Header("Misc Settings")]
	[SerializeField]
	private Gradient _meterGradient;

	private Tween _fadeTween;
	private float _idleTimer;
	private bool _isVisible;

	private void OnEnable()
	{
		_timeMeterCanvasGroup.alpha = 0f;
		_isVisible = false;
		_idleTimer = _hideDelay;
	}

	private void OnDisable()
	{
		_fadeTween.Stop();
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		HandleTimeStopMeter();
		HandleVisibility(deltaTime);
	}

	private void HandleTimeStopMeter()
	{
		_timeStopBar.fillAmount = _timeStopController.MeterNormalized;
		_timeStopBar.color = _meterGradient.Evaluate(_timeStopController.MeterNormalized);
	}

	private void HandleVisibility(float deltaTime)
	{
		// Fade in if the time stop is activated, or if it is recharging
		if (_timeStopController.IsActive || _timeStopController.IsRecharging)
		{
			_idleTimer = 0f;
			if (!_isVisible)
			{
				FadeTo(1f, _fadeInDuration);
			}
		}
		// Else, fade it out
		else
		{
			_idleTimer += deltaTime;
			if (_isVisible && _idleTimer >= _hideDelay)
			{
				FadeTo(0f, _fadeOutDuration);
			}
		}
	}

	private void FadeTo(float targetAlpha, float duration)
	{
		_isVisible = targetAlpha > 0f;
		_fadeTween.Stop();
		_fadeTween = Tween.Alpha(_timeMeterCanvasGroup, targetAlpha, duration);
	}
}
