using System.Collections.Generic;
using Febucci.Numbers;
using UnityEngine;
using Color = UnityEngine.Color;
using Mathf = UnityEngine.Mathf;
using Vector3 = UnityEngine.Vector3;

public class SpriteGroup : MonoBehaviour
{
	[SerializeField]
	private List<SpriteRenderer> _sprites;

	[SerializeField]
	[Range(0f, 1f)]
	private float _alpha = 1f;

	[SerializeField]
	private Color _color;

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

	public Color Color
	{
		get => _color;
		set
		{
			_color = value;
			ApplyColor();
		}
	}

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

	private void ApplyColor()
	{
		for (int i = 0; i < _sprites.Count; i++)
		{
			SpriteRenderer spriteRenderer = _sprites[i];

			if (!spriteRenderer)
			{
				continue;
			}

			spriteRenderer.color = _color;
		}
	}
}
