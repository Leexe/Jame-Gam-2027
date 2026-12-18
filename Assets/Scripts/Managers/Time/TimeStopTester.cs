using PrimeTween;
using Sirenix.OdinInspector;
using UnityEngine;

public class TimeStopTester : MonoBehaviour
{
    private Tween _tween;

    public void OnDestroy()
    {
        _tween.Stop();
    }

    [Button]
    public void StopTime()
    {
        _tween.Stop();
        _tween = Tween.Custom(0f, 1f, 0.0000001f, (v) => TimeManager.Instance.TimestopStrength = v);
    }

    [Button]
    public void ResumeTime()
    {
        _tween.Stop();
        _tween = Tween.Custom(1f, 0f, 1.5f, (v) => TimeManager.Instance.TimestopStrength = v);
    }
}
