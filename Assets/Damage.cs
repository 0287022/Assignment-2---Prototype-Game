using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Damage : MonoBehaviour
{
    public float health = 5f;
    public void TakeDamage(float amount)
    {
        health -= amount;
        if (health <= 0f)
        {
            if (gameObject.tag == "Player")
            {
                Debug.Log(health);
                Camera.main.transform.parent = null; // Prevent an error when destroying the player object.
            }
            if (gameObject.tag == "Enemy")
            {
                EnemyBehaviour enemy = gameObject.GetComponent<EnemyBehaviour>();
                enemy.SpawnPowerup();
            }
            Destroy(gameObject);
        }
    }
}
