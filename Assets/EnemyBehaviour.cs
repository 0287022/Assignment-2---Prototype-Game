using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    // Start is called before the first frame update
    static string spawnerTag = "Enemy";
    public Transform FirePoint;
    public GameObject bulletPrefab;
    public float speed;
    public GameObject player;
    public GameObject[] powerups;
    public float reloadTime = 5f;
    public float fireTime = 0.5f;

    void Start()
    {
        StartCoroutine(SpawnBullets());
    }

    IEnumerator SpawnBullets()
    {
        while (true)
        {
            float delay = Random.value;
            yield return new WaitForSecondsRealtime(reloadTime + delay);
            for (int i = 0; i < 3; i++)
            {
                if (player != null)
                {
                    float dir_x = player.transform.position.x - gameObject.transform.position.x;
                    float dir_y = player.transform.position.y - gameObject.transform.position.y;
                    Vector2 actual_dir = new Vector2(dir_x, dir_y);
                    actual_dir.Normalize(); // Bullets shoot at a constant speed.
                    Shoot(actual_dir, FirePoint);
                    yield return new WaitForSecondsRealtime(fireTime + delay/10);
                }
            }
        }
    }

    // Update is called once per frame
    void Shoot(Vector2 dir, Transform spawn)
    {
        Bullet.spawner = spawnerTag;
        GameObject newBullet = Instantiate(bulletPrefab, spawn.position, Quaternion.identity); // no rotation
        Rigidbody2D bulletBody = newBullet.GetComponent<Rigidbody2D>();

        if (bulletBody != null)
        {
            bulletBody.velocity = dir * speed;
        }
    }
    public void SpawnPowerup()
    {
        float rand = Random.Range(0, powerups.Length);
        int randIndex = Mathf.FloorToInt(rand);
        Instantiate(powerups[randIndex], transform.position, Quaternion.identity);
    }
}
