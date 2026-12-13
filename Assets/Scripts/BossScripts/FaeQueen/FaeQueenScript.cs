using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class FaeQueenScript : BossScript
{
    
    protected override IEnumerator Taunt()
    {
        yield return new WaitForSeconds(1);
        transform.localScale = new Vector3(1, 1);
        StartCoroutine(SpinAround(360));
        yield return new WaitForSeconds(1);
        transform.localScale = new Vector3(0.5f, 0.5f);
        canBeginBattle = true;
    }

    void Start()
    {
        StartBehavior();
        BASEENEMYHEALTH = EnemyHealth;
        CurrentPhase = 1;
    }
    void Update()
    {
        UpdateBehavior();
    }
    protected override void Die()
    {
        OnGameHasBeenWon?.Invoke(GameManagerScript.WinCondition.WIN);
        Destroy(gameObject);
    }
    protected override void UpdateBehavior()
    {
        base.UpdateBehavior();
    }
    protected override void StartBehavior()
    {
        attackCooldownDuration = 5f;
        enemySpawnLocation = GenerateRandomSpawnLocation();
        WHEREMYPROJECTILESSPAWN = new Vector2(2, 0); //RISKY RISKY RISKY RISKY?
        transform.position = enemySpawnLocation;
        CurrentPhase = 1;
        ConnectReferences();
        StartCoroutine(Taunt());
        StartCoroutine(AttackCycle(CurrentPhase)); //phase isn't used for now
        if (Random.Range(0, 2) == 0)
        {
            TurnAround();
        }
        else
        {
            TurnAround();
        }
    }
    protected override IEnumerator AttackCycle(int phase)
    {
        while (shouldAttack)
        {
            if (canBeginBattle)
            {
                ShootProjectile(myProjectiles[CurrentPhase - 1], new Vector2(WHEREMYPROJECTILESSPAWN.x * enemyDirection, WHEREMYPROJECTILESSPAWN.y + transform.position.y));
            }

            yield return new WaitForSeconds(attackCooldownDuration);
        }
    }
    protected override void OnDamage(int damage, GameObject player)
    {
        EnemyHealth -= damage;
        StartCoroutine(DamageFlash());
        //all of the following if statement could probably be improved upon
        CheckPhase(damage, player);


    }
    protected virtual void CheckPhase(int damage, GameObject player)
    {
        if (EnemyHealth <= 0)
        {
            BestowScore(player, damage * 2);
            Die();
        }
        else if ((EnemyHealth <= (BASEENEMYHEALTH / 2)))
        {
            if (EnemyHealth <= (BASEENEMYHEALTH / 3))
            {
                Debug.Log("Third Phase");
                BestowScore(player, damage);
                ChangePhase(3);
            }
            else
            {
                Debug.Log("Second Phase");
                BestowScore(player, damage);
                ChangePhase(2);
            }
        } //time for overload...
    }
    protected virtual void CheckPhase(int damage) //this overload doesn't award score
    {
        if (EnemyHealth <= 0)
        {
            Die();
        }
        else if ((EnemyHealth <= (BASEENEMYHEALTH / 2)))
        {
            if (EnemyHealth <= (BASEENEMYHEALTH / 3))
            {
                Debug.Log("Third Phase");

                ChangePhase(3);
            }
            else
            {
                Debug.Log("Second Phase");

                ChangePhase(2);
            }
        }

    }

    protected override void ShootProjectile(GameObject projectile, Vector2 at)
    {
            GameObject newProjectile = Instantiate(projectile, at, Quaternion.identity);
            newProjectile.GetComponent<ProjectileScript>().OnBirth(enemyDirection);
    }
    protected override void ChangePhase(int newPhase)
    {
        base.ChangePhase(newPhase);
        attackCooldownDuration = 3;
        StartCoroutine(Taunt());
    }
}
