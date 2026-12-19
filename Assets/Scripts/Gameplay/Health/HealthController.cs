using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

public class HealthController : MonoBehaviour
{
	#region Settings

	[TabGroup("Details", "General")]
	[Tooltip("How much health the entity has")]
	[SerializeField]
	[MinValue(0)]
	private float _maxHealth = 100f;

	[TabGroup("Details", "General")]
	[Tooltip("Enable broadcasting health events via ScriptableObject channel")]
	[SerializeField]
	[ToggleLeft]
	private bool _enableEventChannel;

	[TabGroup("Details", "General")]
	[Tooltip("Event channel to raise events")]
	[SerializeField]
	[ShowIf("_enableEventChannel")]
	[Indent]
	private HealthEventChannelSO _channel;
	private HealthEventChannelSO Channel => _enableEventChannel ? _channel : null;

	[TabGroup("Details", "Regeneration")]
	[Tooltip("Allows the entity to regenerate health over time")]
	[SerializeField]
	[ToggleLeft]
	private bool _toggleRegeneration;

	[TabGroup("Details", "Regeneration")]
	[Tooltip("How much health the entity heals per second")]
	[ShowIf("_toggleRegeneration")]
	[SerializeField]
	[MinValue(0)]
	[Indent]
	private float _baseRegen = 1f;

	[TabGroup("Details", "Regeneration")]
	[Tooltip("How long after being hit does regeneration start")]
	[ShowIf("_toggleRegeneration")]
	[SerializeField]
	[MinValue(0)]
	[SuffixLabel("seconds")]
	[Indent]
	private float _regenerationDelay;

	[TabGroup("Details", "Invincibility")]
	[Tooltip("If true, the entity will be invincible for a short time after taking damage")]
	[SerializeField]
	[ToggleLeft]
	private bool _toggleInvincibilityFramesAfterHit;

	[TabGroup("Details", "Invincibility")]
	[Tooltip("If true, the entity will be invincible for a short time after spawning")]
	[SerializeField]
	[ShowIf("_toggleInvincibilityFramesAfterHit")]
	[Indent]
	private bool _spawnInvincibility;

	[TabGroup("Details", "Invincibility")]
	[Tooltip("How long the i-frames last after getting damaged")]
	[ShowIf("_toggleInvincibilityFramesAfterHit")]
	[SerializeField]
	[MinValue(0)]
	[SuffixLabel("seconds")]
	[Indent]
	private float _invincibilityTimeAfterDamage = 1f;

	[TabGroup("Details", "Debug")]
	[Tooltip("When enabled, the entity cannot take damage")]
	[SerializeField]
	[ToggleLeft]
	private bool _godMode;

	#endregion

	#region State

	[field: TabGroup("Details", "Debug")]
	[field: SerializeField]
	public float Health { get; private set; }

	private float _timeSinceHurt;
	private float _regeneration;
	private bool _isInvincible;

	public bool IsDead { get; private set; }

	private bool CanTakeDamage
	{
		get
		{
			if (_godMode)
			{
				return false;
			}

			if (IsDead)
			{
				return false;
			}

			if (_toggleInvincibilityFramesAfterHit && _timeSinceHurt <= _invincibilityTimeAfterDamage)
			{
				return false;
			}

			return true;
		}
	}

	private bool CanRegenerate
	{
		get
		{
			if (_godMode)
			{
				return false;
			}

			if (IsDead)
			{
				return false;
			}

			if (!_toggleRegeneration || IsFullHealth || _timeSinceHurt <= _regenerationDelay)
			{
				return false;
			}

			return true;
		}
	}

	#endregion

	#region Events

	// Events

	/// <summary>
	/// Event triggered when health is regenerated. Parameters: delta (amount regenerated), currentHealth, maxHealth
	/// </summary>
	[HideInInspector]
	public UnityEvent<float, float, float> OnRegen;

	/// <summary>
	/// Event triggered when entity is healed. Parameters: delta (amount healed), currentHealth, maxHealth
	/// </summary>
	[HideInInspector]
	public UnityEvent<float, float, float> OnHeal;

