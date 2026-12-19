using System.Collections.Generic;
using UnityEngine;

public class SpriteGroup : MonoBehaviour
{
	[SerializeField]
	private List<SpriteRenderer> _sprites;

	[SerializeField]
	[Range(0f, 1f)]
	private float _alpha = 1f;

	private List<float> _baseAlpha = new();

	public float Alpha
	{
		get => _alpha;
		set
		{
			_alpha = Mathf.Clamp01(value);
			ApplyAlpha();
		}
	}

	// private void OnValidate()
	// {
	// 	Alpha = _alpha;
	// }

	private void Awake()
	{
		foreach (SpriteRenderer t in _sprites)
		{
			if (!t)
			{
				continue;
			}

			_baseAlpha.Add(t.color.a);
		}
		ApplyAlpha();
	}

	private void ApplyAlpha()
	{
		for (int i = 0; i < _sprites.Count; i++)
		{
			SpriteRenderer spriteRenderer = _sprites[i];

			if (!spriteRenderer)
			{
				continue;
			}

			Color c = spriteRenderer.color;
			c.a = _alpha * _baseAlpha[i];
			spriteRenderer.color = c;
		}
	}
}
