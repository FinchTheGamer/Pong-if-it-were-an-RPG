using UnityEngine;
using System.Collections;
public class MinionScript : ProjectileScript
{
    protected GameObject playerToHunt;
    protected Color originalMinionColor;
    protected int thisMinionHealth = 10;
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
    protected bool canBeDamaged = true;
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
        DAMAGE = 1;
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
            Bounce();
            if (canBeDamaged)
            {
                DamageThisMinion(1);
            }
            
            
        }
        if(collision.gameObject.CompareTag("BallTag"))
        {
            if (canBeDamaged)
            {
                DamageThisMinion(collision.gameObject.GetComponent<BallScript>().BallDamage);
            }
        }
        if (collision.gameObject.CompareTag("WeaponTag"))
        {
            if (canBeDamaged)
            {
                DamageThisMinion((int)collision.gameObject.GetComponent<WeaponScript>().WeaponDamage);
            }

        }
        //Destroy(gameObject);
    }
    protected void Bounce()
    {
        //reflection is the same as the incoming angle... but reversed?
        //how do we get our direction?
        Vector2 ourDirection = rigidbody2D.linearVelocity.normalized;
        rigidbody2D.linearVelocity = speed * ourDirection * -1;

        Debug.Log($"Boing! Linear Velocity = {rigidbody2D.linearVelocity}");
    }
    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        CollisionBehavior(collision2D);
    }
    protected void DamageThisMinion(int damage)
    {
        Debug.Log($"Minion damaged for {damage} damage! Current health: {ThisMinionHealth - damage}");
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
        canBeDamaged = false;
        //paritioning logic and animation is probably a good idea, but I'm not going to because I can
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = originalMinionColor;
        canBeDamaged = true;
    }
}
