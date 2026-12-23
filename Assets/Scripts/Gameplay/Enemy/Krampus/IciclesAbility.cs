using FMOD.Studio;
using UnityEngine;

public class IciclesAbility : MonoBehaviour
{
    public IcicleSpawner Spawner;
    public IcicleSpawner Phase2Spawner;

    private EventInstance _showerSound;

    public void ActivateIcicles() => StartShower(Spawner);

    public void ActivatePhase2Icicles() => StartShower(Phase2Spawner);

    private void StartShower(IcicleSpawner spawner)
    {
        spawner.TriggerIcicles();
        if (!_showerSound.isValid())
        {
            _showerSound = AudioManager.Instance.CreateInstance(FMODEvents.Instance.Icicles_Sfx);
        }
        AudioManager.Instance.PlayInstanceAtStart(_showerSound);
    }

    public void ClearIcicles()
    {
        StopShowerSound();
        if (Spawner)
        {
            Spawner.ClearIcicles();
        }
        if (Phase2Spawner)
        {
            Phase2Spawner.ClearIcicles();
        }
    }

    private void OnDisable() => StopShowerSound();

    private void StopShowerSound()
    {
        if (AudioManager.Instance && _showerSound.isValid())
        {
            AudioManager.Instance.DestroyInstance(_showerSound, allowFadeOut: false);
            _showerSound = default;
        }
    }
}
