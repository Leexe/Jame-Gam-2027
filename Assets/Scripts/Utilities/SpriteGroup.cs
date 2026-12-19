using System.Collections.Generic;
using UnityEngine;
using Color = UnityEngine.Color;
using Mathf = UnityEngine.Mathf;

public class SpriteGroup : MonoBehaviour
{
	[SerializeField]
	private List<SpriteRenderer> _sprites;

	private float _alpha = 1f;
	private Color _color = Color.white;

	private List<Color> _baseColor = new();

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
			_baseColor.Add(!t ? Color.white : t.color);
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
			c.a = _alpha * _baseColor[i].a;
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

			Color c = _color;
			spriteRenderer.color = _color * _baseColor[i];
		}
	}
}
