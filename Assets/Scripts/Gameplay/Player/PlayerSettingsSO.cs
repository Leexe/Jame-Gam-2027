using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSettingsSO", menuName = "Gameplay/PlayerSettings")]
public class PlayerSettingsSO : HealthSO
{
	[Header("Horizontal Movement")]
	public float BaseMoveSpeed = 5f;
	public float HorizontalAcceleration = 10f;
	public float HorizontalDeacceleration = 15f;
	public float StunHorDrag = 6f;

	[Header("Dashing")]
	public bool AllowAirDash;

	[ShowIf("AllowAirDash")]
	[Tooltip("Number of allowed air dashes before having to touch the ground again")]
	public int MaxAirDash = 1;

	[Tooltip("How much of base speed to amplify for ground dash")]
	public float DashPowerMult = 1.25f;

	[Tooltip("How much of base speed to amplify for air dash")]
	public float AirDashPowerMult = 1.25f;

	[Tooltip("What vertical velocity gets multiplied by when air dashing")]
	public float AirDashVertVelocityCut = 0.05f;
	public float DashBuffer = 0.1f;
	public float DashCooldown = 1f;

	[Tooltip("How long the dash last without any input")]
	public float DashActive = 0.25f;

	[Tooltip("How long before the dash can be interrupted with an opposite input")]
	public float DashStun = 0.2f;

	[Header("Jumping")]
	public int MaxAirJumps;
	public float JumpPower = 7f;
	public float AirJumpPowerMult = 1f;
	public float MaxFallSpeed = 15;
	public float CoyoteTime = 0.1f;

	[Tooltip("Time it takes before the next jump, should be longer than jump buffer")]
	public float JumpCooldown = 0.12f;

	[Tooltip("Time it takes to buffer a jump input")]
	public float JumpBuffer = 0.1f;

	[Header("Damage Stun & IFrames")]
	[Tooltip("Time of disabled inputs")]
	public float HitStunDuration = 0.4f;

	[Header("Gravity")]
	public float DefaultGravityScale = 1f;
	public float FallingGravityMult = 1.15f;
	public float JumpHangGravityMult = 0.8f;
	public float AirDashGravityMult = 0.1f;
	public float JumpHangInterval = 0.2f;

	[Header("Shooting")]
	public AttackSO AttackSO;

	[Tooltip("How fast player shoots per second")]
	[Min(0.01f)]
	public float FireRate = 1;

	[Tooltip("How long it takes before actually shooting")]
	public float FireDelay = 0.4f;

	[Tooltip("How long to buffer the shots")]
	public float FireBuffer = 0.12f;

	[Tooltip("How much velocity is cut when player shoot preps")]
	public Vector2 FireVelocityCutMult = new(0.1f, 0.1f);
	public float ShootingGravityMult = 0.1f;
}
