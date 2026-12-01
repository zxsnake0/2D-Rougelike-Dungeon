using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int currentHealth = 5;
    public int maxHealth = 5;
    public float knockback = 6f;

    [SerializeField] public Animator animator;  
    [SerializeField] private TextMeshProUGUI healthText;


     private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    private void Start()
    {
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthUI();
    }


    public void TakeDamage(int amount)
    {
        if (animator != null)
        {
            animator.ResetTrigger("Hurt");
            animator.SetTrigger("Hurt");
        }

        Rigidbody2D playerRb = gameObject.GetComponent<Rigidbody2D>();

        playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 0f);

        playerRb.AddForce(transform.position * knockback, ForceMode2D.Impulse);

        currentHealth = Mathf.Clamp(currentHealth - amount, 0, maxHealth);
        UpdateHealthUI();
        
        if (currentHealth <= 0)
        {
            Debug.Log("Player has died!");
            
            SceneManager.LoadScene("MainMenu");
        }
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = currentHealth + " / " + maxHealth;
        }
    }
}
