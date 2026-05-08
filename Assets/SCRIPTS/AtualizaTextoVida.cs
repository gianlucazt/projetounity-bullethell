using UnityEngine;
using TMPro;

public class AtualizaTextoVida : MonoBehaviour
{
    public TMP_Text healthText;
    private PlayerController player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
    }

    void Update()
    {
        if (player != null && healthText != null)
        {
            healthText.text = "Vida: " + player.health.ToString();
        }
    }
}
