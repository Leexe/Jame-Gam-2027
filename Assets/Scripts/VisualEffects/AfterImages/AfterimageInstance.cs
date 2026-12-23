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

	public void ShowImage(SpriteRenderer source, Color color, float fadeDuration, Vector3 offset)
	{
		_fadeTween.Stop();
		_spriteRenderer.sprite = source.sprite;
		_spriteRenderer.flipX = source.flipX;
		_spriteRenderer.flipY = source.flipY;
		_spriteRenderer.color = color;

		Transform t = source.transform;
		transform.localScale = t.lossyScale;
		transform.SetPositionAndRotation(t.position + offset, t.rotation);
		_fadeTween = Tween.Alpha(_spriteRenderer, 0f, fadeDuration);
	}

	public void FadeOut(float duration)
	{
		if (!_fadeTween.isAlive)
		{
			return;
		}

		float remaining = _fadeTween.duration - _fadeTween.elapsedTime;
		if (duration <= 0f || remaining <= 0f)
		{
			_fadeTween.Complete();
			return;
		}

		// Fit the rest of this fade into the requested time without starting a second tween.
		_fadeTween.timeScale = remaining / duration;
	}
}
