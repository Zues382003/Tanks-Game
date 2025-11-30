using Tanks.Complete;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class TankMovementView : MonoBehaviour
{
    [Header("Audio References")]
    [SerializeField] private AudioSource m_MovementAudio;
    [SerializeField] private AudioClip m_EngineIdling;
    [SerializeField] private AudioClip m_EngineDriving;
    [SerializeField] private float m_PitchRange = 0.2f;
        
    [Header("Events to Controller")]
    public UnityAction<float, float> OnMovementInputEvent; // movementInput, turnInput
        
    private float m_OriginalPitch;
    private ParticleSystem[] m_ParticleSystems;
    private InputAction m_MoveAction;
    private InputAction m_TurnAction;
        
    private void Awake()
    {
        m_ParticleSystems = GetComponentsInChildren<ParticleSystem>();
            
        if (m_MovementAudio != null)
        {
            m_OriginalPitch = m_MovementAudio.pitch;
        }
    }
    
    
    // Initialize input actions
    public void InitializeInput(TankInputUser inputUser)
    {
        if (inputUser != null)
        {
            m_MoveAction = inputUser.ActionAsset.FindAction("Vertical");
            m_TurnAction = inputUser.ActionAsset.FindAction("Horizontal");
                
            m_MoveAction?.Enable();
            m_TurnAction?.Enable();
        }
    }
    
    // Enable particle systems
    public void EnableParticles()
    {
        foreach (var ps in m_ParticleSystems)
        {
            ps.Play();
        }
    }
        
    // Disable particle systems
    public void DisableParticles()
    {
        foreach (var ps in m_ParticleSystems)
        {
            ps.Stop();
        }
    }
    
    // Read input from player (called from Controller)
    public void ReadPlayerInput()
    {
        if (m_MoveAction != null && m_TurnAction != null)
        {
            float moveInput = m_MoveAction.ReadValue<float>();
            float turnInput = m_TurnAction.ReadValue<float>();
                
            OnMovementInputEvent?.Invoke(moveInput, turnInput);
        }
    }
        
    // Update engine audio based on movement
    public void UpdateEngineAudio(float movementInput, float turnInput)
    {
        if (m_MovementAudio == null) return;
            
        // If stationary
        if (Mathf.Abs(movementInput) < 0.1f && Mathf.Abs(turnInput) < 0.1f)
        {
            if (m_MovementAudio.clip == m_EngineDriving)
            {
                m_MovementAudio.clip = m_EngineIdling;
                m_MovementAudio.pitch = Random.Range(m_OriginalPitch - m_PitchRange, m_OriginalPitch + m_PitchRange);
                m_MovementAudio.Play();
            }
        }
        else
        {
            if (m_MovementAudio.clip == m_EngineIdling)
            {
                m_MovementAudio.clip = m_EngineDriving;
                m_MovementAudio.pitch = Random.Range(m_OriginalPitch - m_PitchRange, m_OriginalPitch + m_PitchRange);
                m_MovementAudio.Play();
            }
        }
    }
}
