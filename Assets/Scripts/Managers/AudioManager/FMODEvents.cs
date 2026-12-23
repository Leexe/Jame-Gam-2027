using System.Diagnostics.CodeAnalysis;
using FMODUnity;
using Sirenix.OdinInspector;
using UnityEngine;

[SuppressMessage("ReSharper", "InconsistentNaming")]
[SuppressMessage("ReSharper", "Odin.OdinUnknownGroupingPath")]
public class FMODEvents : MonoSingleton<FMODEvents>
{
	#region Music

	// [field: SerializeField]
	// [field: FoldoutGroup("Music", true)]
	// public EventReference FightingGame_Bgm { get; private set; }

	#endregion

	#region Ambience

	// [field: SerializeField]
	// [field: FoldoutGroup("Ambience", expanded: true)]
	// public EventReference Ambience_Amb { get; private set; }

	#endregion

	#region SFX

	[field: SerializeField]
	public EventReference Dash_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference Gunshot_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference Jump_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference Prefire_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference LowTime_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference Timeresume_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference Timestop_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference EnemyHurt_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference EnemyDeath_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference FirePillar_Sfx { get; private set; }

	[field: SerializeField]
	public EventReference FireEnemyPreFire_Sfx { get; private set; }

	#endregion

	#region Looping SFX

	// [field: SerializeField]
	// [field: FoldoutGroup("Loop SFX", true)]
	// public EventReference Lose_LoopSFX { get; private set; }

	#endregion
}
