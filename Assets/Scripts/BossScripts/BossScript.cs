using UnityEngine;

using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEditor.ShaderGraph;

public class BossScript : MonoBehaviour
{
    protected float snapDistance = 0.1f;
    protected int enemySpeed = 1;
    protected int enemyDirection = 1;
    public int EnemyDirection { get { return enemyDirection; } protected set { enemyDirection = value; } }
    protected Vector3 enemyOriginalScale;
    protected Color enemyOriginalColor;
    protected int scoreThisEnemyBestows = 100;
    
    //This ^ is score PER HIT
    protected int lastPhase;
    protected Vector2 enemySpawnLocation = new Vector2(0, 3);
    protected bool canBeginBattle = false;

    protected bool shouldAttack = true;
    protected float attackCooldownDuration = 10f;
    protected Vector2 WHEREMYPROJECTILESSPAWN;
    [SerializeField] protected GameObject[] myProjectiles;
    //I can't serializeField a protected GameObject[] myProjectiles;
    protected int BASEENEMYHEALTH = 10;
    public int EnemyHealth { get; protected set; } = 10;
    protected Rigidbody2D enemyRigidbody2D;
    protected SpriteRenderer enemySpriteRenderer;
    
    public delegate void SpeedUpBallAction(float byHowMuch);
    public static SpeedUpBallAction OnSpeedUpBall;
    public delegate void BestowScoreAction(int howmuch, GameObject toWho);
    public static BestowScoreAction OnBestowScore;
    public delegate void GameHasBeenWon(GameManagerScript.WinCondition winOrLose); //LOSE, NONE, WIN
    public static GameHasBeenWon OnGameHasBeenWon;
    public delegate void BestowWeaponAction(int weaponIndex, GameObject intendedRecipient);
    public static BestowWeaponAction OnBestowWeapon;
   
    protected float ballSpeedIncrease = 1.06f;
    protected int currentPhase; //never call this directly
    public int CurrentPhase //I wasn't sure to have the phase change here or have a special function
    
    {
        get 
        {
            return currentPhase; 
        }
        protected set
        { 
            currentPhase = value; 
        } 
    } //I wasn't sure to have the phase change here or have a special function

