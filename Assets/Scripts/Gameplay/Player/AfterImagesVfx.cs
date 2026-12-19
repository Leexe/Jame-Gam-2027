using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

public class AfterImagesVfx : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private GameObject _spriteRendererPrefab;

	[SerializeField]
	private List<SpriteRenderer> _spriteToCopy;

	[Header("Settings")]
	[SerializeField]
	private int _maxPoolCount = 10;

	[SerializeField]
	private float _startOpacity = 0.6f;

	[SerializeField]
	private float _fadeDuration = 0.5f;

	[SerializeField]
	private float _intervalDuration = 0.1f;

	[SerializeField]
	private float _gradientSpeed = 1f;

	private Gradient _gradient;
	private readonly List<List<AfterimageInstance>> _pool = new();
	private float _intervalCounter;
	private int _poolIndex;
	private bool _enableAfterImages;
	private Tween _tween;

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

	private void Update()
	{
		if (!_enableAfterImages)
		{
			_intervalDuration -= 0f;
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
						_gradient.Evaluate(Mathf.PingPong(Time.time * _gradientSpeed, 1f)),
						_startOpacity,
						_fadeDuration
					);
				_poolIndex = (_poolIndex + 1) % _maxPoolCount;
				_intervalCounter = _intervalDuration;
			}
		}
		_intervalCounter -= Time.deltaTime;
	}

	public void StartImages(Gradient gradient)
	{
		_gradient = gradient;
		_enableAfterImages = true;
	}

	public void StartImages(Gradient gradient, float duration)
	{
		_gradient = gradient;
		_enableAfterImages = true;
		_tween.Stop();
		_tween = Tween.Delay(this, duration, script => script.EndImages());
	}

	public void EndImages()
	{
		_enableAfterImages = false;
	}
}
