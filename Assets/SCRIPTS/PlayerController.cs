using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    public Camera sceneCamera;
    public float speed;
    public Rigidbody2D rb;
    public Weapon weapon;
    public float fireCooldown = 0.5f;
    public int health = 3;

    public int XP = 0;
    public int extraDamage = 0; 
    
    [Header("Sistema de Upgrades")]
    public GameObject upgradePanel;
    private int nextUpgradeXP = 5;

    [Header("Efeitos Visuais")]
    public SpriteRenderer spriteRenderer; 
    public float invincibilityDuration = 1.5f; 
    public float blinkInterval = 0.1f; 
    private bool isInvincible = false;

    private Vector2 moveDirection;
    private Vector2 mousePosition;
    private float lastFireTime = 0f;
    
    void Update()
    {
        if (Time.timeScale == 0f) return;

        processInput();
    }

    void FixedUpdate()
    {
        if (Time.timeScale == 0f) return;
        
        Move();
    }

    void processInput()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        
        // Proteção: Só tenta tocar a animação se o Animator estiver configurado
        if (animator != null)
        {
            if (moveX != 0 || moveY != 0)
            {
                animator.SetBool("isRunning", true);
            }
            else
            {
                animator.SetBool("isRunning", false);
            }
        }

        if (Input.GetMouseButton(0) && Time.time > lastFireTime + fireCooldown)
        {
            if (weapon != null)
            {
                weapon.Fire();
                lastFireTime = Time.time;
            }
        }

        moveDirection = new Vector2(moveX, moveY).normalized;
        
        // Proteção: Só calcula a mira se a câmera estiver configurada
        if (sceneCamera != null)
        {
            mousePosition = sceneCamera.ScreenToWorldPoint(Input.mousePosition);
        }
    }

    void Move()
    {
        float currentSpeed = speed;
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            currentSpeed *= 0.5f;
        }

        rb.linearVelocity = new Vector2(moveDirection.x * currentSpeed, moveDirection.y * currentSpeed);

        Vector2 aimDirection = mousePosition - rb.position;
        float aimAngle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg - 90f;
        rb.rotation = aimAngle;  
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("BulletEnemy") && !isInvincible)
        {
            health--;
            Destroy(other.gameObject);
            
            if (health <= 0)
            {
                Destroy(gameObject);
            }
            else
            {
                if (spriteRenderer != null)
                {
                    StartCoroutine(DamageBlink());
                }
            }
        }
    }

    public void GainXP(int amount = 1)
    {
        XP += amount;
        
        if (XP >= nextUpgradeXP)
        {
            TriggerLevelUp();
        }
    }

    private void TriggerLevelUp()
    {
        if (upgradePanel != null)
        {
            upgradePanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void UpgradeHealth()
    {
        health += 1;
        FinalizeUpgrade();
    }

    public void UpgradeDamage()
    {
        extraDamage += 1;
        FinalizeUpgrade();
    }

    public void UpgradeFireRate()
    {
        fireCooldown = Mathf.Max(0.1f, fireCooldown - 0.1f); 
        FinalizeUpgrade();
    }

    private void FinalizeUpgrade()
    {
        nextUpgradeXP += 5; 
        
        if (upgradePanel != null)
        {
            upgradePanel.SetActive(false);
        }
        
        Time.timeScale = 1f;
    }

    private IEnumerator DamageBlink()
    {
        isInvincible = true;
        float elapsedTime = 0f;

        while (elapsedTime < invincibilityDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(blinkInterval);
            elapsedTime += blinkInterval;
        }

        spriteRenderer.enabled = true;
        isInvincible = false;
    }
}