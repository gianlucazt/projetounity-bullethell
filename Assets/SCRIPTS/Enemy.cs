using UnityEngine;


public class Enemy : MonoBehaviour

{
    public float speed = 2f;
    public float randomChangeDirectionTime = 3f;
    public float avoidDistance = 3f; // Distância para começar a se afastar do jogador
    public int health = 3;

    private Rigidbody2D rb;
    private Vector2 moveDirection;
    private float lastDirectionChangeTime;
    private Transform player;

    void Start()

    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        ChangeDirection();
    }



    void Update()
    {
        if (Time.time > lastDirectionChangeTime + randomChangeDirectionTime)
        {
            ChangeDirection();
        }
        // Verificar se deve se afastar do jogador
        if (player != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);
            if (distanceToPlayer < avoidDistance)
            {
                // Mover-se para longe do jogador
                Vector2 awayFromPlayer = (transform.position - player.position).normalized;
                moveDirection = awayFromPlayer;
            }
        }
        // Aplicar movimento
        rb.linearVelocity = moveDirection * speed;
    }

    void ChangeDirection()

    {
        // Escolher uma direção aleatória
        float angle = Random.Range(0f, 360f);
        moveDirection = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)).normalized;
        lastDirectionChangeTime = Time.time;
    }

    

    [System.Obsolete]

    public void Die()
    {
        PlayerController playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        if (playerController != null)
        {
            playerController.GainXP(1);
        }

        AtualizaPontos pontosScript = FindObjectOfType<AtualizaPontos>();
        if (pontosScript != null)
        {
            pontosScript.GainPoints(10);
        }

        Destroy(gameObject);

        

    }
    public void TakeDamage(int damageAmount)
    {
        health -= damageAmount;
        
        if (health <= 0)
        {
            Die(); 
        }
    }

}