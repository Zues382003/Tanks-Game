using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TankHealthView : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider m_Slider;
    [SerializeField] private Image m_FillImage;
    [SerializeField] private Color m_FullHealthColor = Color.green;
    [SerializeField] private Color m_ZeroHealthColor = Color.red;
        
    [Header("VFX References")]
    [SerializeField] private GameObject m_ExplosionPrefab;
        
    // [Header("Events to Controller")]
    // public UnityAction<float> OnTakeDamageEvent;
    // public UnityAction<bool> OnDeathEvent;
    // public UnityAction<float> OnHealthChangedEvent;
        
    private AudioSource m_ExplosionAudio;
    private ParticleSystem m_ExplosionParticles;
    
    private void Awake()
    {
        if (m_ExplosionPrefab != null)
        {
            m_ExplosionParticles = Instantiate(m_ExplosionPrefab).GetComponent<ParticleSystem>();
            m_ExplosionAudio = m_ExplosionParticles.GetComponent<AudioSource>();
            m_ExplosionParticles.gameObject.SetActive(false);
        }
    }
    
    /// Initialize the health slider
    public void InitializeSlider(float maxHealth)
    {
        m_Slider.maxValue = maxHealth;
        m_Slider.value = maxHealth;
        UpdateHealthUI(maxHealth, maxHealth);
    }
    
    // Update the health UI display
    public void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        m_Slider.value = currentHealth;
        m_FillImage.color = Color.Lerp(m_ZeroHealthColor, m_FullHealthColor, currentHealth / maxHealth);
    }
    
    // Play death visual effects
    public void PlayDeathEffects(Vector3 position)
    {
        if (m_ExplosionParticles != null)
        {
            m_ExplosionParticles.transform.position = position;
            m_ExplosionParticles.gameObject.SetActive(true);
            m_ExplosionParticles.Play();
        }
            
        if (m_ExplosionAudio != null)
        {
            m_ExplosionAudio.Play();
        }
    }
}
