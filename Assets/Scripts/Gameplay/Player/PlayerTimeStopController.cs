using System;
using Sirenix.OdinInspector;
using UnityEngine;

public class PlayerTimeStopController : MonoBehaviour
{
	[SerializeField]
	private PlayerSettingsSO _playerSettings;

	[SerializeField]
	[Min(0)]
	private float _timeFadeInDuration = 0.1f;

	[SerializeField]
	[Min(0)]
	private float _timeFadeOutDuration = 0.5f;

	[SerializeField]
	[Tooltip("How long a player can time freeze at once")]
	private float _timeFreezeMaxDuration = 3f;

	[SerializeField]
	[Tooltip("How much percent of meter is recharged every second")]
	[SuffixLabel("%")]
	[Range(0f, 100f)]
	private float _timeFreezeRechargeRate = 33f;

	[SerializeField]
	[Tooltip("Delay after cancelling time freeze before build up")]
	[Min(0f)]
	private float _timeFreezeRechargeDelay = 0.3f;

	[SerializeField]
	[Range(0f, 1f)]
	private float _slowestTimeScale = 0.1f;

	[SerializeField]
	[Tooltip("How long after a cancellation before being able to time freeze again")]
	private float _timeFreezeCooldown = 0.8f;

	[SerializeField]
	[Tooltip("How long after meter reaches zero before being able to time freeze again")]
	private float _timeFreezeBurnOutCooldown = 1.6f;

	public bool IsActive { get; private set; }
	public event Action OnTimeStopStart;
	public event Action OnTimeStopEnd;

	private float _cooldownTimer;
	private float _timeFreezeRechargeDelayTimer;
	private float _meter;

	private void OnEnable()
	{
		InputManager.Instance.OnTimeStopPerformed += ToggleTimeStop;
		_meter = _timeFreezeMaxDuration;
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
		if (!IsActive && _meter < _timeFreezeMaxDuration && _timeFreezeRechargeDelayTimer <= 0f)
		{
			_meter = Mathf.Min(
				_meter + deltaTime * (_timeFreezeRechargeRate / 100f) * _timeFreezeMaxDuration,
				_timeFreezeMaxDuration
			);
		}

		// Meter Burn Out
		if (IsActive && _meter <= 0)
		{
			Deactivate();
			_cooldownTimer = _timeFreezeBurnOutCooldown;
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
		else if (_cooldownTimer <= 0f && _meter > 0f)
		{
			Activate();
		}
	}

	private void Activate()
	{
		IsActive = true;
		TimeManager.Instance.LerpTimeScale(1f - _slowestTimeScale, _timeFadeInDuration);
		OnTimeStopStart?.Invoke();
	}

	private void Deactivate()
	{
		IsActive = false;
		_cooldownTimer = _timeFreezeCooldown;
		_timeFreezeRechargeDelayTimer = _timeFreezeRechargeDelay;
		TimeManager.Instance.LerpTimeScale(0f, _timeFadeOutDuration);
		OnTimeStopEnd?.Invoke();
	}
}
