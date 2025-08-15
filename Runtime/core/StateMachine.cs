using UnityEngine;
using System.Collections.Generic;

public class StateMachine : MonoBehaviour
{
    [SerializeField] private State initialState;
    
    private State currentState;
    public string CurrentStateName { get; private set; }
    private Dictionary<string, State> states = new Dictionary<string, State>();
    
    private PlayerCharacter charRef;
    
    void Start()
    {
        charRef = GetComponent<PlayerCharacter>();
        
        // Get all state children
        State[] stateChildren = GetComponentsInChildren<State>();
        foreach (State state in stateChildren)
        {
            states[state.GetType().Name.ToLower()] = state;
            state.OnTransitioned += OnStateTransition;
        }
        
        // Initialize with initial state
        if (initialState != null)
        {
            initialState.Enter(charRef);
            currentState = initialState;
            CurrentStateName = currentState.GetType().Name.Replace("State", "");
        }
    }
    
    void Update()
    {
        currentState?.Update();
    }
    
    void FixedUpdate()
    {
        currentState?.PhysicsUpdate();
    }
    
    void OnStateTransition(State state, string newStateName)
    {
        if (state != currentState) return;
        
        string stateKey = newStateName.ToLower().Replace("state", "") + "state";
        if (!states.ContainsKey(stateKey)) return;
        
        State newState = states[stateKey];
        
        // Exit current state
        currentState?.Exit();
        
        // Enter new state
        newState.Enter(charRef);
        
        currentState = newState;
        CurrentStateName = newState.GetType().Name.Replace("State", "");
    }
}
