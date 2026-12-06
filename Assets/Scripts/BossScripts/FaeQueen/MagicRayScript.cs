using System.Collections;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class MagicRayScript : ProjectileScript
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartBehavior();

    }
    protected override void StartBehavior()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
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
        Flip(direction);
        Launch(direction); //it's kind of inconsistent when we start lifespan coroutine
        StartCoroutine(lifespanCountdown());
    }
    protected override void Launch(int direction)
    {
        //we don't need to do anything!
    }
    private void OnTriggerEnter2D(Collider2D collider2D) 
    {
        if (collider2D.gameObject.CompareTag("Player"))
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
