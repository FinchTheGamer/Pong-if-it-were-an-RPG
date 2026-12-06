using System.Collections;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class MagicRayScript : ProjectileScript
{
    private float telegraphDuration  = 1f;
    private bool canDamage = false;
    private SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartBehavior();

    }
    protected override void StartBehavior()
    {
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        DAMAGE = 1;
        lifespan = 1f;
    }
    protected override void BeFired()
    {
        
    }
    public override void OnBirth(int direction)
    {
        StartBehavior();
        speed *= direction;
        canDamage = false;
        Flip(direction);
        Launch(direction); //it's kind of inconsistent when we start lifespan coroutine

    }
    protected override void Launch(int direction)
    {
        //we don't need to do anything!
        StartCoroutine(TelegraphAttackThenLaunch());

    }
    private IEnumerator TelegraphAttackThenLaunch()
    {
        spriteRenderer.color = new Color(0,0,0,0.5f);
        yield return new WaitForSeconds(telegraphDuration);
        spriteRenderer.color = new Color(0, 0, 0, 1);
        StartCoroutine(lifespanCountdown());
        canDamage = true;
    }
    private void OnTriggerEnter2D(Collider2D collider2D) 
    {
        if (collider2D.gameObject.CompareTag("Player") && canDamage)
        {
            Hit(collider2D.gameObject);
        }
    }
    protected override void CollisionBehavior(Collision2D collision)
    {
        //this one runs on a trigger!
        //dead code
    }

    protected override IEnumerator lifespanCountdown()
    {
        yield return new WaitForSeconds(lifespan); //who knows? might make this a fully-fledged part of projectile script
        Destroy(gameObject); //die
    }

}
