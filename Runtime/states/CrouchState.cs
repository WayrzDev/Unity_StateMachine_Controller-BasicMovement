using UnityEngine;

public class CrouchState : State
{
    private PlayerCharacter player;
    
    public override void Enter(PlayerCharacter charRef)
    {
        player = charRef;
        
        player.MoveSpeed = player.crouchSpeed;
        player.MoveAccel = player.crouchAccel;
        player.MoveDeccel = player.crouchDeccel;
        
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
        if (!player.IsGrounded)
        {
            Transition("InairState");
            return;
        }
        
        if (player.JumpBuffered)
        {
            player.JumpBuffered = false;
            if (player.CanStandUp())
            {
                Transition("JumpState");
            }
        }
    }
    
    void UpdateHeight()
    {
        player.UpdateHeight(player.crouchHeight);
    }
    
    void HandleInput()
    {
        if (player.GetJumpInput())
        {
            if (player.CanStandUp())
            {
                Transition("JumpState");
            }
            return;
        }
        
        if (player.continuousCrouch)
        {
            if (player.GetCrouchInput())
            {
                if (player.CanStandUp())
                {
                    player.WalkOrRun = "WalkState";
                    Transition("WalkState");
                }
            }
        }
        else
        {
            if (!Input.GetKey(player.crouchKey))
            {
                if (player.CanStandUp())
                {
                    player.WalkOrRun = "WalkState";
                    Transition("WalkState");
                }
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
        }
        else
        {
            Vector3 velocity = player.Velocity;
            velocity.x = Mathf.Lerp(velocity.x, 0f, player.MoveDeccel * Time.fixedDeltaTime);
            velocity.z = Mathf.Lerp(velocity.z, 0f, player.MoveDeccel * Time.fixedDeltaTime);
            player.SetVelocity(velocity);
        }
        
        player.DesiredMoveSpeed = player.Velocity.magnitude;
        
        if (player.DesiredMoveSpeed >= player.maxSpeed)
            player.DesiredMoveSpeed = player.maxSpeed;
    }
}
