using PrimeTween;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

public class TimeStopTester : MonoBehaviour
{
    private Tween _tween;

    private void Update()
    {
        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            StopTime();
        }
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            ResumeTime();
        }
    }

    private void OnDestroy()
    {
        _tween.Stop();
    }


    [Button]
    public void StopTime()
    {
        _tween.Stop();
        _tween = Tween.Custom(0f, 0.99f, 0.0000001f, (v) => TimeManager.Instance.TimestopStrength = v);
    }

    [Button]
    public void ResumeTime()
    {
        _tween.Stop();
        _tween = Tween.Custom(0.99f, 0f, 1.5f, (v) => TimeManager.Instance.TimestopStrength = v);
    }
}
