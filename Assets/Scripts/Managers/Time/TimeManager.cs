using PrimeTween;
using UnityEngine;

public class TimeManager : MonoSingleton<TimeManager>
{
	private const string TimeSlowParameter = "Timeslow";

	// Time.timeScale should not be modified by gameplay elements.
	// it is affected by pausing and debugTimeScale ONLY.

	public bool IsPaused { get; private set; }
	private float _debugTimeScale = 1f;

	[HideInInspector]
	public float GameplayTimeScale1 = 1f; // for slowmo vfx

	[HideInInspector]
	public float GameplayTimeScale2 = 1f; // for freezeframe vfx

	[HideInInspector]
	public float TimestopStrength = 0f; // in-game timestop

	public float GameplayTimeScale => GameplayTimeScale1 * GameplayTimeScale2;
	public float GameplayDt => Time.deltaTime * GameplayTimeScale;
	public float GameplayFixedDt => Time.fixedDeltaTime * GameplayTimeScale;
	private Tween _timeTween;

	// unity msgs

	protected override void OnInitialized()
	{
		UpdateTimeScale();
	}

	protected void OnDisable()
	{
		_timeTween.Stop();
		TimestopStrength = 0f;
		IsPaused = false;

		// FMOD global parameters outlive the scene's time manager.
		if (IsActiveInstance && AudioManager.Instance && FMODUnity.RuntimeManager.IsInitialized)
		{
			AudioManager.Instance.SetGlobalParameter(TimeSlowParameter, 0f);
		}
	}

	// timescale setters

	public void SetPaused(bool paused)
	{
		IsPaused = paused;
		UpdateTimeScale();
	}

	public void SetDebugTimeScale(float v)
	{
		_debugTimeScale = v;
		UpdateTimeScale();
	}

	public float GetTimestoppedTimeScale(float slowedScale = 1f)
	{
		return GameplayTimeScale * Mathf.Lerp(1f, slowedScale, TimestopStrength);
	}

	public void LerpTimeScale(float targetSpeed, float duration)
	{
		_timeTween.Stop();
		_timeTween = Tween.Custom(
			TimestopStrength,
			targetSpeed,
			duration,
			v => TimeManager.Instance.TimestopStrength = v
		);
		AudioManager.Instance.SetGlobalParameter(TimeSlowParameter, targetSpeed);
	}

	// helpers

	private void UpdateTimeScale()
	{
		Time.timeScale = IsPaused ? 0f : _debugTimeScale;
	}
}
