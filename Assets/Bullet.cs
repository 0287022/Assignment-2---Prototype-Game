using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifetime = 3f;
    public float damage = 1f;
    public static string spawner;
    private string newSpawner;
    void Awake()
    {
        newSpawner = spawner;
        if (newSpawner == "Player")
        {
            BulletSpawn.BulletCount += 1;
        }
        Invoke("Die", lifetime);
    }

    void Die()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject enemy = collision.gameObject;
        Damage enemyDamage = enemy.GetComponent<Damage>();
        if (enemyDamage != null && !enemy.CompareTag(newSpawner))
        {
            if (newSpawner == "Player")
            {
                enemyDamage.TakeDamage(damage + PowerupScript.playerDamagePowerup);
            }
            else
            {
                enemyDamage.TakeDamage(damage);
            }
        }
        if (!enemy.CompareTag(newSpawner) && !(enemy.tag == "Semisolid")) {
            Debug.Log(newSpawner);
            Debug.Log(enemy);
            Die();
        }
    }
    private void OnDestroy()
    {
        if (newSpawner == "Player")
        {
            BulletSpawn.BulletCount -= 1;
        }
    }
}
