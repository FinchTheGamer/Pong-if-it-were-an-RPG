using System.Collections;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.Android;

public class SentientSoupScript : BossScript
{
    int maxRaysOnscreen = 1;
    int currentRaysOnScreen = 0;
    protected override void StartBehavior()
    {
        GAME = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>();
        enemyOriginalScale = transform.localScale;
        enemySpawnLocation = GenerateRandomSpawnLocation();
        enemySpeed = 2;
        WHEREMYPROJECTILESSPAWN = new Vector2(3, 0); //RISKY RISKY RISKY RISKY?
        transform.position = enemySpawnLocation;
        ConnectReferences();
        StartCoroutine(Taunt());
        StartCoroutine(AttackCycle(1)); //phase isn't used for now
        CurrentPhase = 1;
        if (Random.Range(0, 2) == 0)
        {
            TurnAround();
        }
        else
        {
            TurnAround();
        }
        SetDifficultyDependentValues(OnGetCurrentDifficulty.Invoke());
        StartCoroutine(GameManagerScript.MoveInCirclesForever(gameObject, enemyDirection, enemySpeed, Vector2.zero, 2));
    }
    protected override void UpdateBehavior()
    {
        
    }

    protected override IEnumerator Taunt()
    {
        yield return new WaitForSeconds(1);
        transform.localScale = new Vector3(enemyOriginalScale.x * 1.5f, enemyOriginalScale.y * 1.5f);
        yield return new WaitForSeconds(2);
        transform.localScale = enemyOriginalScale;
        canBeginBattle = true;
    }
    protected override IEnumerator AttackCycle(int phase)
    {
        while (shouldAttack)
        {
            if (canBeginBattle)
            {

                StartCoroutine(Attack(phase));
            }

            yield return new WaitForSeconds(attackCooldownDuration);
        }
    }
    protected IEnumerator Attack(int phase)
    {
        Debug.Log($"Phase: {phase}");
        switch (phase)
        {
            case 0:
                yield return null;
                break;
            case 1:
                Vector3 middleProjectileLocation = new Vector2(WHEREMYPROJECTILESSPAWN.x * enemyDirection, WHEREMYPROJECTILESSPAWN.y + transform.position.y);
                
                ShootProjectile(myProjectiles[phase - 1], new Vector2(middleProjectileLocation.x, middleProjectileLocation.y));
                
                if (WHEREMYPROJECTILESSPAWN.y + 1 < 5)
                {
                    ShootProjectile(myProjectiles[phase - 1], new Vector2(middleProjectileLocation.x, middleProjectileLocation.y + 1));
                    
                }
                if (WHEREMYPROJECTILESSPAWN.y -1 > -5)
                {
                    ShootProjectile(myProjectiles[phase - 1], new Vector2(middleProjectileLocation.x, middleProjectileLocation.y - 1));
                }
                yield return null;
                break;
            case 2:
                ShootProjectile(myProjectiles[phase - 1], new Vector2(WHEREMYPROJECTILESSPAWN.x * enemyDirection, WHEREMYPROJECTILESSPAWN.y + transform.position.y));
                yield return null;
                break;
            case 3:
                if (currentRaysOnScreen < maxRaysOnscreen)
                {
                    ShootProjectile(myProjectiles[phase - 1], new Vector2(WHEREMYPROJECTILESSPAWN.x * enemyDirection, WHEREMYPROJECTILESSPAWN.y + transform.position.y));
                    currentRaysOnScreen++;
                }
                yield return null;
                break;
        }
    }
    protected override void ChangePhase(int newPhase)
    {
        CurrentPhase = newPhase;
        Debug.Log($"Phase Change: {CurrentPhase}");
        StartCoroutine(PhaseChangeAnimation(CurrentPhase));
        StopCoroutine(Attack(CurrentPhase));
        StartCoroutine(Attack(CurrentPhase));
    }
    protected override void CheckPhase(int damage, GameObject player)
    {
        Debug.Log("Running Check Phase");

        if (EnemyHealth <= 0)
        {
            BestowScore(player, damage * 2);
            BestowWeaponToAllPlayers(2);
            Die();
        }
        else
        {
            BestowScore(player, damage);
            if ((EnemyHealth <= (BASEENEMYHEALTH / 2)))
            {
                if (EnemyHealth <= (BASEENEMYHEALTH / 3))
                {

                    ChangePhase(3);
                }
                else
                {

                    ChangePhase(2);
                }
            } 
        }
    }
}

