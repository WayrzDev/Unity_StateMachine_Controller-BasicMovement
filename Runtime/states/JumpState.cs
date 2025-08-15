using UnityEngine;

public class JumpState : State
{
    private PlayerCharacter player;
    
    public override void Enter(PlayerCharacter charRef)
    {
        player = charRef;
        
        player.JumpCooldownTimer = player.jumpCooldownRef;
        Jump();
    }
    
    public override void PhysicsUpdate()
    {
        UpdateHeight();
        player.ApplyGravity();
        HandleInput();
        CheckGroundState();
        Move();
    }
    
    void UpdateHeight()
    {
        player.UpdateHeight(player.baseHeight);
    }
    
    void HandleInput()
    {
        if (player.GetJumpInput())
        {
            Jump();
        }
    }
    
    void CheckGroundState()
    {
        if (!player.IsGrounded && player.Velocity.y < 0f)
        {
            Transition("InairState");
            return;
        }
        
        if (player.IsGrounded)
        {
            if (player.MoveDirection != Vector3.zero)
            {
                Transition(player.WalkOrRun);
            }
            else
            {
                Transition("IdleState");
            }
        }
    }
    
    void Move()
    {
        if (!player.IsGrounded)
        {
            if (player.MoveDirection != Vector3.zero)
            {
                if (player.DesiredMoveSpeed < player.maxSpeed)
                {
                    player.DesiredMoveSpeed += player.bunnyHopSpeedIncrement * Time.fixedDeltaTime;
                }
                
                float controlledDesiredMoveSpeed = player.desiredMoveSpeedCurve.Evaluate(player.DesiredMoveSpeed);
                float controlledInAirMoveSpeed = player.inAirMoveSpeedCurve.Evaluate(player.DesiredMoveSpeed) * player.inAirInputMultiplier;
                
                Vector3 velocity = player.Velocity;
                velocity.x = Mathf.Lerp(velocity.x, player.MoveDirection.x * controlledDesiredMoveSpeed, controlledInAirMoveSpeed * Time.fixedDeltaTime);
                velocity.z = Mathf.Lerp(velocity.z, player.MoveDirection.z * controlledDesiredMoveSpeed, controlledInAirMoveSpeed * Time.fixedDeltaTime);
                player.SetVelocity(velocity);
                
                // Limit velocity if exceeds max speed
                if (player.Velocity.magnitude > player.maxSpeed)
                {
                    Vector3 limitedVelocity = player.Velocity.normalized * player.maxSpeed;
                    limitedVelocity.y = player.Velocity.y; // Keep Y velocity for jumping
                    player.SetVelocity(limitedVelocity);
                }
            }
            else
            {
                player.DesiredMoveSpeed = player.Velocity.magnitude;
            }
        }
        
        if (player.DesiredMoveSpeed >= player.maxSpeed)
            player.DesiredMoveSpeed = player.maxSpeed;
    }
    
    void Jump()
    {
        bool canJump = false;
        
        // In air jump
        if (!player.IsGrounded)
        {
            if (!player.CoyoteJumpActive && player.JumpsRemaining > 0)
            {
                player.JumpsRemaining--;
                player.JumpCooldownTimer = player.jumpCooldownRef;
                canJump = true;
            }
            else if (player.CoyoteJumpActive)
            {
                player.JumpCooldownTimer = player.jumpCooldownRef;
                player.CoyoteJumpTimer = 0f;
                player.CoyoteJumpActive = false;
                canJump = true;
            }
        }
        
        // On floor jump
        if (player.IsGrounded)
        {
            player.JumpCooldownTimer = player.jumpCooldownRef;
            canJump = true;
        }
        
        // Jump buffering
        if (player.JumpBuffered)
        {
            player.JumpBuffered = false;
            player.JumpsRemaining = player.nbJumpsInAirAllowed;
        }
        
        // Apply jump
        if (canJump)
        {
            Vector3 velocity = player.Velocity;
            velocity.y = player.JumpVelocity;
            player.SetVelocity(velocity);
        }
    }
}
