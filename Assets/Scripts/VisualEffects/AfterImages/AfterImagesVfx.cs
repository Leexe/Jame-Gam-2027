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

		[Tooltip("Maximum random offset shared by all sprites in an afterimage")]
		public Vector2 RandomizedSpawnOffset;

		[Tooltip("How fast to cycle through the gradient")]
		[Min(0f)]
		public float GradientSpeed;

		public AfterimageSettings(
			Gradient dashGradient,
			float startOpacity,
			float fadeDuration,
			float intervalDuration,
			float gradientSpeed,
			float afterImageDuration = -1f,
			Vector2 randomizedSpawnOffset = default
		)
		{
			DashGradient = dashGradient;
			StartOpacity = startOpacity;
			FadeDuration = fadeDuration;
			IntervalDuration = intervalDuration;
			GradientSpeed = gradientSpeed;
			AfterImageDuration = afterImageDuration;
			RandomizedSpawnOffset = randomizedSpawnOffset;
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
	[Min(1)]
	[Tooltip("The number of pooled after image instances")]
	private int _maxPoolCount = 20;

	private AfterimageSettings? _settings;
	private AfterimageInstance[,] _pool;
	private float _intervalCounter;
	private int _poolIndex;
	private Tween _shutdownTween;

	private void Start()
	{
		if (!_spriteRendererPrefab || !_spriteRendererPrefab.TryGetComponent(out AfterimageInstance prefab))
		{
			Debug.LogError("Assign a prefab with an AfterimageInstance component", this);
			enabled = false;
			return;
		}

		_pool = new AfterimageInstance[_maxPoolCount, _spriteToCopy.Count];
		for (int i = 0; i < _maxPoolCount; i++)
		{
			for (int j = 0; j < _spriteToCopy.Count; j++)
			{
				_pool[i, j] = Instantiate(prefab);
			}
		}
	}

	private void OnDisable()
	{
		EndImages(0f);
	}

	private void LateUpdate()
	{
		if (!_settings.HasValue || Time.deltaTime <= 0f)
		{
			return;
		}

		_intervalCounter -= Time.deltaTime;
		if (_intervalCounter > 0f)
		{
			return;
		}

		AfterimageSettings settings = _settings.Value;
		Color color = settings.DashGradient.Evaluate(Mathf.PingPong(Time.time * settings.GradientSpeed, 1f));
		color.a = settings.StartOpacity;

		Vector2 range = settings.RandomizedSpawnOffset;
		Vector3 offset =
			range == Vector2.zero
				? Vector3.zero
				: new Vector3(Random.Range(-range.x / 2, range.x / 2), Random.Range(-range.y / 2, range.y / 2), 0f);
		for (int i = 0; i < _spriteToCopy.Count; i++)
		{
			SpriteRenderer source = _spriteToCopy[i];
			if (source && source.enabled && source.gameObject.activeInHierarchy && source.sprite)
			{
				_pool[_poolIndex, i].ShowImage(source, color, settings.FadeDuration, offset);
			}
		}

		_poolIndex = (_poolIndex + 1) % _pool.GetLength(0);
		_intervalCounter = settings.IntervalDuration;
	}

	public void StartImages(AfterimageSettings settings)
	{
		_shutdownTween.Stop();
		_settings = settings;
		_intervalCounter = 0f;
		if (settings.AfterImageDuration >= 0)
		{
			_shutdownTween = Tween.Delay(this, settings.AfterImageDuration, script => script.EndImages());
		}
	}

	public void EndImages(float fadeOutDuration)
	{
		EndImages();
		if (_pool == null)
		{
			return;
		}

		foreach (AfterimageInstance image in _pool)
		{
			image.FadeOut(fadeOutDuration);
		}
	}

	public void EndImages()
	{
		_shutdownTween.Stop();
		_settings = null;
	}
}
