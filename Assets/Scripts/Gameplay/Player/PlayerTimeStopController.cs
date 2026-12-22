using System;
using UnityEngine;

public class PlayerTimeStopController : MonoBehaviour
{
	[SerializeField]
	private PlayerSettingsSO _playerSettings;

	[SerializeField]
	private HealthController _health;

	public bool IsActive { get; private set; }
	public bool IsRecharging =>
		!IsActive && _meter < _playerSettings.TimeFreezeMaxDuration && _playerSettings.TimeFreezeRechargeRate > 0f;
	public float MeterNormalized => Mathf.Clamp01(_meter / _playerSettings.TimeFreezeMaxDuration);
	public bool CanEnable => _cooldownTimer <= 0f && _meter > 0f && _health.IsAlive;
	public event Action OnTimeStopStart;
	public event Action OnTimeStopEnd;

	private float _cooldownTimer;
	private float _timeFreezeRechargeDelayTimer;
	private float _meter;

	private void OnEnable()
	{
		InputManager.Instance.OnTimeStopPerformed += ToggleTimeStop;
		_health.OnDeath += Deactivate;
		_meter = _playerSettings.TimeFreezeMaxDuration;
	}

	private void OnDisable()
	{
		if (InputManager.Instance)
		{
			InputManager.Instance.OnTimeStopPerformed -= ToggleTimeStop;
		}

		IsActive = false;
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		HandleMeter(deltaTime);
		HandleDelay(deltaTime);
		HandleCooldown(deltaTime);
	}

	private void HandleDelay(float deltaTime)
	{
		if (!IsActive && _timeFreezeRechargeDelayTimer > 0f)
		{
			_timeFreezeRechargeDelayTimer -= deltaTime;
		}
	}

	private void HandleCooldown(float deltaTime)
	{
		if (!IsActive && _cooldownTimer > 0f && _timeFreezeRechargeDelayTimer <= 0f)
		{
			_cooldownTimer -= deltaTime;
		}
	}

	private void HandleMeter(float deltaTime)
	{
		// Meter Build Up
		if (!IsActive && _meter < _playerSettings.TimeFreezeMaxDuration && _timeFreezeRechargeDelayTimer <= 0f)
		{
			_meter = Mathf.Min(
				_meter
					+ (
						deltaTime
						* (_playerSettings.TimeFreezeRechargeRate / 100f)
						* _playerSettings.TimeFreezeMaxDuration
					),
				_playerSettings.TimeFreezeMaxDuration
			);
		}

		// Meter Burn Out
		if (IsActive && _meter <= 0)
		{
			Deactivate();
			_cooldownTimer = _playerSettings.TimeFreezeBurnOutCooldown;
		}
		// Meter Drain
		else if (IsActive)
		{
			_meter = Mathf.Max(_meter - deltaTime, 0f);
		}
	}

	public void ToggleTimeStop()
	{
		if (IsActive)
		{
			Deactivate();
		}
		else if (CanEnable)
		{
			Activate();
		}
	}

	private void Activate()
	{
		if (!IsActive)
		{
			IsActive = true;
			TimeManager.Instance.LerpTimeScale(
				1f - _playerSettings.SlowestTimeScale,
				_playerSettings.TimeFadeInDuration
			);
			AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Timestop_Sfx);
			OnTimeStopStart?.Invoke();
		}
	}

	private void Deactivate()
	{
		if (IsActive)
		{
			IsActive = false;
			_cooldownTimer = _playerSettings.TimeFreezeCooldown;
			_timeFreezeRechargeDelayTimer = _playerSettings.TimeFreezeRechargeDelay;
			TimeManager.Instance.LerpTimeScale(0f, _playerSettings.TimeFadeOutDuration);
			AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Timeresume_Sfx);
			OnTimeStopEnd?.Invoke();
		}
	}
}
