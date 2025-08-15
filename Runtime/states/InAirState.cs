using UnityEngine;

public class InairState : State
{
    private PlayerCharacter player;
    
    public override void Enter(PlayerCharacter charRef)
    {
        player = charRef;
    }
    
    public override void PhysicsUpdate()
    {
        UpdateHeight();
        UpdateTimers();
        player.ApplyGravity();
        HandleInput();
        CheckGroundState();
        Move();
    }
    
    void UpdateHeight()
    {
        player.UpdateHeight(player.baseHeight);
    }
    
    void UpdateTimers()
    {
        if (!player.IsGrounded)
        {
            if (player.JumpCooldownTimer > 0f)
                player.JumpCooldownTimer -= Time.fixedDeltaTime;
            if (player.CoyoteJumpTimer > 0f)
                player.CoyoteJumpTimer -= Time.fixedDeltaTime;
        }
    }
    
    void HandleInput()
    {
        if (player.GetJumpInput())
        {
            // Check for coyote jump
            if (player.CoyoteJumpTimer > 0f)
            {
                player.CoyoteJumpActive = true;
                Transition("JumpState");
                return;
            }
            
            // Try regular jump or buffer it
            if (player.JumpsRemaining > 0)
            {
                Transition("JumpState");
            }
            else
            {
                // Buffer jump if close to ground
                player.JumpBuffered = true;
            }
        }
    }
    
    void CheckGroundState()
    {
        // Only transition to ground states if we're actually grounded AND not moving upward
        if (player.IsGrounded && player.Velocity.y <= 0.1f)
        {
            if (player.JumpBuffered)
            {
                player.JumpBuffered = false;
                Transition("JumpState");
            }
            else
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
            }
            else
            {
                // Manter desired move speed baseada apenas na velocidade horizontal
                Vector2 horizontalVelocity = new Vector2(player.Velocity.x, player.Velocity.z);
                player.DesiredMoveSpeed = horizontalVelocity.magnitude;
            }
        }
        
        if (player.DesiredMoveSpeed >= player.maxSpeed)
            player.DesiredMoveSpeed = player.maxSpeed;
    }
}