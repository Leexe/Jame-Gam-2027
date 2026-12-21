using PrimeTween;
using UnityEngine;

public class AfterimageInstance : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private SpriteRenderer _spriteRenderer;

	private Tween _fadeTween;

	private void OnDisable()
	{
		_fadeTween.Stop();
	}

	public void ShowImage(Transform t, Sprite sprite, Color color, float startOpacity, float fadeDuration)
	{
		_fadeTween.Stop();
		_spriteRenderer.sprite = sprite;
		_spriteRenderer.color = color;
		transform.localScale = t.lossyScale;
		transform.SetPositionAndRotation(t.position, t.rotation);
		_fadeTween = Tween.Alpha(_spriteRenderer, startOpacity, 0f, fadeDuration);
	}

	public void FadeOut(float duration)
	{
		if (!_fadeTween.isAlive)
		{
			return;
		}

		_fadeTween.Stop();
		_fadeTween = Tween.Alpha(_spriteRenderer, _spriteRenderer.color.a, 0f, duration);
	}
}
