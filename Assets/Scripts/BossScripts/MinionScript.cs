using UnityEngine;
using System.Collections;
public class MinionScript : ProjectileScript
{
    protected GameObject playerToHunt;
    protected Color originalMinionColor;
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
            //you know what is really cool? we don't have to set the broadcast for death in the update. We can do it in the health field!
            if (thisMinionHealth <= 0)
            {
                Die();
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
        originalMinionColor = spriteRenderer.color;
        speed = 1;
    }
    private void Update()
    {
        UpdateBehavior();
    }
    protected override void UpdateBehavior()
    {
        BeFired();
        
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
    protected void Bounce()
    {
        //reflection is the same as the incoming angle... but reversed?
    }
    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        CollisionBehavior(collision2D);
    }
    protected void DamageThisMinion(int damage)
    {
        ThisMinionHealth -= damage;
        StartCoroutine(DamageFlash());
    }
    protected void Die()
    {
        Destroy(gameObject); //do we have a final damage flash?
    }
    protected IEnumerator DamageFlash()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = originalMinionColor;
    }
}
