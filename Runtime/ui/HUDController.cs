using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text currentStateText;
    public TMP_Text desiredMoveSpeedText;
    public TMP_Text velocityText;
    public TMP_Text jumpsRemainingText;
    public TMP_Text fpsText;
    
    private PlayerCharacter player;
    
    void Start()
    {
        player = FindObjectOfType<PlayerCharacter>();
    }
    
    void Update()
    {
        if (player != null)
        {
            UpdateUI();
        }
    }
    
    void UpdateUI()
    {
        if (currentStateText != null)
            currentStateText.text = "Current State: " + player.StateMachine.CurrentStateName;
            
        if (desiredMoveSpeedText != null)
            desiredMoveSpeedText.text = "Desired Move Speed: " + player.DesiredMoveSpeed.ToString("F2");
            
        if (velocityText != null)
            velocityText.text = "Velocity: " + player.Velocity.magnitude.ToString("F2");
            
        if (jumpsRemainingText != null)
            jumpsRemainingText.text = "Jumps Remaining: " + player.JumpsRemaining;
            
        if (fpsText != null)
            fpsText.text = "FPS: " + (1f / Time.unscaledDeltaTime).ToString("F0");
    }
}