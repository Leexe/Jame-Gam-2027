using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "HealthSO", menuName = "Gameplay/HealthSO")]
public class HealthSO : ScriptableObject
{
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
}
