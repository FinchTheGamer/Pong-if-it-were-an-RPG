using System.Collections;
using UnityEngine;

public class ElectricFrogScript : BossScript
{
    void Start()
    {
        StartBehavior();
    }
    protected override void StartBehavior()
    {
        enemySpawnLocation = GenerateRandomSpawnLocation();
        WHEREMYPROJECTILESSPAWN = new Vector2(2, 0);
        transform.position = enemySpawnLocation;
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
        MovementBehavior();
        if (transform.position.x != 0)
        {
            StartCoroutine(ReturnToCenter());
        }
        else
        {
            StopCoroutine(ReturnToCenter());
        }
    }
    protected override void MovementBehavior()
    {
        enemyRigidbody2D.linearVelocityY = enemySpeed * enemyDirection; //why not a movement?
    }
    protected override IEnumerator Taunt()
    {
        yield return new WaitForSeconds(1);
        transform.localScale = new Vector3(1, 1);
        yield return new WaitForSeconds(1);
        transform.localScale = new Vector2(0.5f, 0.5f);
        canBeginBattle = true;
        //we need a good one...
    }
}
