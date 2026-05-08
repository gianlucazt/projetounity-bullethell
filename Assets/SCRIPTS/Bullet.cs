using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Rigidbody2D rb;
    public int baseDamage = 1;
    
    // Variável de controle para evitar dano duplo no mesmo frame
    private bool hasDealtDamage = false; 

    void OnTriggerEnter2D(Collider2D other)
    {
        // Se a bala já causou dano neste frame, interrompe a execução
        if (hasDealtDamage) return;

        switch(other.gameObject.tag)
        {
            case "Wall":
                hasDealtDamage = true;
                Destroy(gameObject);
                break;
                
            case "Enemy":
                Enemy enemy = other.GetComponent<Enemy>();
                
                if (enemy != null)
                {
                    int finalDamage = baseDamage;
                    
                    GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                    if (playerObj != null)
                    {
                        PlayerController player = playerObj.GetComponent<PlayerController>();
                        if (player != null)
                        {
                            finalDamage += player.extraDamage;
                        }
                    }
                    
                    // Trava ativada antes de aplicar o dano
                    hasDealtDamage = true;
                    enemy.TakeDamage(finalDamage);
                }

                Destroy(gameObject);
                break;
        }
    }
}