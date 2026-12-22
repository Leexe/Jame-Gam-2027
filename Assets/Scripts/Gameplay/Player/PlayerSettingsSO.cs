using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSettingsSO", menuName = "Gameplay/PlayerSettings")]
public class PlayerSettingsSO : HealthSO
{
	[FoldoutGroup("Horizontal Movement")]
	public float BaseMoveSpeed = 5f;

	[FoldoutGroup("Horizontal Movement")]
	public float HorizontalAcceleration = 10f;

	[FoldoutGroup("Horizontal Movement")]
	public float HorizontalDeacceleration = 15f;

	[FoldoutGroup("Horizontal Movement")]
	public float StunHorDrag = 6f;

	[FoldoutGroup("Dashing")]
	public bool AllowAirDash;

	[FoldoutGroup("Dashing")]
	[ShowIf("AllowAirDash")]
	[Tooltip("Number of allowed air dashes before having to touch the ground again")]
	public int MaxAirDash = 1;

	[FoldoutGroup("Dashing")]
	[Tooltip("How much of base speed to amplify for ground dash")]
	public float DashPowerMult = 1.25f;

	[FoldoutGroup("Dashing")]
	[Tooltip("How much of base speed to amplify for air dash")]
	public float AirDashPowerMult = 1.25f;

	[FoldoutGroup("Dashing")]
	[Tooltip("What vertical velocity gets multiplied by when air dashing")]
	public float AirDashVertVelocityCut = 0.05f;

	[FoldoutGroup("Dashing")]
	public float DashBuffer = 0.1f;

	[FoldoutGroup("Dashing")]
	public float DashCooldown = 1f;

	[FoldoutGroup("Dashing")]
	[Tooltip("How long the dash last without any input")]
	public float DashActive = 0.25f;

	[FoldoutGroup("Dashing")]
	[Tooltip("How long before the dash can be interrupted with an opposite input")]
	public float DashStun = 0.2f;

	[FoldoutGroup("Jumping")]
	public int MaxAirJumps;

	[FoldoutGroup("Jumping")]
	public float JumpPower = 7f;

	[FoldoutGroup("Jumping")]
	public float AirJumpPowerMult = 1f;

	[FoldoutGroup("Jumping")]
	public float MaxFallSpeed = 15;

	[FoldoutGroup("Jumping")]
	public float CoyoteTime = 0.1f;

	[FoldoutGroup("Jumping")]
	[Tooltip("Time it takes before the next jump, should be longer than jump buffer")]
	public float JumpCooldown = 0.12f;

	[FoldoutGroup("Jumping")]
	[Tooltip("Time it takes to buffer a jump input")]
	public float JumpBuffer = 0.1f;

	[FoldoutGroup("Damage Stun & IFrames")]
	[Tooltip("Time of disabled inputs")]
	public float HitStunDuration = 0.4f;

	[FoldoutGroup("Gravity")]
	public float DefaultGravityScale = 1f;

	[FoldoutGroup("Gravity")]
	public float FallingGravityMult = 1.15f;

	[FoldoutGroup("Gravity")]
	public float JumpHangGravityMult = 0.8f;

	[FoldoutGroup("Gravity")]
	public float DashGravityMult = 0.1f;

	[FoldoutGroup("Gravity")]
	public float JumpHangInterval = 0.2f;

	[FoldoutGroup("Shooting")]
	public AttackSO AttackSO;

	[FoldoutGroup("Shooting")]
	[Tooltip("How fast player shoots per second")]
	[Min(0.01f)]
	public float FireRate = 1;

	[FoldoutGroup("Shooting")]
	[Tooltip("How long it takes before actually shooting")]
	public float FireDelay = 0.4f;

	[FoldoutGroup("Shooting")]
	[Tooltip("How long to buffer the shots")]
	public float FireBuffer = 0.12f;

	[FoldoutGroup("Shooting")]
	[Tooltip("Horizontal speed applied opposite the shot direction when firing")]
	public float FireKnockback = 8f;

	[FoldoutGroup("Shooting")]
	[Tooltip("Multiplies the player's X and Y velocity (relative to platform) when firing")]
	public Vector2 FireVelocityMult = Vector2.one;

	[FoldoutGroup("Shooting")]
	public float ShootingGravityMult = 0.1f;

	[FoldoutGroup("Time Freeze")]
	[Min(0)]
	public float TimeFadeInDuration = 0.1f;

	[FoldoutGroup("Time Freeze")]
	[Min(0)]
	public float TimeFadeOutDuration = 0.5f;

	[FoldoutGroup("Time Freeze")]
	[Tooltip("How long a player can time freeze at once")]
	public float TimeFreezeMaxDuration = 3f;

	[FoldoutGroup("Time Freeze")]
	[Tooltip("How much percent of meter is recharged every second")]
	[SuffixLabel("%")]
	[Range(0f, 100f)]
	public float TimeFreezeRechargeRate = 33f;

	[FoldoutGroup("Time Freeze")]
	[Tooltip("Delay after cancelling time freeze before build up")]
	[Min(0f)]
	public float TimeFreezeRechargeDelay = 0.3f;

	[FoldoutGroup("Time Freeze")]
	[Range(0f, 1f)]
	public float SlowestTimeScale = 0.1f;

	[FoldoutGroup("Time Freeze")]
	[Tooltip("How long after a cancellation before being able to time freeze again")]
	public float TimeFreezeCooldown = 0.8f;

	[FoldoutGroup("Time Freeze")]
	[Tooltip("How long after meter reaches zero before being able to time freeze again")]
	public float TimeFreezeBurnOutCooldown = 1.6f;
}