	/// <summary>
	/// Event triggered when entity takes damage. Parameters: delta (damage taken), currentHealth, maxHealth
	/// </summary>
	[HideInInspector]
	public UnityEvent<float, float, float> OnDamage;

	/// <summary>
	/// Event triggered when entity is revived. Parameters: currentHealth, maxHealth
	/// </summary>
	[HideInInspector]
	public UnityEvent<float, float> OnRevive;

	/// <summary>
	/// Event triggered when entity dies.
	/// </summary>
	[HideInInspector]
	public UnityEvent OnDeath;

	/// <summary>
	/// Event triggered when health changes. Parameters: delta (change amount), currentHealth, maxHealth
	/// </summary>
	[HideInInspector]
	public UnityEvent<float, float, float> OnHealthChanged;

	#endregion

	#region Properties

	// Getters
	public bool IsAlive => !IsDead;
	public bool IsFullHealth => Health >= _maxHealth;

	public float MaxHealth => _maxHealth;
	public float GetNormalizedHealth => _maxHealth > 0 ? Health / _maxHealth : 0;

	#endregion

	#region Initialization

	private void Awake()
	{
		Health = _maxHealth;
		IsDead = false;

		_regeneration = _toggleRegeneration ? _baseRegen : 0f;
		_timeSinceHurt = _toggleInvincibilityFramesAfterHit && _spawnInvincibility ? 0f : float.MaxValue;
	}

	private void Start()
	{
		InitializeHealth();
	}

	private void InitializeHealth()
	{
		OnHealthChanged?.Invoke(0, Health, _maxHealth);
		Channel?.RaiseHealthChanged(0, Health, _maxHealth);
	}

	#endregion

	#region Logic

	private void Update()
	{
		HandleRegeneration(Time.deltaTime);
		if (_isInvincible && _toggleInvincibilityFramesAfterHit && _timeSinceHurt >= _invincibilityTimeAfterDamage)
		{
			_isInvincible = false;
			Channel?.RaiseIFramesEnd();
		}
		_timeSinceHurt += Time.deltaTime;
	}

	private void HandleRegeneration(float deltaTime)
	{
		if (CanRegenerate)
		{
			float amount = _regeneration * deltaTime;

			if (_regeneration <= 0)
			{
				return;
			}

			Heal(amount);
			OnRegen?.Invoke(amount, Health, _maxHealth);
			Channel?.RaiseRegen(amount, Health, _maxHealth);
		}
	}

	#endregion

	#region Public API

	/// <summary>
	/// Kills the entity
	/// </summary>
	[TabGroup("Details", "Debug")]
	[Button("Kill")]
	public void Kill()
	{
		if (IsDead)
		{
			return;
		}

		float previousHealth = Health;
		Health = 0f;
		IsDead = true;
		_isInvincible = false;

		if (Mathf.Approximately(Health, previousHealth))
		{
			OnHealthChanged?.Invoke(Health - previousHealth, Health, _maxHealth);
		}
		OnDeath?.Invoke();
		Channel?.RaiseDeath();
		Channel?.RaiseHealthChanged(Health - previousHealth, Health, _maxHealth);
	}

	/// <summary>
	/// Heals the entity by the specified amount
	/// </summary>
	/// <param name="amount">Amount to heal.</param>
	[TabGroup("Details", "Debug")]
	[Button("Heal")]
	public void Heal(float amount)
	{
		if (IsDead)
		{
			return;
		}

		if (amount <= 0)
		{
			return;
		}

		float previousHealth = Health;
		Health += amount;
		Health = Mathf.Min(Health, _maxHealth);

		float diff = Health - previousHealth;
		if (diff > 0)
		{
			OnHeal?.Invoke(diff, Health, _maxHealth);
			OnHealthChanged?.Invoke(diff, Health, _maxHealth);
			Channel?.RaiseHeal(diff, Health, _maxHealth);
			Channel?.RaiseHealthChanged(diff, Health, _maxHealth);
		}
	}

