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
	public float AirDashGravityMult = 0.1f;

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
	[Tooltip("How much velocity is cut when player shoot preps")]
	public Vector2 FireVelocityCutMult = new(0.1f, 0.1f);

	[FoldoutGroup("Shooting")]
	public float ShootingGravityMult = 0.1f;
}
