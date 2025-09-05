using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class BulletSpawn : MonoBehaviour
{
    public Transform FirePoint;
    public GameObject bulletPrefab;
    public float speed = 10f;
    public static int BulletCount = 0;
    static string spawnerTag = "Player";

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z) && BulletCount <= (5+PowerupScript.bulletCountPowerup))
        {
            Vector2 dir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            Debug.Log(dir);
            dir.Normalize();
            if (dir != new Vector2(0, 0))
            {
                Shoot(dir, FirePoint);
            }
        }
    }

    void Shoot(Vector2 dir, Transform spawn)
    {
        Bullet.spawner = spawnerTag;
        GameObject newBullet = Instantiate(bulletPrefab, spawn.position, Quaternion.identity); // no rotation
        Rigidbody2D bulletBody = newBullet.GetComponent<Rigidbody2D>();
        Debug.Log(dir.y);
        if (bulletBody != null)
        {
            bulletBody.velocity = dir * (speed + PowerupScript.bulletSpeedPowerup);
        }
    }   
}
