using UnityEngine;

public class IdleState : State
{
    private PlayerCharacter player;
    
    public override void Enter(PlayerCharacter charRef)
    {
        player = charRef;
        
        // Set movement parameters
        player.MoveSpeed = player.walkSpeed;
        player.MoveAccel = player.walkAccel;
        player.MoveDeccel = player.walkDeccel;
        
        // Reset jump values if on ground
        if (player.IsGrounded)
        {
            player.JumpCooldownTimer = 0f;
            player.JumpsRemaining = player.nbJumpsInAirAllowed;
        }
    }
    
    public override void PhysicsUpdate()
    {
        CheckGroundState();
        UpdateHeight();
        player.ApplyGravity();
        HandleInput();
        Move();
    }
    
    void CheckGroundState()
    {
        // Only transition to InairState if we're clearly falling
        if (!player.IsGrounded && player.Velocity.y < -0.1f)
        {
            Transition("InairState");
            return;
        }
        
        if (player.JumpBuffered && player.IsGrounded)
        {
            player.JumpBuffered = false;
            Transition("JumpState");
        }
    }
    
    void UpdateHeight()
    {
        player.UpdateHeight(player.baseHeight);
    }
    
    void HandleInput()
    {
        if (player.GetJumpInput())
        {
            Transition("JumpState");
            return;
        }
        
        if (player.GetCrouchInput())
        {
            Transition("CrouchState");
            return;
        }
        
        if (player.GetRunInput())
        {
            player.WalkOrRun = player.WalkOrRun == "WalkState" ? "RunState" : "WalkState";
        }
    }
    
    void Move()
    {
        if (player.MoveDirection != Vector3.zero && player.IsGrounded)
        {
            Transition(player.WalkOrRun);
        }
        else
        {
            // Apply deceleration apenas para X e Z
            Vector3 velocity = player.Velocity;
            velocity.x = Mathf.Lerp(velocity.x, 0f, player.MoveDeccel * Time.fixedDeltaTime);
            velocity.z = Mathf.Lerp(velocity.z, 0f, player.MoveDeccel * Time.fixedDeltaTime);
            player.SetVelocity(velocity);
            
            // Update desired move speed apenas se no chão
            if (player.IsGrounded)
            {
                player.DesiredMoveSpeed = new Vector2(velocity.x, velocity.z).magnitude;
            }
        }
        
        if (player.DesiredMoveSpeed >= player.maxSpeed)
            player.DesiredMoveSpeed = player.maxSpeed;
    }
}