using UnityEngine;

public class PowerupScript : MonoBehaviour
{
   
    public delegate void CollectPowerup(float duration, int damageBoost, float speedMultiplier);
    public static CollectPowerup OnCollectPowerup;

    [SerializeField] protected float thisPowerupDuration = 10f;
    [SerializeField] protected int thisPowerupDamageBoost = 0;
    [SerializeField] protected float thisPowerupSpeed = 1.5f;
   
    void Start()
    {

        RandomSpawn();
    } 
    protected void RandomSpawn()
    {
        transform.position = new Vector2(Random.Range(-7, 7), Random.Range(-4, 5));
    }
    private void OnTriggerEnter2D(Collider2D collider2D)
    {
        CollectThisPowerup();
    }
    protected void CollectThisPowerup()
    {
        OnCollectPowerup.Invoke(thisPowerupDuration, thisPowerupDamageBoost, thisPowerupSpeed);
        Destroy(gameObject);
    }
}
