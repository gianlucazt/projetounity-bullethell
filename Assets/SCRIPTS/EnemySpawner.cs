using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("Configurações do Spawn")]
    public Vector2 areaSize = new Vector2(10f, 10f); // Tamanho da área quadrada (X, Z)
    public GameObject enemyPrefab; // Prefab do inimigo (deve ter tag "Enemy")
    public float minSpawnInterval = 1f; // Intervalo mínimo entre spawns
    public float maxSpawnInterval = 3f; // Intervalo máximo entre spawns
    public int maxEnemies = 20; // Máximo de inimigos para spawnar
    
    [Header("Posição base do spawn")]
    public Vector3 spawnCenter; // Centro da área de spawn
    
    private int enemiesSpawned = 0;
    private bool isSpawning = false;
    
    void Start()
    {
        // Se não definiu o centro, usa a posição do objeto
        if (spawnCenter == Vector3.zero)
            spawnCenter = transform.position;
            
        StartCoroutine(SpawnEnemies());
    }
    
    IEnumerator SpawnEnemies()
    {
        isSpawning = true;
        
        while (enemiesSpawned < maxEnemies)
        {
            // Spawn um inimigo
            SpawnEnemy();
            enemiesSpawned++;
            
            // Debug log
            Debug.Log($"Inimigo {enemiesSpawned}/{maxEnemies} spawnado!");
            
            // Espera um tempo aleatório
            float randomInterval = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(randomInterval);
        }
        
        isSpawning = false;
        Debug.Log("Spawn completo! 20 inimigos spawnados.");
    }
    
    void SpawnEnemy()
    {
        // Gera posição aleatória dentro da área quadrada
        float randomX = Random.Range(-areaSize.x / 2, areaSize.x / 2);
        float randomZ = Random.Range(-areaSize.y / 2, areaSize.y / 2);
        
        Vector3 spawnPosition = spawnCenter + new Vector3(randomX, 0, randomZ);
        
        // Ajusta a altura para ficar no chão (raycast opcional)
        spawnPosition = GetGroundPosition(spawnPosition);
        
        // Instancia o inimigo
        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        
        // Garante que tem a tag Enemy
        if (!enemy.CompareTag("Enemy"))
        {
            enemy.tag = "Enemy";
            Debug.LogWarning("Prefab do inimigo não tinha tag 'Enemy'. Corrigido!");
        }
    }
    
    Vector3 GetGroundPosition(Vector3 position)
    {
        // Raycast para encontrar o chão
        RaycastHit hit;
        if (Physics.Raycast(position + Vector3.up * 50f, Vector3.down, out hit, 100f))
        {
            return hit.point;
        }
        return position; // Fallback
    }
    
    // Método público para parar o spawn manualmente
    public void StopSpawning()
    {
        StopAllCoroutines();
        isSpawning = false;
        Debug.Log("Spawn parado manualmente!");
    }
    
    void OnDrawGizmosSelected()
    {
        // Visualiza a área de spawn no Scene View
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(spawnCenter, new Vector3(areaSize.x, 1f, areaSize.y));
    }
}