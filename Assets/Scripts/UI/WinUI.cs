using PrimeTween;
using UnityEngine;

public class WinUI : MonoBehaviour
{
	[SerializeField]
	private CanvasGroup _canvasGroup;

	private void OnEnable()
	{
		GameManager.Instance.OnGameWin += ShowUI;
	}

	private void OnDisable()
	{
		if (GameManager.Instance != null)
		{
			GameManager.Instance.OnGameWin += ShowUI;
		}
	}

	private void ShowUI()
	{
		Tween.Alpha(_canvasGroup, 1f, 2f);
	}
}
