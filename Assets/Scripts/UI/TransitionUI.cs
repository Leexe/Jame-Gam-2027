using System;
using System.Collections;
using Animancer;
using UnityEngine;

public class TransitionUI : MonoBehaviour
{
	[Header("Settings")]
	[SerializeField]
	private AnimancerComponent _animancer;

	[Header("Animations")]
	[SerializeField]
	private AnimationClip _fadeIn;

	[SerializeField]
	private AnimationClip _fadeOut;

	private bool _fadingOut;

	private void Start() => FadeIn();

	public void FadeIn(float speed = 1f)
	{
		_fadingOut = false;
		AnimancerState state = _animancer.Play(_fadeIn);
		state.Time = 0f;
		state.Speed = speed;
	}

	public void FadeOut(Action onComplete)
	{
		// Stay black during scene loading and ignore duplicate exit triggers.
		if (_fadingOut)
		{
			return;
		}

		_fadingOut = true;
		StartCoroutine(PlayFadeOut(onComplete));
	}

	private IEnumerator PlayFadeOut(Action onComplete)
	{
		AnimancerState state = _animancer.Play(_fadeOut);
		state.Time = 0f;
		// Respawn plays animations on other characters, outside this Animancer's event dispatch.
		yield return state;
		if (!state.IsInterrupted)
		{
			onComplete();
		}
	}
}
