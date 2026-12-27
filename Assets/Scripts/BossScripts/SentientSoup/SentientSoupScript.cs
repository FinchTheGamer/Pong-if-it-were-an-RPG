using System.Collections;
using UnityEngine;
using UnityEngine.Android;

public class SentientSoupScript : BossScript
{
    protected override void StartBehavior()
    {
        GAME = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>();
        enemyOriginalScale = transform.localScale;
        enemySpawnLocation = GenerateRandomSpawnLocation();
        WHEREMYPROJECTILESSPAWN = new Vector2(2, 0); //RISKY RISKY RISKY RISKY?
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
    }
    protected override IEnumerator Taunt()
    {
        yield return new WaitForSeconds(1);s
        transform.localScale = new Vector3(enemyOriginalScale.x * 1.5f, enemyOriginalScale.y * 1.5f);
        yield return new WaitForSeconds(2);
        transform.localScale = enemyOriginalScale;
        canBeginBattle = true;
    }
}
