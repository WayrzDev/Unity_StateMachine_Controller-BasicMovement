using UnityEngine;

public class WalkState : State
{
    private PlayerCharacter player;
    
    public override void Enter(PlayerCharacter charRef)
    {
        player = charRef;
        
        player.MoveSpeed = player.walkSpeed;
        player.MoveAccel = player.walkAccel;
        player.MoveDeccel = player.walkDeccel;
        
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
        // Melhor detecção para transição para InairState
        // Considera tanto se não está no chão quanto se está caindo significativamente
        if (!player.IsGrounded && player.Velocity.y < -0.5f)
        {
            Transition("InairState");
            return;
        }
        
        // Auto bunny hop apenas se estiver em terreno plano ou rampa suave
        if (player.autoBunnyHop && player.IsGrounded && player.InputDirection != Vector2.zero)
        {
            // Verificar se não está em uma rampa muito íngreme para bunny hop
            if (!player.IsOnSlope || Vector3.Angle(player.SlopeNormal, Vector3.up) < 30f)
            {
                Transition("JumpState");
                return;
            }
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
            player.WalkOrRun = "RunState";
            Transition("RunState");
        }
    }
    
    void Move()
    {
        if (player.MoveDirection != Vector3.zero && player.IsGrounded)
        {
            Vector3 velocity = player.Velocity;
            Vector3 targetMoveDirection = player.MoveDirection;
            
            // Se estiver em uma rampa, ajustar direção do movimento
            if (player.IsOnSlope)
            {
                // Projetar a direção de movimento na superfície da rampa
                targetMoveDirection = Vector3.ProjectOnPlane(player.MoveDirection, player.SlopeNormal).normalized;
            }
            
            // Aplicar o movimento
            velocity.x = Mathf.Lerp(velocity.x, targetMoveDirection.x * player.MoveSpeed, player.MoveAccel * Time.fixedDeltaTime);
            velocity.z = Mathf.Lerp(velocity.z, targetMoveDirection.z * player.MoveSpeed, player.MoveAccel * Time.fixedDeltaTime);
            player.SetVelocity(velocity);
            
            // Update desired move speed apenas com velocidade horizontal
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