using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "HealthSO", menuName = "Gameplay/HealthSO")]
public class HealthSO : ScriptableObject
{
	[field: TabGroup("Details", "General")]
	[field: Tooltip("How much health the entity has")]
	[field: SerializeField]
	[field: MinValue(0)]
	public float MaxHealth { get; private set; } = 100f;

	[field: TabGroup("Details", "General")]
	[field: Tooltip("Enable broadcasting health events via ScriptableObject channel")]
	[field: SerializeField]
	[field: ToggleLeft]
	public bool EnableEventChannel { get; private set; }

	[field: TabGroup("Details", "General")]
	[field: Tooltip("Event channel to raise events")]
	[field: SerializeField]
	[field: ShowIf("_enableEventChannel")]
	[field: Indent]
	public HealthEventChannelSO Channel { get; private set; }

	[field: TabGroup("Details", "Regeneration")]
	[field: Tooltip("Allows the entity to regenerate health over time")]
	[field: SerializeField]
	[field: ToggleLeft]
	public bool ToggleRegeneration { get; private set; }

	[field: TabGroup("Details", "Regeneration")]
	[field: Tooltip("How much health the entity heals per second")]
	[field: ShowIf("_toggleRegeneration")]
	[field: SerializeField]
	[field: MinValue(0)]
	[field: Indent]
	public float BaseRegen { get; private set; } = 1f;

	[field: TabGroup("Details", "Regeneration")]
	[field: Tooltip("How long after being hit does regeneration start")]
	[field: ShowIf("_toggleRegeneration")]
	[field: SerializeField]
	[field: MinValue(0)]
	[field: SuffixLabel("seconds")]
	[field: Indent]
	public float RegenerationDelay { get; private set; }

	[field: TabGroup("Details", "Invincibility")]
	[field: Tooltip("If true, the entity will be invincible for a short time after taking damage")]
	[field: SerializeField]
	[field: ToggleLeft]
	public bool ToggleInvincibilityFramesAfterHit { get; private set; }

	[field: TabGroup("Details", "Invincibility")]
	[field: Tooltip("If true, the entity will be invincible for a short time after spawning")]
	[field: SerializeField]
	[field: ShowIf("_toggleInvincibilityFramesAfterHit")]
	[field: Indent]
	public bool SpawnInvincibility { get; private set; }

	[field: TabGroup("Details", "Invincibility")]
	[field: Tooltip("How long the i-frames last after getting damaged")]
	[field: ShowIf("_toggleInvincibilityFramesAfterHit")]
	[field: SerializeField]
	[field: MinValue(0)]
	[field: SuffixLabel("seconds")]
	[field: Indent]
	public float InvincibilityTimeAfterDamage { get; private set; } = 1f;

	[field: TabGroup("Details", "Debug")]
	[field: Tooltip("When enabled, the entity cannot take damage")]
	[field: SerializeField]
	[field: ToggleLeft]
	public bool GodMode { get; private set; }
}
