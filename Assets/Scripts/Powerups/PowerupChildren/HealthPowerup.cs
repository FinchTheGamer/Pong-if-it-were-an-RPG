using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;

public class HealthPowerup : PowerupScript
{
    public delegate void PlayerGetHealthBoost(int healthBoon, GameObject player);
    public static PlayerGetHealthBoost OnPlayerGetHealthBoost;
    [SerializeField] int healthBoost = 1;
    public int HealthBoost 
    { 
        get
        {
            return healthBoost;
        }
        set
        {
            healthBoost = value;
        }
    }
    private void OnTriggerEnter2D(Collider2D collider2D)
    {
        if (collider2D.gameObject.CompareTag("BallTag"))
        {
            OnPlayerGetHealthBoost.Invoke(HealthBoost, collider2D.gameObject.GetComponent<BallScript>().playerWhoWasLastHit);
            Destroy(gameObject);
        }
    }
    private void FixedUpdate()
    {
        //woah fixedupdate
        sine = Mathf.Cos(Time.time) / 5; //you can do whatever you want, including claiming a sine when its actually a cosine
        transform.localScale = new Vector2(Mathf.Abs(sine * ORIGINALSCALE.x) + 1, Mathf.Abs(sine * ORIGINALSCALE.y) + 1); //but now it is shrinking into infinity
        
    }
}
