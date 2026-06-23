using UnityEngine;

[RequireComponent(typeof(PlayerWeapons))]
[RequireComponent(typeof(PlayerInputData))]
[RequireComponent(typeof(PlayerActionController))]
public class PlayerStateController : AbstractStateController
{
    //Config Parameters:

    // Cached References:
    [SerializeField] public PlayerCharacterData playerCharacterData;

    [HideInInspector] public PlayerWeapons weapons;
    [HideInInspector] public PlayerActionController actionController;
    [HideInInspector] public PlayerInputData playerInputData;

    // State Parameters and Objects:

    #region Player States:
    #region Movement States:
    [HideInInspector] public PlayerStandingState standingState; // Standing
    [HideInInspector] public PlayerCombatIdleState combatIdleState; // Standing
    [HideInInspector] public PlayerMovingState movingState; // Moving
    [HideInInspector] public PlayerJumpingState jumpingState; // Jumping, Rising
    [HideInInspector] public PlayerFallingState fallingState; // Falling
    [HideInInspector] public PlayerCrouchingState crouchingState;
    [HideInInspector] public PlayerDashingState dashingState;
    [HideInInspector] public PlayerSprintingState sprintingState;
    [HideInInspector] public PlayerSprintRecoveryState sprintRecoveryState;
    [HideInInspector] public PlayerSlidingState slidingState;
    [HideInInspector] public PlayerSlidingJumpState slidingJumpState;
    [HideInInspector] public PlayerStandingGuardState standingGuardState;
    [HideInInspector] public PlayerCrouchingGuardState crouchingGuardState;
    [HideInInspector] public PlayerWalkingState walkingState;
    #endregion // Movement States
    #region Action States:
    [HideInInspector] public PlayerInitActionState initActionState;
    #region Combat:
    [HideInInspector] public PlayerCombos playerUnarmedCombos;
    #region Unarmed States:
    [HideInInspector] public LowKickState lowKickState;
    [HideInInspector] public SnapKickState snapKickState;
    [HideInInspector] public VerticalKickState verticalKickState;
    [HideInInspector] public ThrustKickState thrustKickState;
    [HideInInspector] public HookKickState hookKickState;
    [HideInInspector] public AirDragonPunchState airDragonPunchState;
    [HideInInspector] public GroundDragonPunchState groundDragonPunchState;
    [HideInInspector] public FeintRollState feintRollState;
    [HideInInspector] public AirAxeKickState airAxeKickState;
    [HideInInspector] public RollingAxeKickState rollingAxeKickState;
    #endregion // Unarmed States
    #endregion // Combat States
    #endregion // Action States
    #region Reaction States:
    [HideInInspector] public PlayerBurstState burstState;
    [HideInInspector] public PlayerHitHighState hitHighState;
    [HideInInspector] public PlayerHitMedState hitMedState;
    [HideInInspector] public PlayerHitLowState hitLowState;
    [HideInInspector] public PlayerHitAirState hitAirState;
    [HideInInspector] public PlayerRecoveryState recoveryState;
    [HideInInspector] public PlayerKnockbackState knockbackState;
    [HideInInspector] public PlayerKnockdownState knockdownState;
    [HideInInspector] public PlayerDeathState deathState;
    #endregion // Reaction States
    #endregion // Player States

    // Player Flags:
    [HideInInspector] public bool canAirDash = true; // enables air dashing
    [HideInInspector] public double jumpBufferTimer = 0d;
    [HideInInspector] public bool jumpInputBuffer = false; // jump input buffer was initiated
    [HideInInspector] public bool isInCombat = false;
    [HideInInspector] public double combatTimer = 0d;
    
    [HideInInspector] public bool canSwitchWeapon = true;
    [HideInInspector] public double switchWeaponTimer = 0d;

    [HideInInspector] public bool isChargedCrouching = false; // used to determine if the player has held a crouching charge
    [HideInInspector] public double crouchingChargeTimer = 0d;
    [HideInInspector] public bool isChargedStanding = false;
    [HideInInspector] public double standingChargeTimer = 0d;
    [HideInInspector] public bool isChargedCrouchingGuard = false;
    [HideInInspector] public double crouchingGuardChargeTimer = 0d;
    [HideInInspector] public bool isChargedStandingGuard = false;
    [HideInInspector] public double standingGuardChargeTimer = 0d;


