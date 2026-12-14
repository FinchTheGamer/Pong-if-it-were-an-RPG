using System.Collections;
using UnityEngine;

public class ElectricFrogScript : BossScript
{
    [SerializeField] GameObject telegraphShadow;
    private float distanceFromRandomSpot;
    private int HOPDISTANCE = 3;
    private Quaternion newRotation;
    private float x, y;
    void Start()
    {
        StartBehavior(); //what if it could telegraph??
    }
    protected override void StartBehavior()
    {
        enemySpawnLocation = GenerateRandomSpawnLocation();
        WHEREMYPROJECTILESSPAWN = new Vector2(2, 0);
        
        transform.position = enemySpawnLocation;
        attackCooldownDuration = 3;
        EnemyHealth = 9;
        BASEENEMYHEALTH = EnemyHealth;
        ConnectReferences();
        StartCoroutine(Taunt());
        CurrentPhase = 1;
        StartCoroutine(AttackCycle(CurrentPhase));
        if (Random.Range(0,2) == 0)
        {
            TurnAround();
        }
        else
        {
            TurnAround(); //... what?
        }

    }
    void Update()
    {
        UpdateBehavior();
    }
    protected override void UpdateBehavior()
    { 
        
        
        
    }
    protected override void MovementBehavior()
    {
        enemyRigidbody2D.linearVelocityY = enemySpeed * enemyDirection; //why not a movement?//

        /*we are going to get a random direction, calculate the distance from here to ensure it isn't too close to either player,
         * and then movetoward there and spin again*/
    }
    
    private IEnumerator BeginHopping()
    {
        //how...
        while (true)
        {
 
            Vector2 randomSpotWithinRange = new Vector2(Random.Range(-6, 7), Random.Range(-4, 5));
            //d=sqrt( ((x2-x1)^2) + (y2-y1)^2) )
            x = randomSpotWithinRange.x - transform.position.x;
            y = randomSpotWithinRange.y - transform.position.y;
            distanceFromRandomSpot = Mathf.Sqrt(x * x + y * y);
            //the direction should be Mathf.Atan2(dx,dy); dx = randomSpotWithinRange.x = position.x, and same for y
            var temp = Mathf.Atan2(y, x) * Mathf.Rad2Deg;
            newRotation = Quaternion.Euler(0, 0, (temp));
            transform.rotation = newRotation; //Mathf.Rad2Deg
                                              //what does Atan2 do?
                                              // get the distance between us
                                              //this was hard... but we did it!
            telegraphShadow.transform.rotation = newRotation;
            telegraphShadow.transform.position = new Vector2(Mathf.Cos(temp * Mathf.Deg2Rad), Mathf.Sin(temp * Mathf.Deg2Rad)) * HOPDISTANCE;
            telegraphShadow.GetComponent<SpriteRenderer>().enabled = true;
            yield return new WaitForSeconds(2);

            enemyRigidbody2D.linearVelocity = Vector2.zero;
            telegraphShadow.GetComponent<SpriteRenderer>().enabled = false;
            transform.position = new Vector2(Mathf.Cos(temp * Mathf.Deg2Rad), Mathf.Sin(temp * Mathf.Deg2Rad)) * HOPDISTANCE; //vector means direction and magnitude, but what do the cosine and sine have to do with that?
            enemyDirection *= -1;

        }

    }
    protected override IEnumerator Taunt()
    {
        StartCoroutine(SpinAround(360));
        yield return new WaitForSeconds(1);
        StartCoroutine(SpinAround(360));
        transform.position = new Vector2(-3, 2);
        yield return new WaitForSeconds(1);
        StartCoroutine(SpinAround(360));
        transform.position = new Vector2(3, -2);
        yield return new WaitForSeconds(1);
        StartCoroutine(SpinAround(360));
        transform.position = new Vector2(-3, -2);
        yield return new WaitForSeconds(1);
        StartCoroutine(SpinAround(360));
        transform.position = new Vector2(3, 2);
        yield return new WaitForSeconds(1);
        StartCoroutine(SpinAround(360));
        transform.position = Vector2.zero;
        canBeginBattle = true;
        StartCoroutine(BeginHopping());
        //we need a good one...
    }
    protected override void ChangePhase(int newPhase)
    {
        lastPhase = CurrentPhase;
        CurrentPhase = newPhase;
        StartCoroutine(PhaseChangeAnimation(CurrentPhase));

    }
    protected override IEnumerator PhaseChangeAnimation(int phase)
    {
        switch (phase)
        {
            case 1:
                StartCoroutine(SpinAround(360));
                yield return new WaitForSeconds(1.0f);
                break;
            case 2:
                Vector2 animationBeginPosition = transform.position;
                for (int i = 0; i < 10; i++)
                {
                    if (i % 2 == 0) //checks if even
                    {
                        transform.position = new Vector2(animationBeginPosition.x + 1, transform.position.y);
                    }
                    else //checks if odd
                    {
                        transform.position = new Vector2(animationBeginPosition.x - 1, transform.position.y);
                    }
                    yield return new WaitForSeconds(0.3f);
                    
                    
                }
                StartCoroutine(SpinAround(360));
                break;
        }
    }
    protected override void OnDamage(int damage, GameObject player)
    {
        EnemyHealth -= damage;
        StartCoroutine(DamageFlash());
        //if (EnemyHealth <= 0)
        //{
        //    BestowScore(player, damage * 2);
        //    Die();
        //}
        //else
        //{
        //    BestowScore(player, damage);
        //}
        CheckPhase(damage, player);

    }
    protected override void CheckPhase(int damage, GameObject player)
    {
        //this CheckPhase is built around the idea that the Electric Frog has 18 health
        if (EnemyHealth <= 0)
        {
            BestowScore(player, damage * 2);
            StopAllCoroutines();
            StartCoroutine(BeginDeath());
            return;
        }
        if(EnemyHealth <= (BASEENEMYHEALTH *0.3f) && CurrentPhase < 3)
        {

        }


        else if (lastPhase != CurrentPhase)
        {
            if ((EnemyHealth <= (BASEENEMYHEALTH * 0.6)))
            {
                if (EnemyHealth <= (BASEENEMYHEALTH * 0.3))
                {
                    Debug.Log("Third Phase");
                    attackCooldownDuration = 1;
                    BestowScore(player, damage);
                    ChangePhase(3);
                }
                else
                {
                    Debug.Log("Second Phase");
                    attackCooldownDuration = 5;
                    BestowScore(player, damage);
                    ChangePhase(2);
                }
            }
        } 
    }
    //not quite sure we need our own CheckPhase, actually
    protected override IEnumerator AttackCycle(int phase)
    {
        while (shouldAttack)
        {
            if (canBeginBattle)
            {
                ShootProjectile(myProjectiles[phase - 1], new Vector2(WHEREMYPROJECTILESSPAWN.x * enemyDirection, WHEREMYPROJECTILESSPAWN.y + transform.position.y));
            }

            yield return new WaitForSeconds(attackCooldownDuration);
        }
        Debug.Log("Attack Cycle Ended!");

    }
    protected IEnumerator BeginDeath()
    {
        
        for (int j = 0; j < 3; j++)
        {
            for (int i = 0; i <= 360; i++)
            {
                transform.rotation = Quaternion.Euler(0, 0, i);
                yield return null ;
            }
            yield return new WaitForSeconds(1);
        }
        Die();
    }
}
