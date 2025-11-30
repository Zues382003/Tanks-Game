using UnityEngine;
using UnityEngine.Events;

public class TankMovementModel
{
    [Header("Movement Settings")]
    [SerializeField] private float m_Speed = 12f;
    [SerializeField] private float m_TurnSpeed = 180f;
    [SerializeField] private bool m_IsDirectControl = false;
        
    [Header("Events to Controller")]
    public UnityAction OnMovementCalculatedEvent; // velocity, rotation
        
    // Private data
    private float m_MovementInputValue;
    private float m_TurnInputValue;
    private Vector3 m_RequestedDirection;
    private Vector3 m_ExplosionForceValue;
        
    // Public properties
    public float Speed
    {
        get => m_Speed;
        set => m_Speed = value;
    }
        
    public float TurnSpeed
    {
        get => m_TurnSpeed;
        set => m_TurnSpeed = value;
    }
        
    public bool IsDirectControl
    {
        get => m_IsDirectControl;
        set => m_IsDirectControl = value;
    }
        
    public float MovementInput => m_MovementInputValue;
    public float TurnInput => m_TurnInputValue;
    
    public void UpdateInput(float movementInput, float turnInput)
    {
        m_MovementInputValue = movementInput;
        m_TurnInputValue = turnInput;
    }
    
    // Calculate movement for direct control (gamepad)
    public void CalculateDirectControl(Transform tankTransform, bool useDirectControl)
    {
        if (!useDirectControl) return;
            
        var camForward = Camera.main.transform.forward;
        camForward.y = 0;
            
        if (camForward.sqrMagnitude < 0.0001f)
        {
            camForward = Camera.main.transform.up;
            camForward.y = 0;
        }
            
        camForward.Normalize();
        var camRight = Vector3.Cross(Vector3.up, camForward);
            
        m_RequestedDirection = (camForward * m_MovementInputValue + camRight * m_TurnInputValue);
        m_RequestedDirection.Normalize();
    }
        
    // Calculate movement velocity
    public Vector3 CalculateMovementVelocity(Transform tankTransform, bool useDirectControl)
    {
        float speedInput = 0.0f;
            
        if (useDirectControl)
        {
            speedInput = m_RequestedDirection.magnitude;
            speedInput *= 1.0f - Mathf.Clamp01((Vector3.Angle(m_RequestedDirection, tankTransform.forward) - 90) / 90.0f);
        }
        else
        {
            speedInput = m_MovementInputValue;
        }
            
        Vector3 movement = tankTransform.forward * speedInput * m_Speed;
            
        // Apply explosion force if any
        Vector3 velocity = movement + m_ExplosionForceValue;
        m_ExplosionForceValue = Vector3.Lerp(m_ExplosionForceValue, Vector3.zero, Time.deltaTime * 3f);
            
        return velocity;
    }
        
    // Calculate turn rotation
    public Quaternion CalculateTurnRotation(Transform tankTransform, bool useDirectControl)
    {
        if (useDirectControl)
        {
            float angleTowardTarget = Vector3.SignedAngle(m_RequestedDirection, tankTransform.forward, tankTransform.up);
            var rotatingAngle = Mathf.Sign(angleTowardTarget) * Mathf.Min(Mathf.Abs(angleTowardTarget), m_TurnSpeed * Time.deltaTime);
            return Quaternion.AngleAxis(-rotatingAngle, Vector3.up);
        }
        else
        {
            float turn = m_TurnInputValue * m_TurnSpeed * Time.deltaTime;
            return Quaternion.Euler(0f, turn, 0f);
        }
    }
        

    // Add explosion force to the tank
    public void AddExplosionForce(float explosionForce, Vector3 explosionPosition, float explosionRadius, Vector3 tankPosition, float upwardsModifier = 0f)
    {
        Vector3 explosionDir = tankPosition - explosionPosition;
        float explosionDistance = explosionDir.magnitude;
            
        if (upwardsModifier != 0)
        {
            explosionDir.y += upwardsModifier;
            explosionDir.Normalize();
        }
        else
        {
            explosionDir = explosionDir.normalized;
        }
            
        float attenuation = 1f - Mathf.Clamp01(explosionDistance / explosionRadius);
        Vector3 velocityChange = explosionDir * (explosionForce * attenuation);
            
        m_ExplosionForceValue = velocityChange;
    }
        
    // Reset movement data
    public void ResetMovement()
    {
        m_MovementInputValue = 0f;
        m_TurnInputValue = 0f;
        m_ExplosionForceValue = Vector3.zero;
    }
}