    //should everything be protected??
    protected GameManagerScript GAME;
    public delegate GameManagerScript.Difficulty GetCurrentDifficulty();
    public static GetCurrentDifficulty OnGetCurrentDifficulty;
    protected GameManagerScript.Difficulty currentDifficulty;
    protected float cooldownModifier = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartBehavior();
    }
    protected virtual void StartBehavior()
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
        SetDifficultyDependentValues(OnGetCurrentDifficulty.Invoke());
    }
    
    void Update()
    {
        UpdateBehavior();
    }
    protected void SetDifficultyDependentValues(GameManagerScript.Difficulty difficulty)
    {
        currentDifficulty = difficulty;
        switch ((int)difficulty)
        {
            case 0:
                break;
            case 1:
                //Easy
                BASEENEMYHEALTH = (int)Mathf.Floor(BASEENEMYHEALTH * 0.5f);
                cooldownModifier = 1.25f;
                enemySpeed = (int)Mathf.Ceil(enemySpeed * 0.75f);
                //DEBUG
                enemySpriteRenderer.color = Color.red;
                //DEBUG
                break;
            case 2:
                //Hard
                BASEENEMYHEALTH = (int)Mathf.Ceil(BASEENEMYHEALTH * 1.5f);
                cooldownModifier = 0.75f; //should be able to shoot 25% faster
                enemySpeed = (int)Mathf.Ceil(enemySpeed * 1.25f);
                break;
            case 3:
                //Secret
                BASEENEMYHEALTH = (int)Mathf.Ceil(BASEENEMYHEALTH * 3);
                cooldownModifier = 0.5f;
                enemySpeed = (int)Mathf.Ceil(enemySpeed * 1.75f);
                //DEBUG
                enemySpriteRenderer.color = Color.purple;
                //DEBUG
                break;
        }
        if (BASEENEMYHEALTH == 0)
        {
            //no
            BASEENEMYHEALTH = 1;
        }
        if (enemySpeed == 0)
        {
            enemySpeed = 1;
        }
        
        attackCooldownDuration *= cooldownModifier;
        EnemyHealth = BASEENEMYHEALTH;
    }
    protected IEnumerator SpinAround(int totalDegrees)
    {
        //we'll assume a spin will last 0.5f seconds
        //we are going to, shocker, spin around
        float elapsed = 0f;
        while (elapsed < 0.5f)
        {
            elapsed += Time.deltaTime;
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, totalDegrees, elapsed / 0.5f));
            yield return null;
        }
        transform.rotation = Quaternion.Euler(0, 0, totalDegrees);
    }
    protected virtual void UpdateBehavior()
    {
        MovementBehavior();
        if (transform.position.x != 0)
        {
            StartCoroutine(ReturnToCenter()); //expensive?
        }
        else
        {
            StopCoroutine(ReturnToCenter());
        }
    }
    protected virtual void MovementBehavior()
    {
        enemyRigidbody2D.linearVelocityY = enemySpeed * enemyDirection;
    }
    protected virtual void ConnectReferences() //why make this virtual? I have a spidey sense
    {
        enemyRigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        enemySpriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        enemyOriginalColor = enemySpriteRenderer.color;
    }
    protected void TurnAround()
    {

        enemyDirection *= -1;
        enemySpriteRenderer.flipX = !enemySpriteRenderer.flipX; //so it'll flip!
    }
    protected virtual void Die()
    {
        Debug.Log($"{gameObject.name} is dead!");
        OnGameHasBeenWon?.Invoke(GameManagerScript.WinCondition.WIN);
        Destroy(gameObject);
    }
    protected virtual IEnumerator AttackCycle(int phase)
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
    protected IEnumerator ReturnToCenter()
    {
        /* so this is going to begin stepping the boss back to the middle of the screen. The idea is that it is going to hit the ball 
           after being struck and try to pathfind back to the centre ( i love mixing british and american spellings) */
        while ((transform.position.x != 0) ) //while we aren't in the middle and not within snap distance
        {
            if (Mathf.Abs(0 - transform.position.x) > snapDistance)
            {
                transform.position = new Vector2(0, transform.position.y);
                break;
            }
            transform.position = Vector2.MoveTowards(transform.position, new Vector2(0, transform.position.y), enemySpeed); //moves us toward the center
            yield return null;
        }
        
    }
    protected virtual IEnumerator Taunt()
    {
        yield return new WaitForSeconds(1);
        transform.localScale = new Vector3(enemyOriginalScale.x * 1.5f, enemyOriginalScale.y * 1.5f);
        yield return new WaitForSeconds(2);
        transform.localScale = enemyOriginalScale;
        canBeginBattle = true;
    }
    protected IEnumerator DamageFlash()
    {
        enemySpriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        enemySpriteRenderer.color = enemyOriginalColor;
    }
    protected virtual void OnDamage(int damage, GameObject player)
    {
        EnemyHealth -= damage;
        StartCoroutine(DamageFlash());
        
        CheckPhase(damage, player);

        
    }
    protected void BestowScore(GameObject playerToGive, int damage)
    {
        Debug.Log("I'm trying to bestow score");
        OnBestowScore.Invoke(scoreThisEnemyBestows * damage, playerToGive);
    }
    protected void BestowWeaponToAllPlayers(int index)
    {
        for (int i = 0; i < GAME.players.Length; i++)
        {
            if (GAME.players[i].GetComponent<PlayerScript>().myAvailableWeapons.Contains(GameManagerScript.allWeaponsInGame[index].name))
            {
                //if the current player's availabe weapon include this weapon
                continue;
            }
            else 
            {
                OnBestowWeapon.Invoke(index, GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().players[i]);
            }
            
        }
    }
    protected virtual void ShootProjectile(GameObject projectile, Vector2 at)
    {
        Debug.Log($"Spawned {projectile} at {at}");
        GameObject newProjectile = Instantiate(projectile, at, Quaternion.identity);
        newProjectile.GetComponent<ProjectileScript>().OnBirth(enemyDirection, gameObject);

    }
    protected virtual void ChangePhase(int newPhase)
    {
        CurrentPhase = newPhase;
        Debug.Log($"Phase Change: {CurrentPhase}");
        StartCoroutine(PhaseChangeAnimation(CurrentPhase));
    }
    protected virtual IEnumerator PhaseChangeAnimation(int phase)
    {
        switch (phase)
        {
            case 1:
                yield return new WaitForSeconds(1.0f);
                break;
        }

    }
    protected Vector2 GenerateRandomSpawnLocation()
    {
        //gotta generate a random spot for the boss to spawn
        //4 to -4
        int randomY = 0;
        while (randomY == 0 || Mathf.Abs(randomY) == 1 )
        {
            randomY = Random.Range(-4, 4);
            //if You pass integers, then max is exclusive. Otherwise, max is inclusive
        }
        return new Vector2(0, randomY);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        BossCollisionBehavior(collision);
    }
    protected void BossCollisionBehavior(Collision2D collision)
    {
        TurnAround();
        if (collision.gameObject.CompareTag("BallTag"))
        {
            OnDamage(collision.gameObject.GetComponent<BallScript>().BallDamage, collision.gameObject.GetComponent<BallScript>().playerWhoWasLastHit);
            OnSpeedUpBall.Invoke(ballSpeedIncrease);
        }
        if (collision.gameObject.CompareTag("WeaponTag"))
        {
            OnDamage((int)collision.gameObject.GetComponent<WeaponScript>().WeaponDamage, collision.gameObject.GetComponent<WeaponScript>().MyPlayer);
        }
    }
    [ContextMenu("TriggerSecondPhase")]protected void DamageToSecondPhase()
    {
        OnDamage(BASEENEMYHEALTH/2, GameObject.FindGameObjectsWithTag("Player")[0]);
    }
    protected virtual void CheckPhase(int damage, GameObject player)
    {
        Debug.Log("Running Check Phase");

        if (EnemyHealth <= 0)
        {
            BestowScore(player, damage * 2);
            Die();
        }
        else
        {
            BestowScore(player, damage);
            if ((EnemyHealth <= (BASEENEMYHEALTH / 2)))
            {
                if (EnemyHealth <= (BASEENEMYHEALTH / 3))
                {
                    Debug.Log($"Third Phase; Enemy Health = {EnemyHealth} and the prerequisite to be less than is {BASEENEMYHEALTH/ 3}");
                    ChangePhase(3);
                }
                else
                {
                    Debug.Log($"Second Phase; Enemy Health = {EnemyHealth} and the prerequisite to be less than is {BASEENEMYHEALTH / 2}");
                    ChangePhase(2);
                }
            } //time for overload...
        }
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
}
