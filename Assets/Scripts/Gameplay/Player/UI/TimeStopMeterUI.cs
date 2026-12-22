using FMOD.Studio;
using PrimeTween;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class TimeStopMeterUI : MonoBehaviour
{
	[Title("References")]
	[SerializeField]
	private PlayerTimeStopController _timeStopController;

	[SerializeField]
	private HealthController _healthController;

	[SerializeField]
	private CanvasGroup _timeMeterCanvasGroup;

	[SerializeField]
	private Image _timeStopBar;

	[Title("Fade Settings")]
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

	[Title("Misc Settings")]
	[SerializeField]
	private Gradient _meterGradient;

	[Title("Low Time Wobble")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _lowThreshold = 0.3f;

	[SerializeField]
	[Min(0f)]
	private float _wobbleAngle = 8f;

	[SerializeField]
	[Min(0.01f)]
	private float _wobbleDuration = 0.1f;

	[SerializeField]
	private Ease _wobbleEase = Ease.InOutSine;

	[SerializeField]
	private float _inactiveOpacity = 0.2f;

	private EventInstance _timeStopEvent;
	private Tween _fadeTween;
	private Tween _rotateTween;
	private Quaternion _defaultRotation;
	private float _idleTimer;
	private bool _isVisible;

	private void Awake()
	{
		_defaultRotation = transform.localRotation;
		_timeStopEvent = AudioManager.Instance.CreateInstance(FMODEvents.Instance.LowTime_Sfx);
	}

	private void OnEnable()
	{
		_healthController.OnDeath += FadeOut;
		_timeMeterCanvasGroup.alpha = 0f;
		_isVisible = false;
		_idleTimer = _hideDelay;
	}

	private void OnDisable()
	{
		_fadeTween.Stop();
		StopWobble();

		if (_healthController != null)
		{
			_healthController.OnDeath += FadeOut;
		}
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
		Color barColor = _meterGradient.Evaluate(_timeStopController.MeterNormalized);
		if (!_timeStopController.CanEnable)
		{
			barColor.a *= _inactiveOpacity;
		}
		_timeStopBar.color = barColor;

		if (_timeStopController.IsActive && _timeStopController.MeterNormalized <= _lowThreshold)
		{
			if (!_rotateTween.isAlive)
			{
				StartWobble();
			}
		}
		else if (_rotateTween.isAlive)
		{
			StopWobble();
		}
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

	private void FadeOut()
	{
		FadeTo(0f, _fadeOutDuration);
	}

	private void FadeTo(float targetAlpha, float duration)
	{
		_fadeTween.Stop();
		_isVisible = targetAlpha > 0f;

		if (Mathf.Approximately(targetAlpha, _timeMeterCanvasGroup.alpha))
		{
			return;
		}

		_fadeTween = Tween.Alpha(_timeMeterCanvasGroup, targetAlpha, duration);
	}

	private void StartWobble()
	{
		Quaternion rightTilt = _defaultRotation * Quaternion.Euler(0f, 0f, _wobbleAngle);
		Quaternion leftTilt = _defaultRotation * Quaternion.Euler(0f, 0f, -_wobbleAngle);
		AudioManager.Instance.PlayInstance(_timeStopEvent);

		_rotateTween.Stop();
		_rotateTween = Tween
			.LocalRotation(transform, rightTilt, _wobbleDuration * 0.5f, _wobbleEase)
			.OnComplete(
				this,
				self =>
				{
					self._rotateTween = Tween.LocalRotation(
						self.transform,
						startValue: rightTilt,
						endValue: leftTilt,
						duration: self._wobbleDuration,
						ease: self._wobbleEase,
						cycles: -1,
						cycleMode: CycleMode.Yoyo
					);
				}
			);
	}

	private void StopWobble()
	{
		_rotateTween.Stop();
		AudioManager.Instance.StopInstance(_timeStopEvent);
		transform.localRotation = _defaultRotation;
	}
}
