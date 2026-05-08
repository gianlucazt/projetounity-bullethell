using UnityEngine;
using TMPro;

public class AtualizaPontos : MonoBehaviour
{
    public TMP_Text pointsText;
    public float points = 100f;
    public float pointsPerSecond = -5f; // Perde 5 por segundo

    void Update()
    {
        points += pointsPerSecond * Time.deltaTime;
        if (points < 0) points = 0; // Não deixar negativo
        if (pointsText != null)
        {
            pointsText.text = "Pontos: " + Mathf.FloorToInt(points).ToString();
        }
    }

    public void GainPoints(int amount)
    {
        points += amount;
    }
}
