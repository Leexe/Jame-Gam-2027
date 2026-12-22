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
			ApplyColor();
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
		ApplyColor();
	}

	private void ApplyColor()
	{
		Color tint = _color;
		tint.a *= _alpha;

		for (int i = 0; i < _sprites.Count; i++)
		{
			SpriteRenderer spriteRenderer = _sprites[i];

			if (!spriteRenderer)
			{
				continue;
			}

			spriteRenderer.color = tint * _baseColor[i];
		}
	}
}
