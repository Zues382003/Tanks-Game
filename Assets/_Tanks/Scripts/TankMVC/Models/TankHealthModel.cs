using UnityEngine;
using UnityEngine.Events;

public class TankHealthModel
{
    [Header("Health Settings")]
    private float m_StartingHealth = 100f;
        
    [Header("Events to Controller")]
    public UnityAction<float,float> OnHealthChangedEvent; // currentHealth, maxHealth
    public UnityAction OnDeathEvent;
        
    // Private data
    private float m_CurrentHealth;
    private bool m_Dead;
    private bool m_HasShield;
    private float m_ShieldValue;
    private bool m_IsInvincible;
        
    // Public properties
    public float CurrentHealth => m_CurrentHealth;
    public float MaxHealth => m_StartingHealth;
    public bool IsDead => m_Dead;
    public bool HasShield => m_HasShield;
    public bool IsInvincible => m_IsInvincible;
        
    // Reset health to starting values
    public void ResetHealth()
    {
        m_CurrentHealth = m_StartingHealth;
        m_Dead = false;
        m_HasShield = false;
        m_ShieldValue = 0;
        m_IsInvincible = false;
            
        OnHealthChangedEvent?.Invoke(m_CurrentHealth, m_StartingHealth);
    }
    
    // </summary>
    public void TakeDamage(float amount)
    {
        // Check if the tank is not invincible
        if (!m_IsInvincible)
        {
            // Reduce current health by the amount of damage done
            m_CurrentHealth -= amount * (1 - m_ShieldValue);
                
            // Trigger health changed event
            OnHealthChangedEvent?.Invoke(m_CurrentHealth, m_StartingHealth);
                
            // If the current health is at or below zero and it has not yet been registered
            if (m_CurrentHealth <= 0f && !m_Dead)
            {
                m_Dead = true;
                OnDeathEvent?.Invoke();
            }
        }
    }
    
    // Increase tank health
    public void IncreaseHealth(float amount)
    {
        // Check if adding the amount would keep the health within the maximum limit
        if (m_CurrentHealth + amount <= m_StartingHealth)
        {
            m_CurrentHealth += amount;
        }
        else
        {
            m_CurrentHealth = m_StartingHealth;
        }
            
        OnHealthChangedEvent?.Invoke(m_CurrentHealth, m_StartingHealth);
    }
    
    // Toggle shield on/off
    public void ToggleShield(float shieldAmount)
    {
        m_HasShield = !m_HasShield;
            
        if (m_HasShield)
        {
            m_ShieldValue = shieldAmount;
        }
        else
        {
            m_ShieldValue = 0;
        }
    }
        
    // Toggle invincibility on/off
    public void ToggleInvincibility()
    {
        m_IsInvincible = !m_IsInvincible;
    }
}
