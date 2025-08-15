using UnityEngine;

public abstract class State : MonoBehaviour
{
    public System.Action<State, string> OnTransitioned;
    
    public abstract void Enter(PlayerCharacter charRef);
    public virtual void Exit() { }
    public virtual void Update() { }
    public virtual void PhysicsUpdate() { }
    
    protected void Transition(string newStateName)
    {
        OnTransitioned?.Invoke(this, newStateName);
    }
}