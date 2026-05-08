using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//script retirado do tutoria sidereum games e adaptado para o projeto
public class BulletSpawner : MonoBehaviour
{
    enum SpawnerType { Straight, Spin }


    [Header("Bullet Attributes")]
    public GameObject bullet;
    public float bulletLife = 1f;
    public float speed = 1f;
    public bool aimAtPlayer = false;


    [Header("Spawner Attributes")]
    [SerializeField] private SpawnerType spawnerType;
    [SerializeField] private float firingRate = 1f;


    private GameObject spawnedBullet;
    private float timer = 0f;
    // Start is called before the first frame update
    void Start()
    {
       
    }


    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(spawnerType == SpawnerType.Spin) transform.eulerAngles = new Vector3(0f,0f,transform.eulerAngles.z+1f);
        if(timer >= firingRate) {
            Fire();
            timer = 0;
        }
    }

    private void Fire()
    {
        Quaternion rotation = transform.rotation;
        if (aimAtPlayer)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                Vector2 direction = (player.transform.position - transform.position).normalized;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                rotation = Quaternion.Euler(0, 0, angle);
            }
        }

        GameObject spawnedBullet = Instantiate(bullet, transform.position, rotation);
        BulletEnemy bulletScript = spawnedBullet.GetComponent<BulletEnemy>();
        if (bulletScript != null)
        {
            bulletScript.bulletLife = bulletLife;
            bulletScript.speed = speed;
        }
    }
}
