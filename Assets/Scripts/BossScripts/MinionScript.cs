using UnityEngine;

public class MinionScript : ProjectileScript
{
    protected GameObject playerToHunt;
    protected int thisMinionHealth = 0;
    protected int ThisMinionHealth 
    { 
        get
        {
            return thisMinionHealth;
        }
        set
        {
            if (value >= 0)
            {
                thisMinionHealth = value;
            }
            else
            {
                thisMinionHealth = 0;
            }
        }
    }
    void Start()
    {
        StartBehavior();
    }
    protected override void StartBehavior()
    {
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        GameObject[] playersList = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().players;
        playerToHunt = playersList[Random.Range(0, playersList.Length)]; //grabs a random player
        speed = 1;
    }
    private void Update()
    {
        UpdateBehavior();
    }
    protected override void UpdateBehavior()
    {
        base.UpdateBehavior();
    }

    // do we make it find the nearest player and search? Or do we have it pick a random player and just hunt them?
    protected override void BeFired()
    {
        //rigidbody2D.linearVelocityX = speed;
        transform.position = Vector3.MoveTowards(transform.position, playerToHunt.transform.position, 1 * Time.deltaTime);
    }
    protected override void CollisionBehavior(Collision2D collision)
    {
        
        if (collision.gameObject.CompareTag("Player"))
        {
            Hit(collision.gameObject);
        }
        if(collision.gameObject.CompareTag("BallTag"))
        {
            DamageThisMinion(collision.gameObject.GetComponent<BallScript>().BallDamage);
        }
        //Destroy(gameObject);
    }
    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        CollisionBehavior(collision2D);
    }
    protected void DamageThisMinion(int damage)
    {
        
        ThisMinionHealth -= damage;
    }
}
