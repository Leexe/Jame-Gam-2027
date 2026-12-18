using UnityEngine;

public abstract class TimeScaleBehaviour : MonoBehaviour
{
	[Header("TimeScale")]
	[Tooltip("Effective timescale when time is frozen")]
	public float SlowedScale = 0f;

	//

	private void Update()
	{
		float mult = TimeManager.Instance.GetTimestoppedTimeScale(SlowedScale);
		OnUpdate(Time.deltaTime * mult);
	}

	private void FixedUpdate()
	{
		float mult = TimeManager.Instance.GetTimestoppedTimeScale(SlowedScale);
		OnFixedUpdate(Time.fixedDeltaTime * mult);
	}

	//

	protected virtual void OnUpdate(float dt) { }

	protected virtual void OnFixedUpdate(float fixedDt) { }
}
