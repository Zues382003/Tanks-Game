using UnityEngine;

public class TankHealthController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TankHealthView m_View;
    [SerializeField] private TankHealthModel m_Model;
    private void Awake()
    {
        // Auto-get references if not set
        if (m_View == null)
            m_View = GetComponent<TankHealthView>();
            
        if (m_Model == null)
            m_Model = GetComponent<TankHealthModel>();
            
        // Connect View events to Controller methods
        if (m_View != null)
        {
            // m_View.OnTakeDamageEvent += HandleDamage;
        }
            
        // Connect Model events to Controller methods
        if (m_Model != null)
        {
            m_Model.OnHealthChangedEvent += HandleHealthChanged;
            m_Model.OnDeathEvent += HandleModelDeath;
        }
    }
    
    private void OnEnable()
    {
        // Reset the model and view when tank is enabled
        if (m_Model != null)
        {
            m_Model.ResetHealth();
        }
            
        if (m_View != null && m_Model != null)
        {
            m_View.InitializeSlider(m_Model.MaxHealth);
        }
    }
    
    private void OnDestroy()
    {
        // Unsubscribe events
        // if (m_View != null)
        // {
        //     m_View.OnTakeDamageEvent -= HandleDamage;
        // }
            
        if (m_Model != null)
        {
            m_Model.OnHealthChangedEvent -= HandleHealthChanged;
            m_Model.OnDeathEvent -= HandleModelDeath;
        }
    }
    
    // Public method to apply damage to the tank
    // private void HandleDamage(float amount)
    // {
    //     TakeDamage(amount);
    // }
    
    private void TakeDamage(float amount)
    {
        if (m_Model != null)
        {
            m_Model.TakeDamage(amount);
        }
    }
    
        
    // Public method to increase health
    public void IncreaseHealth(float amount)
    {
        if (m_Model != null)
        {
            m_Model.IncreaseHealth(amount);
        }
    }
    
    // Toggle shield on/off
    public void ToggleShield(float shieldAmount)
    {
        if (m_Model != null)
        {
            m_Model.ToggleShield(shieldAmount);
        }
    }
        
    // Toggle invincibility on/off
    public void ToggleInvincibility()
    {
        if (m_Model != null)
        {
            m_Model.ToggleInvincibility();
        }
    }
        
    // Check if tank has shield
    public bool HasShield => m_Model != null && m_Model.HasShield;
        
    // Check if tank is dead
    public bool IsDead => m_Model != null && m_Model.IsDead;
    
    private void HandleHealthChanged(float currentHealth, float maxHealth)
    {
        // Update the view when health changes
        if (m_View != null)
        {
            m_View.UpdateHealthUI(currentHealth, maxHealth);
        }
    }
    
    private void HandleModelDeath()
    {
        // Play death effects and disable tank
        if (m_View != null)
        {
            m_View.PlayDeathEffects(transform.position);
        }
            
        gameObject.SetActive(false);
    }
}
