using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class MagicBallScript : ProjectileScript
{
    private int whatIThinkDirectionIs;
    
    private void Start()
    {
        StartBehavior();
    }
    private void Update()
    {

    }
    protected override void StartBehavior()
    {
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        speed = 3;
        lifespan = 6f;
        StartCoroutine(lifespanCountdown());
    }
    public override void OnBirth(int direction, GameObject summoner)
    {
        StartBehavior();
        speed *= direction;
        whatIThinkDirectionIs = direction;
        Flip(direction);
        Launch(whatIThinkDirectionIs);
    }
    
    protected override void BeFired()
    {
        rigidbody2D.linearVelocityX = speed; 
    }
    protected override void Launch(int dir)
    {
        rigidbody2D.linearVelocity = new Vector2(speed, speed);
    }
    protected override void CollisionBehavior(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Hit(collision.gameObject);
            Destroy(gameObject);
        }
    }
    protected override IEnumerator lifespanCountdown()
    {
        yield return new WaitForSeconds(lifespan); //who knows? might make this a fully-fledged part of projectile script
        Destroy(gameObject); //die
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        CollisionBehavior(collision);
    }
}
