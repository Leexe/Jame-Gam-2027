using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private HealthController _healthController;

	[SerializeField]
	private CanvasGroup _barCanvasGroup;

	[SerializeField]
	private Image _bar;

	[SerializeField]
	private Image _delayBar;

	[Header("Bar Settings")]
	[SerializeField]
	[Tooltip("Delay before fading in health bar")]
	[Min(0f)]
	private float _fadeDelayDuration = 1f;

	[SerializeField]
	[Tooltip("How long the bar fades in or out")]
	[Min(0f)]
	private float _fadeDuration = 0.8f;

	[SerializeField]
	[Tooltip("Duration for the main health bar to reach the new health value")]
	[Min(0f)]
	private float _barDuration = 0.08f;

	[SerializeField]
	private Ease _barEase = Ease.OutCubic;

	[Header("Delayed Bar Settings")]
	[SerializeField]
	[Tooltip("Seconds to hold the delayed bar before draining after taking damage")]
	[Min(0f)]
	private float _delayWait = 0.35f;

	[SerializeField]
	[Tooltip("Duration for the delayed bar to drain to the new health value")]
	[Min(0f)]
	private float _delayDuration = 0.45f;

	[SerializeField]
	private Ease _delayEase = Ease.OutCubic;

	private Tween _barTween;
	private Tween _fadeTween;
	private Sequence _delaySequence;

	private void OnEnable()
	{
		_healthController.OnHealthChanged += HandleHealthChanged;
		_healthController.OnDeath += FadeOut;
		SetFillImmediate(_healthController.GetNormalizedHealth);
		FadeIn();
	}

	private void OnDisable()
	{
		_barTween.Stop();
		_delaySequence.Stop();

		if (_healthController)
		{
			_healthController.OnHealthChanged -= HandleHealthChanged;
			_healthController.OnDeath -= FadeOut;
		}
	}

	private void HandleHealthChanged(float delta, float currentHealth, float maxHealth)
	{
		float targetFill = maxHealth > 0f ? Mathf.Clamp01(currentHealth / maxHealth) : 0f;

		if (Mathf.Approximately(delta, 0f))
		{
			SetFillImmediate(targetFill);
			return;
		}

		UpdateMainBar(targetFill);

		if (delta < 0f)
		{
			UpdateDelayBar(targetFill);
		}
		else
		{
			_delaySequence.Stop();
			_delayBar.fillAmount = Mathf.Max(_delayBar.fillAmount, targetFill);
		}
	}

	private void UpdateMainBar(float targetFill)
	{
		_barTween.Stop();

		if (_barDuration <= 0f)
		{
			_bar.fillAmount = targetFill;
			return;
		}

		_barTween = Tween.Custom(
			_bar,
			_bar.fillAmount,
			targetFill,
			_barDuration,
			(img, val) => img.fillAmount = val,
			_barEase
		);
	}

	private void UpdateDelayBar(float targetFill)
	{
		_delaySequence.Stop();

		if (_delayDuration <= 0f)
		{
			_delayBar.fillAmount = targetFill;
			return;
		}

		_delaySequence = Sequence
			.Create()
			.ChainDelay(_delayWait)
			.Chain(
				Tween.Custom(
					_delayBar,
					_delayBar.fillAmount,
					targetFill,
					_delayDuration,
					(img, val) => img.fillAmount = val,
					_delayEase
				)
			);
	}

	private void SetFillImmediate(float fill)
	{
		_barTween.Stop();
		_delaySequence.Stop();
		_bar.fillAmount = fill;
		_delayBar.fillAmount = fill;
	}

	private void FadeIn()
	{
		_fadeTween.Stop();
		_fadeTween = Tween.Alpha(_barCanvasGroup, 1f, _fadeDuration, startDelay: _fadeDelayDuration);
	}

	private void FadeOut()
	{
		_fadeTween.Stop();
		_fadeTween = Tween.Alpha(_barCanvasGroup, 0f, _fadeDuration, startDelay: _fadeDelayDuration);
	}
}
