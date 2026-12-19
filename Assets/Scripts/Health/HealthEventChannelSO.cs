using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "HealthEventChannel", menuName = "Events/HealthEventChannel", order = 1)]
public class HealthEventChannelSO : ScriptableObject
{
	/// <summary>
	/// Event triggered when health is regenerated
	/// Parameters: delta (amount regenerated), currentHealth, maxHealth
	/// </summary>
	public UnityAction<float, float, float> OnRegen;

	public void RaiseRegen(float delta, float currentHealth, float maxHealth)
	{
		OnRegen?.Invoke(delta, currentHealth, maxHealth);
	}

	/// <summary>
	/// Event triggered when healed
	/// Parameters: delta (amount healed), currentHealth, maxHealth
	/// </summary>
	public UnityAction<float, float, float> OnHeal;

	public void RaiseHeal(float delta, float currentHealth, float maxHealth)
	{
		OnHeal?.Invoke(delta, currentHealth, maxHealth);
	}

	/// <summary>
	/// Event triggered when taking damage
	/// Parameters: damage taken, currentHealth, maxHealth
	/// </summary>
	public UnityAction<float, float, float> OnDamage;

	public void RaiseDamage(float delta, float currentHealth, float maxHealth)
	{
		OnDamage?.Invoke(delta, currentHealth, maxHealth);
	}

	/// <summary>
	/// Event triggered when revived
	/// Parameters: currentHealth, maxHealth
	/// </summary>
	public UnityAction<float, float> OnRevive;

	public void RaiseRevive(float currentHealth, float maxHealth)
	{
		OnRevive?.Invoke(currentHealth, maxHealth);
	}

	/// <summary>
	/// Event triggered when entity dies.
	/// </summary>
	public UnityAction OnDeath;

	public void RaiseDeath()
	{
		OnDeath?.Invoke();
	}

	/// <summary>
	/// Event triggered when entity gets i-frames
	/// Parameters: Invincibility Duration
	/// </summary>
	public UnityAction<float> OnIFramesStart;

	public void RaiseIFramesStart(float duration)
	{
		OnIFramesStart?.Invoke(duration);
	}

	/// <summary>
	/// Event triggered when entity i-frames end
	/// </summary>
	public UnityAction OnIFramesEnd;

	public void RaiseIFramesEnd()
	{
		OnIFramesEnd?.Invoke();
	}

	/// <summary>
	/// Event triggered when health changes
	/// Parameters: health change delta, currentHealth, maxHealth
	/// </summary>
	public UnityAction<float, float, float> OnHealthChanged;

	public void RaiseHealthChanged(float delta, float currentHealth, float maxHealth)
	{
		OnHealthChanged?.Invoke(delta, currentHealth, maxHealth);
	}
}
