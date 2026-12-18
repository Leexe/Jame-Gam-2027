using UnityEngine;

public class TimeManager : MonoSingleton<TimeManager>
{
	// Time.timeScale should not be modified by gameplay elements.
	// it is affected by pausing and debugTimeScale ONLY.

	private bool _isPaused = false;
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

	// unity msgs

	protected override void OnInitialized()
	{
		UpdateTimeScale();
	}

	// timescale setters

	public void SetPaused(bool v)
	{
		_isPaused = v;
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

	// helpers

	private void UpdateTimeScale()
	{
		Time.timeScale = _isPaused ? 0f : _debugTimeScale;
	}
}
