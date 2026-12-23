using System;
using System.Collections;
using Animancer;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class TransitionUI : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private AnimancerComponent _animancer;

	[SerializeField]
	private CanvasGroup _canvasGroup;

	[Header("Animations")]
	[SerializeField]
	private AnimationClip _fadeIn;

	[SerializeField]
	private AnimationClip _fadeOut;

	public bool IsTransitioning { get; private set; }

	public void FadeIn(float speed = 1f, Action onComplete = null)
	{
		StartCoroutine(PlayFade(_fadeIn, speed, onComplete));
	}

	public void FadeOut(Action onComplete)
	{
		// Stay black during scene loading and ignore duplicate exit triggers.
		if (IsTransitioning)
		{
			return;
		}

		StartCoroutine(PlayFade(_fadeOut, 1f, onComplete));
	}

	private IEnumerator PlayFade(AnimationClip clip, float speed, Action onComplete)
	{
		IsTransitioning = true;
		_canvasGroup.blocksRaycasts = true;
		AnimancerState state = _animancer.Play(clip);
		state.Time = 0f;
		state.Speed = speed;
		// Respawn plays animations on other characters, outside this Animancer's event dispatch.
		yield return state;
		if (!state.IsInterrupted)
		{
			// Remain locked while the next scene loads or until the respawn fade-in finishes.
			IsTransitioning = clip == _fadeOut;
			_canvasGroup.blocksRaycasts = IsTransitioning;
			onComplete?.Invoke();
		}
	}
}
