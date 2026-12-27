using UnityEngine;

public class PowerupScript : MonoBehaviour
{
   
    public delegate void CollectPowerup(float duration, int damageBoost, float speedMultiplier);
    public static CollectPowerup OnCollectPowerup;

    [SerializeField] protected float thisPowerupDuration = 10f;
    [SerializeField] protected int thisPowerupDamageBoost = 0;
    [SerializeField] protected float thisPowerupSpeed = 1.5f;
    protected float sine;
    protected float maxAngle = 10; // degrees of course
    protected float wiggleSpeed = 0.5f;

    protected float SINESIZECONTROL = 3;
    protected Vector2 ORIGINALSCALE;
    [SerializeField] protected float SCALEMINIMUM = 0.5f; //gotta tweak this to make it feel right
   // now that there is a limit, we can make powerups grow (maybe wiggle a lil)
    void Start()
    {
        Debug.Log("I'm alive!");
        RandomSpawn();
        ORIGINALSCALE = transform.localScale;
        Debug.Log($"ORIGINAL SCALE = {ORIGINALSCALE};");
    }
    private void FixedUpdate()
    {
        //woah fixedupdate
        sine = Mathf.Sin(Time.time)/SINESIZECONTROL;
        //can it wiggle wiggle?
        transform.rotation = Quaternion.Euler(0,0,Mathf.Sin(Time.time * wiggleSpeed) * maxAngle);
        transform.localScale = new Vector2(Mathf.Abs(sine * ORIGINALSCALE.x) + SCALEMINIMUM, Mathf.Abs(sine * ORIGINALSCALE.y) + SCALEMINIMUM); //but now it is shrinking into infinity
    }
    protected void RandomSpawn()
    {
        transform.position = new Vector2(Random.Range(-7, 7), Random.Range(-4, 5));
        Debug.Log($"Where am I? Right here: {transform.position}");
    }
    private void OnTriggerEnter2D(Collider2D collider2D)
    {
        if (collider2D.gameObject.CompareTag("BallTag"))
        {
            CollectThisPowerup();
        }
    }
    protected void CollectThisPowerup()
    {
        OnCollectPowerup.Invoke(thisPowerupDuration, thisPowerupDamageBoost, thisPowerupSpeed);
        Destroy(gameObject);
    }
}
