using UnityEngine;

public abstract class TimeScaleBehaviour : MonoBehaviour
{
	[Header("TimeScale")]
	[Tooltip("Effective timescale when time is frozen")]
	public float SlowedScale = 0f;

	public float CurrentTimeScale => TimeManager.Instance.GetTimestoppedTimeScale(SlowedScale);

	//

	private void Update()
	{
		float mult = TimeManager.Instance.GetTimestoppedTimeScale(SlowedScale);
		OnUpdate(Time.deltaTime * CurrentTimeScale);
	}

	private void FixedUpdate()
	{
		OnFixedUpdate(Time.fixedDeltaTime * CurrentTimeScale);
	}

	//

	protected virtual void OnUpdate(float dt) { }

	protected virtual void OnFixedUpdate(float fixedDt) { }
}
