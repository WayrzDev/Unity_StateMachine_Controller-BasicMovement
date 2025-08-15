using UnityEngine;

public class RunState : State
{
    private PlayerCharacter player;
    
    public override void Enter(PlayerCharacter charRef)
    {
        player = charRef;
        
        player.MoveSpeed = player.runSpeed;
        player.MoveAccel = player.runAccel;
        player.MoveDeccel = player.runDeccel;
        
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
        
        if (player.autoBunnyHop && player.IsGrounded && player.InputDirection != Vector2.zero)
        {
            Transition("JumpState");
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
        
        if (player.continuousRun)
        {
            if (player.GetRunInput())
            {
                player.WalkOrRun = "WalkState";
                Transition("WalkState");
            }
        }
        else
        {
            if (!Input.GetKey(player.runKey))
            {
                player.WalkOrRun = "WalkState";
                Transition("WalkState");
            }
        }
    }
    
    void Move()
    {
        if (player.MoveDirection != Vector3.zero && player.IsGrounded)
        {
            Vector3 velocity = player.Velocity;
            velocity.x = Mathf.Lerp(velocity.x, player.MoveDirection.x * player.MoveSpeed, player.MoveAccel * Time.fixedDeltaTime);
            velocity.z = Mathf.Lerp(velocity.z, player.MoveDirection.z * player.MoveSpeed, player.MoveAccel * Time.fixedDeltaTime);
            player.SetVelocity(velocity);
            
            player.DesiredMoveSpeed = new Vector2(velocity.x, velocity.z).magnitude;
        }
        else
        {
            Transition("IdleState");
        }
        
        if (player.DesiredMoveSpeed >= player.maxSpeed)
            player.DesiredMoveSpeed = player.maxSpeed;
    }
}