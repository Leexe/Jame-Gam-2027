using System.Diagnostics.CodeAnalysis;
using FMODUnity;
using Sirenix.OdinInspector;
using UnityEngine;

[SuppressMessage("ReSharper", "InconsistentNaming")]
[SuppressMessage("ReSharper", "Odin.OdinUnknownGroupingPath")]
public class FMODEvents : MonoSingleton<FMODEvents>
{
	#region Music

	[field: SerializeField]
	[field: FoldoutGroup("Music", true)]
	public EventReference MainMenu_Bgm { get; private set; }

	[field: SerializeField]
	[field: FoldoutGroup("Music", true)]
	public EventReference Level_Bgm { get; private set; }

	[field: SerializeField]
	[field: FoldoutGroup("Music", true)]
	public EventReference Boss_Bgm { get; private set; }

	#endregion

	#region Ambience

	// [field: SerializeField]
	// [field: FoldoutGroup("Ambience", expanded: true)]
	// public EventReference Ambience_Amb { get; private set; }

	#endregion

	#region SFX

	[field: Header("Player")]
	[field: SerializeField]
	public EventReference Dash_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference Gunshot_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference Jump_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference Land_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference PlayerDeath_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference LowTime_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference Timeresume_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference Timestop_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference Respawn_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference EndingJingle_Sfx { get; private set; }

	[field: Header("Enemy")]
	[field: SerializeField]
	public EventReference EnemyHurt_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference EnemyDeath_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference FirePillar_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference Icicles_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference FireEnemyPreFire_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference BossDeath_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference Fireball_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference PlatformFadeIn_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference SecondPhase_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference Teleport_Sfx { get; private set; }

	[field: Header("UI")]
	[field: SerializeField]
	public EventReference Click_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference Pause_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference StartGame_Sfx { get; private set; }

	#endregion

	#region Looping SFX

	// [field: SerializeField]
	// [field: FoldoutGroup("Loop SFX", true)]
	// public EventReference Lose_LoopSFX { get; private set; }

	#endregion
}
