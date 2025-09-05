using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerupScript : MonoBehaviour
{
    // Start is called before the first frame update
    public static int bulletCountPowerup = 0;
    public static int playerDamagePowerup = 0;
    public static int bulletSpeedPowerup = 0;
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            switch (gameObject.tag)
            {
                case "DamagePowerup":
                    playerDamagePowerup += 1;
                    break;
                case "SpeedPowerup":
                    bulletSpeedPowerup += 1;
                    break;
                case "CountPowerup":
                    bulletCountPowerup += 1;
                    break;
                default: 
                    break;
            }
           Destroy(gameObject);
        }
    }
}