	/// <summary>
	/// Make the entity take the given amount of damage and mark the entity as dead when health is less than or equal to 0
	/// </summary>
	/// <param name="damage">Damage to take</param>
	[TabGroup("Details", "Debug")]
	[Button("Take Damage")]
	public void TakeDamage(float damage)
	{
		if (CanTakeDamage)
		{
			if (damage <= 0)
			{
				return;
			}

			Health -= damage;
			Health = Mathf.Max(Health, 0f);
			_timeSinceHurt = 0f;

			OnDamage?.Invoke(damage, Health, _maxHealth);
			OnHealthChanged?.Invoke(-damage, Health, _maxHealth);
			Channel?.RaiseDamage(damage, Health, _maxHealth);
			Channel?.RaiseHealthChanged(-damage, Health, _maxHealth);

			// If the entity is below a certain threshold of health, trigger death
			if (Health <= 0.01f)
			{
				Kill();
			}
			// If entity doesn't die, then toggle iframes
			else
			{
				if (_toggleInvincibilityFramesAfterHit)
				{
					Channel?.RaiseIFramesStart(_invincibilityTimeAfterDamage);
					_isInvincible = true;
				}
			}
		}
	}

	/// <summary>
	/// Revives the entity and sets their health to the normalized health amount
	/// </summary>
	/// <param name="healthNormalized">
	/// A value from 0-1 that lerp between 0 and max health, setting the entity's health to that
	/// amount.
	/// </param>
	[TabGroup("Details", "Debug")]
	[Button("Revive")]
	public void Revive(float healthNormalized = 1f)
	{
		IsDead = false;
		float previousHealth = Health;
		float healAmount = healthNormalized * _maxHealth;
		Health = Mathf.Clamp(healAmount, 0, _maxHealth);
		float diff = Health - previousHealth;

		if (_spawnInvincibility)
		{
			_isInvincible = true;
			_timeSinceHurt = 0f;
			Channel?.RaiseIFramesStart(_invincibilityTimeAfterDamage);
		}
		else
		{
			_isInvincible = false;
			_timeSinceHurt = float.MaxValue;
		}

		OnRevive?.Invoke(Health, _maxHealth);
		OnHealthChanged?.Invoke(diff, Health, _maxHealth);
		Channel?.RaiseRevive(Health, _maxHealth);
		Channel?.RaiseHealthChanged(diff, Health, _maxHealth);
	}

	/// <summary>
	/// Changes the regeneration rate
	/// </summary>
	/// <param name="regenRate">Amount of healing per second</param>
	public void SetRegeneration(float regenRate)
	{
		_regeneration = regenRate;
	}

	/// <summary>
	/// Sets the entity's health based on the normalized value
	/// </summary>
	/// <param name="healthNormalized">
	/// A value from 0-1 that lerp between 0 and max health, setting the entity's health to that
	/// amount
	/// </param>
	public void SetHealth(float healthNormalized = 1f)
	{
		float previousHealth = Health;
		Health = Mathf.Clamp(_maxHealth * healthNormalized, 0, _maxHealth);
		float diff = Health - previousHealth;

		OnHealthChanged?.Invoke(diff, Health, _maxHealth);
		Channel?.RaiseHealthChanged(diff, Health, _maxHealth);
	}

	/// <summary>
	/// Sets the maximum health of the entity
	/// </summary>
	/// <param name="newMax">The new value for maximum health.</param>
	/// <param name="healToFull">If true, sets current health to current max health.</param>
	[TabGroup("Details", "Debug")]
	[Button("Set Max Health")]
	public void SetMaxHealth(float newMax, bool healToFull = false)
	{
		float previousHealth = Health;
		_maxHealth = newMax;
		if (healToFull)
		{
			Health = _maxHealth;
		}
		else
		{
			// Clamp current health if it exceeds new max
			if (Health > _maxHealth)
			{
				Health = _maxHealth;
			}
		}

		float diff = Health - previousHealth;
		OnHealthChanged?.Invoke(diff, Health, _maxHealth);
		Channel?.RaiseHealthChanged(diff, Health, _maxHealth);
	}

	#endregion
}
