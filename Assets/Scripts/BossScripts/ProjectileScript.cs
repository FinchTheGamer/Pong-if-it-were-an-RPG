using System;
using UnityEngine;
using System.Collections;

public class ProjectileScript : MonoBehaviour
{
    protected Rigidbody2D rigidbody2D;
    protected SpriteRenderer spriteRenderer;
    protected int DAMAGE = 2; //temp
    protected int speed = 5;
    protected float lifespan = 6f;
    protected float telegraphLength = 1f;
    public delegate void DamagePlayerFromBossAttack(int damageToBeDealt);
    public static DamagePlayerFromBossAttack OnDamagePlayerFromBossAttack;
    protected Color originalColor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartBehavior();

    }
    protected virtual void StartBehavior()
    {
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }
    private void Update()
    {
        UpdateBehavior();
    }
    protected virtual void UpdateBehavior()
    {
        BeFired();
    }
    protected virtual void Launch(int direction)
    {
        rigidbody2D.linearVelocity = new Vector2(speed,speed);
    }
    protected virtual void BeFired()
    {
        rigidbody2D.linearVelocityX = speed; //we are going to have to mod the fire...
    }
    protected void Hit(GameObject who)
    {
        GoalScript.OnDamagePlayer.Invoke(DAMAGE * -1, who);
    }
    public virtual void OnBirth(int direction, GameObject summoner) //my own custom birth that can take stuff
    {
        StartBehavior();
        originalColor = gameObject.GetComponent<SpriteRenderer>().color;
        Debug.Log($"{spriteRenderer}");
        speed *= direction;
        Flip(direction);
    }
    protected virtual IEnumerator Telegraph()
    {
        spriteRenderer.color = Color.grey;
        yield return new WaitForSeconds(telegraphLength);
        spriteRenderer.color = originalColor;
        StartCoroutine(lifespanCountdown());
    }

    protected virtual IEnumerator lifespanCountdown()
    {
        yield return new WaitForSeconds(lifespan); //who knows? might make this a fully-fledged part of projectile script
        Destroy(gameObject); //die
    }
    protected virtual void Flip(int dir)
    {
        Debug.Log($"spriteRenderer = {spriteRenderer}; dir = {dir} !(dir == 1) = {!(dir == 1)}");
        spriteRenderer.flipX = !(dir == 1); //so if dir is 1, it'll be true, and if dir is -1, it'll be false`
    }
    protected virtual void CollisionBehavior(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Hit(collision.gameObject);
        }
        //Debug.Log($"I hit something! Who? {collision.gameObject.name}");
        //it appears the clones...are hitting other clones?
        Destroy(gameObject);
        //why on earth can we call static events from OTHER SCRIPTS //hilarious nevertheless
    }
    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        CollisionBehavior(collision2D);
    }
}
