using Tanks.Complete;
using UnityEngine;
using UnityEngine.InputSystem.Users;

public class TankMovementController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TankMovementView m_View;
    [SerializeField] private TankMovementModel m_Model;
    [SerializeField] private TankInputUser m_InputUser;
        
    [Header("Settings")]
    [SerializeField] private int m_PlayerNumber = 1;
    [SerializeField] private bool m_IsComputerControlled = false;
        
    private Rigidbody m_Rigidbody;
    private int m_ControlIndex = -1;
        
    // Public properties
    public Rigidbody Rigidbody => m_Rigidbody;
    public float Speed
    {
        get => m_Model != null ? m_Model.Speed : 0f;
        set { if (m_Model != null) m_Model.Speed = value; }
    }
        
    public float TurnSpeed
    {
        get => m_Model != null ? m_Model.TurnSpeed : 0f;
        set { if (m_Model != null) m_Model.TurnSpeed = value; }
    }
        
    public bool IsComputerControlled => m_IsComputerControlled;
    public int ControlIndex
    {
        get => m_ControlIndex;
        set => m_ControlIndex = value;
    }
        
    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
            
        // Auto-get references
        if (m_View == null)
            m_View = GetComponent<TankMovementView>();
            
        if (m_Model == null)
            m_Model = GetComponent<TankMovementModel>();
            
        if (m_InputUser == null)
        {
            m_InputUser = GetComponent<TankInputUser>();
            if (m_InputUser == null)
                m_InputUser = gameObject.AddComponent<TankInputUser>();
        }
            
        // Connect View events to Controller
        if (m_View != null)
        {
            m_View.OnMovementInputEvent = HandleMovementInput;
        }
    }
    
    private void OnEnable()
    {
        m_Rigidbody.isKinematic = false;
            
        if (m_Model != null)
        {
            m_Model.ResetMovement();
        }
            
        if (m_View != null)
        {
            m_View.EnableParticles();
        }
    }
    
    private void OnDisable()
    {
        m_Rigidbody.isKinematic = true;
            
        if (m_View != null)
        {
            m_View.DisableParticles();
        }
    }
    
    private void Start()
    {
        // Setup AI if computer controlled
        if (m_IsComputerControlled)
        {
            var ai = GetComponent<TankAI>();
            if (ai == null)
            {
                gameObject.AddComponent<TankAI>();
            }
        }
            
        // Setup control scheme
        if (m_ControlIndex == -1 && !m_IsComputerControlled)
        {
            m_ControlIndex = m_PlayerNumber;
        }
            
        var mobileControl = FindAnyObjectByType<MobileUIControl>();
            
        if (mobileControl != null && m_ControlIndex == 1)
        {
            m_InputUser.SetNewInputUser(InputUser.PerformPairingWithDevice(mobileControl.Device));
            m_InputUser.ActivateScheme("Gamepad");
        }
        else
        {
            m_InputUser.ActivateScheme(m_ControlIndex == 1 ? "KeyboardLeft" : "KeyboardRight");
        }
            
        // Initialize view input
        if (m_View != null)
        {
            m_View.InitializeInput(m_InputUser);
        }
    }
    
    private void Update()
    {
        // Only read input for player-controlled tanks
        if (!m_IsComputerControlled && m_View != null)
        {
            m_View.ReadPlayerInput();
        }
            
        // Update engine audio
        if (m_View != null && m_Model != null)
        {
            m_View.UpdateEngineAudio(m_Model.MovementInput, m_Model.TurnInput);
        }
    }
    
    private void FixedUpdate()
    {
        if (m_Model == null) return;
            
        bool useDirectControl = m_InputUser.InputUser.controlScheme.HasValue && 
                                (m_InputUser.InputUser.controlScheme.Value.name == "Gamepad" || m_Model.IsDirectControl);
            
        // Calculate direct control direction if needed
        m_Model.CalculateDirectControl(transform, useDirectControl);
            
        // Calculate and apply movement
        Vector3 velocity = m_Model.CalculateMovementVelocity(transform, useDirectControl);
        m_Rigidbody.linearVelocity = velocity;
            
        // Calculate and apply rotation
        Quaternion turnRotation = m_Model.CalculateTurnRotation(transform, useDirectControl);
        m_Rigidbody.MoveRotation(m_Rigidbody.rotation * turnRotation);
    }
    
    // Event Handlers
    private void HandleMovementInput(float movementInput, float turnInput)
    {
        if (m_Model != null)
        {
            m_Model.UpdateInput(movementInput, turnInput);
        }
    }
    
    // Public methods for external systems
    public void AddExplosionForce(float explosionForce, Vector3 explosionPosition, float explosionRadius, float upwardsModifier = 0f)
    {
        if (m_Model != null)
        {
            m_Model.AddExplosionForce(explosionForce, explosionPosition, explosionRadius, transform.position, upwardsModifier);
        }
    }
        
    // For AI to set input directly
    public void SetComputerInput(float movementInput, float turnInput)
    {
        if (m_Model != null)
        {
            m_Model.UpdateInput(movementInput, turnInput);
        }
    }
}
