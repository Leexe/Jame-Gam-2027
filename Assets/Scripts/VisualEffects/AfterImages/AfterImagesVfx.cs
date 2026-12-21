using System.Collections.Generic;
using AfterImages;
using PrimeTween;
using UnityEngine;

namespace AfterImages
{
	[System.Serializable]
	public struct AfterimageSettings
	{
		[Tooltip("Gradient to cycle through")]
		public Gradient DashGradient;

		[Tooltip("The starting opacity of the afterimages")]
		[Range(0f, 1f)]
		public float StartOpacity;

		[Tooltip("How long before a afterimage instance fades out")]
		[Min(0f)]
		public float FadeDuration;

		[Tooltip("How long to play the afterimages, if negative, then play forever until turned off manually")]
		public float AfterImageDuration;

		[Tooltip("Interval duration between after image")]
		[Min(0f)]
		public float IntervalDuration;

		[Tooltip("How fast to cycle through the gradient")]
		[Min(0f)]
		public float GradientSpeed;

		public AfterimageSettings(
			Gradient dashGradient,
			float startOpacity,
			float fadeDuration,
			float intervalDuration,
			float gradientSpeed,
			float afterImageDuration = -1f
		)
		{
			DashGradient = dashGradient;
			StartOpacity = startOpacity;
			FadeDuration = fadeDuration;
			IntervalDuration = intervalDuration;
			GradientSpeed = gradientSpeed;
			AfterImageDuration = afterImageDuration;
		}
	}
}

public class AfterImagesVfx : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private GameObject _spriteRendererPrefab;

	[SerializeField]
	private List<SpriteRenderer> _spriteToCopy;

	[Header("Settings")]
	[SerializeField]
	[Tooltip("The number of pooled after image instances")]
	private int _maxPoolCount = 20;

	private AfterimageSettings? _settings;
	private readonly List<List<AfterimageInstance>> _pool = new();
	private float _intervalCounter;
	private int _poolIndex;
	private bool _enableAfterImages;
	private Tween _shutdownTween;

	private void Start()
	{
		for (int i = 0; i < _spriteToCopy.Count; i++)
		{
			_pool.Add(new List<AfterimageInstance>());
			for (int j = 0; j < _maxPoolCount; j++)
			{
				AfterimageInstance instance = Instantiate(_spriteRendererPrefab).GetComponent<AfterimageInstance>();
				_pool[i].Add(instance);
			}
		}
	}

	private void OnDisable()
	{
		_shutdownTween.Complete();
	}

	private void Update()
	{
		if (_settings == null)
		{
			return;
		}
		AfterimageSettings settings = _settings.Value;

		if (!_enableAfterImages)
		{
			_intervalCounter = 0f;
			return;
		}

		if (_intervalCounter <= 0f)
		{
			for (int i = 0; i < _pool.Count; i++)
			{
				List<AfterimageInstance> pool = _pool[i];
				pool[_poolIndex]
					.ShowImage(
						_spriteToCopy[i].transform,
						_spriteToCopy[i].sprite,
						settings.DashGradient.Evaluate(Mathf.PingPong(Time.time * settings.GradientSpeed, 1f)),
						settings.StartOpacity,
						settings.FadeDuration
					);
			}
			_poolIndex = (_poolIndex + 1) % _maxPoolCount;
			_intervalCounter = settings.IntervalDuration;
		}
		_intervalCounter -= Time.deltaTime;
	}

	public void StartImages(AfterimageSettings settings)
	{
		_shutdownTween.Stop();
		_settings = settings;
		_intervalCounter = 0f;
		_enableAfterImages = true;
		if (settings.AfterImageDuration >= 0)
		{
			_shutdownTween = Tween.Delay(this, settings.AfterImageDuration, script => script.EndImages());
		}
	}
	
	public void EndImages(float fadeOutDuration)
{
    EndImages();
    for (int i = 0; i < _pool.Count; i++)
    {
        for (int j = 0; j < _pool[i].Count; j++)
        {
            _pool[i][j].FadeOut(fadeOutDuration);
        }
    }
}

	public void EndImages()
	{
		_shutdownTween.Stop();
		_enableAfterImages = false;
	}
}
