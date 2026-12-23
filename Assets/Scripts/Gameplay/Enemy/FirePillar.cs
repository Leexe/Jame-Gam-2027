using System;
using Animancer;
using Sirenix.OdinInspector;
using UnityEngine;

public class FirePillar : TimeScaleBehaviour
{
	public SpriteRenderer SpriteRenderer;
	public AnimancerComponent Animancer;
	public AnimationClip PillarClip;
	public Collider2D Hitbox;

	public event Action<FirePillar> Finished;

	private AnimancerState _animancerState;
	private bool _triggered;
	private float _timer;
	private float _playbackSpeed;

	private void Awake()
	{
		_animancerState = Animancer.States.GetOrCreate(PillarClip);
	}

	protected override void OnFixedUpdate(float fixedDt)
	{
		if (!_triggered)
		{
			return;
		}

		if (_timer > 0f)
		{
			_timer -= fixedDt;
			return;
		}

		if (!_animancerState.IsPlaying)
		{
			Animancer.Play(_animancerState);
			AudioManager.Instance.PlayOneShot(FMODEvents.Instance.FirePillar_Sfx, transform.position);
			_animancerState.Time = 0f;
			SpriteRenderer.enabled = true;
		}

		_animancerState.Speed = _playbackSpeed * CurrentTimeScale;
		if (_animancerState.NormalizedTime >= 1f)
		{
			Finish();
		}
	}

	public void Finish()
	{
		if (!_triggered)
		{
			return;
		}

		_triggered = false;
		_timer = 0f;
		_animancerState.Stop();
		SpriteRenderer.enabled = false;
		Hitbox.enabled = false;
		gameObject.SetActive(false);
		Finished?.Invoke(this);
	}

	[Button, DisableInEditorMode]
	public void Trigger(float duration, float direction = 1f, float delay = 0f)
	{
		Vector3 scale = transform.localScale;
		scale.x = Mathf.Abs(scale.x) * direction;
		transform.localScale = scale;

		_triggered = true;
		_timer = delay;
		_playbackSpeed = PillarClip.length / Mathf.Max(duration, Time.fixedDeltaTime);
		gameObject.SetActive(true);
		SpriteRenderer.enabled = false;
		Hitbox.enabled = false;
	}
}
