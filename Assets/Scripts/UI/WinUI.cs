using PrimeTween;
using UnityEngine;

public class WinUI : MonoBehaviour
{
	[SerializeField]
	private CanvasGroup _canvasGroup;

	private Tween _fade;

	private void OnEnable()
	{
		_canvasGroup.alpha = 0f;
		GameManager.Instance.OnGameWin += ShowUI;
	}

	private void OnDisable()
	{
		_fade.Stop();
		if (GameManager.Instance != null)
		{
			GameManager.Instance.OnGameWin -= ShowUI;
		}
	}

	private void ShowUI()
	{
		_fade = Tween.Alpha(_canvasGroup, 1f, 2f, useUnscaledTime: true);
	}
}