    // Unity Events:
    protected override void Awake()
    {
        // Anything needed to be passed into the States need to be done BEFORE base.Awake()
        actionController = GetComponent<PlayerActionController>(); 
        playerInputData = GetComponent<PlayerInputData>();
        weapons = GetComponent<PlayerWeapons>();
        
        base.Awake();
        
        // Anything that is NOT used by States can be done after
        
    }
    protected override void Start()
    {
        base.Start();
        
        canAirDash = true;

        jumpBufferTimer = 0d;
        jumpInputBuffer = false;
        combatTimer = 0d;
        isInCombat = false;
        
        isChargedCrouching = false;
        crouchingChargeTimer = 0d;
        isChargedStanding = false;
        standingChargeTimer = 0d;
        isChargedCrouchingGuard = false;
        crouchingGuardChargeTimer = 0d;
        isChargedStandingGuard = false;
        standingGuardChargeTimer = 0d;

        canSwitchWeapon = true;
        switchWeaponTimer = 0d;

        // DEBUG
        playerCharacterData.SetPrimaryWeapon(WeaponType.UNARMED);
        playerUnarmedCombos.PrintTrees(Debug.Log);






        // END DEBUG

        weapons.SetPrimaryWeaponSprite(playerCharacterData.GetPrimaryWeapon());
        weapons.SetSecondaryWeaponSprite(playerCharacterData.GetSecondaryWeapon());
    }
    private void OnEnable()
    {

    }
    protected override void Update()
    {
        base.Update();
        jumpBufferTimer += Time.deltaTime; // increment timer
        if (jumpBufferTimer > GameConstants.JUMP_BUFFER)
        {
            jumpInputBuffer = false; // if buffer timer passed, disable jump
        }

        combatTimer += Time.deltaTime;
        if (combatTimer > GameConstants.COMBAT_COOLDOWN)
        {
            isInCombat = false;
        }

        crouchingChargeTimer += Time.deltaTime;
        if (crouchingChargeTimer > GameConstants.STATE_CHARGE_DOWN_TIME)
        {
            isChargedCrouching = false;
        }
        standingChargeTimer += Time.deltaTime;
        if (standingChargeTimer > GameConstants.STATE_CHARGE_DOWN_TIME)
        {
            isChargedStanding = false;
        }
        crouchingGuardChargeTimer += Time.deltaTime;
        if (crouchingGuardChargeTimer > GameConstants.STATE_CHARGE_DOWN_TIME)
        {
            isChargedCrouchingGuard = false;
        }
        standingGuardChargeTimer += Time.deltaTime;
        if (standingGuardChargeTimer > GameConstants.STATE_CHARGE_DOWN_TIME)
        {
            isChargedStandingGuard = false;
        }

        switchWeaponTimer += Time.deltaTime;
        if (switchWeaponTimer > GameConstants.WEAPON_SWITCH_COOLDOWN_TIME)
        {
            canSwitchWeapon = true;
        }

        PollSwitchWeapon();
    }
    protected override void FixedUpdate()
    {
        base.FixedUpdate();

        if (stateMachine.PeekCurrentState() != dashingState && !canAirDash && !movementController.IsAirborne())
        {
            canAirDash = true;
        }
    }

    private void OnDisable()
    {

    }

    // Class Functions:
    protected override void InitializeCombos()
    {
        playerUnarmedCombos = new PlayerCombos();


    }
    protected override void InitializeStates()
    {
        #region Create States:
            #region Movement States:
                standingState = new PlayerStandingState(this, stateMachine);
                combatIdleState = new PlayerCombatIdleState(this, stateMachine);
                movingState = new PlayerMovingState(this, stateMachine);
                jumpingState = new PlayerJumpingState(this, stateMachine);
                fallingState = new PlayerFallingState(this, stateMachine);
                crouchingState = new PlayerCrouchingState(this, stateMachine);
                dashingState = new PlayerDashingState(this, stateMachine);
                sprintingState = new PlayerSprintingState(this, stateMachine);
                sprintRecoveryState = new PlayerSprintRecoveryState(this, stateMachine);
                slidingState = new PlayerSlidingState(this, stateMachine);
                slidingJumpState = new PlayerSlidingJumpState(this, stateMachine);
                standingGuardState = new PlayerStandingGuardState(this, stateMachine);
                walkingState = new PlayerWalkingState(this, stateMachine);
                crouchingGuardState = new PlayerCrouchingGuardState(this, stateMachine);
            #endregion // Movement States
            #region Action States:
                initActionState = new PlayerInitActionState(this, stateMachine);
                #region Unarmed States:
                    feintRollState = new FeintRollState(this, stateMachine);
                #endregion // Unarmed States
            #endregion // Action States
            #region Reaction States:
        //burstState = new PlayerBurstState(this, stateMachine);
        //hitHighState = new PlayerHitHighState(this, stateMachine);
        //hitMedState = new PlayerHitMedState(this, stateMachine);
        //hitLowState = new PlayerHitLowState(this, stateMachine);
        //hitAirState = new PlayerHitAirState(this, stateMachine);
        //recoveryState = new PlayerRecoveryState(this, stateMachine);
        //knockbackState = new PlayerKnockbackState(this, stateMachine);
        //knockdownState = new PlayerKnockdownState(this, stateMachine);
        //deathState = new PlayerDeathState(this, stateMachine);
        #endregion // Reaction States
        #endregion // Create States

        // Initialize the starting states
        startState = standingState;
    }
    public void HandleAirborneMoveInput(float speed)
    {
        // Since we clean SOCD in input controller only 1 input (right/left) can be pressed at once
        if (playerInputData.pressedInputs[1] == true) // right
        {
            BasicMovement.Move(movementController, speed, false);
        }
        else if (playerInputData.pressedInputs[2] == true) // left
        {
            BasicMovement.Move(movementController, -speed, false);
        }
        else // right and left both unpressed
        {
            BasicMovement.StopHorizontal(movementController);
        }
    }
    // return true if sliding and false otherwise
    public bool HandleSlideCheck()
    {
        if (AdvancedMovement.CheckSlide(movementController)) // if wall in front of player
        {
            return SlideCheckRoutine();
        }
        else //Nothing in front
        {
            return false;
        }
    }

    // Assuming there is a wall in front of player and sliding is valid,
    // return true if the player is holding the correct input to initiate a slide
    // otherwise, return false.
    private bool SlideCheckRoutine()
    {
        // If facing right and NOT pressing right button
        if (movementController.IsFacingRight() && !playerInputData.pressedInputs[1])
        {
            return false;
        }
        // Else if facing left and NOT pressing left button
        else if (!movementController.IsFacingRight() && !playerInputData.pressedInputs[2])
        {
            return false;
        }
        return true;
    }

    private void PollSwitchWeapon()
    {
        if (playerInputData.inputTokens[11])
        {
            playerInputData.EatInputToken(11);
            if (canSwitchWeapon)
            {
                playerCharacterData.SwapWeapons();
                weapons.UpdateWeaponSprite();
                canSwitchWeapon = false;
                switchWeaponTimer = 0d;
            }
        }
    }
}
