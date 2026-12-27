using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BallScript : MonoBehaviour
{
    private GameManagerScript GAME;
    [SerializeField] private int ballSpeed = 6;
    private int MAXBALLSPEED = 12;
    private int MINBALLSPEED = 5;
    private Rigidbody2D ballRigidbody2D;
    private SpriteRenderer ballSpriteRenderer;
    public GameObject playerWhoWasLastHit;
    [SerializeField] private int ballDamage = 1;
    public bool isInLobby = true;
    public int BallDamage { get { return ballDamage; } private set { ballDamage = value; } }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        ConnectReferences();
        isInLobby = true;
        ballSpriteRenderer.color = Color.red; 
    }
    void Update()
    {
        //normalized is REALLY helpful for getting direction, actually
        //the ball isn't working! its getting glued! it refuses to bounce!
        //its something wrong when get current speed is 0

        if(GetCurrentSpeed() < MINBALLSPEED && isInLobby != true)
        {
            ballRigidbody2D.linearVelocity = new Vector2(ballRigidbody2D.linearVelocity.normalized.x * MINBALLSPEED, ballRigidbody2D.linearVelocity.normalized.y * MINBALLSPEED);
            //normalized is just direction
            //linearVelocity is direction AND magnitude (speed)
        }
        if (GetCurrentSpeed() > MAXBALLSPEED)
        {
            ballRigidbody2D.linearVelocity = new Vector2(ballRigidbody2D.linearVelocity.normalized.x * MAXBALLSPEED, ballRigidbody2D.linearVelocity.normalized.y * MINBALLSPEED);
        }
        if (ballSpriteRenderer.color == Color.clear)
        {
            ballSpriteRenderer.color = Color.white;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        if (collision2D.gameObject.CompareTag("Player"))
        {
            playerWhoWasLastHit = collision2D.gameObject;
            ballSpriteRenderer.color = playerWhoWasLastHit.GetComponent<PlayerScript>().PlayerTint;
        }
        if (collision2D.gameObject.CompareTag("WeaponTag"))
        {
            playerWhoWasLastHit = collision2D.gameObject.GetComponent<WeaponScript>().MyPlayer; //right here it fails?
            ballSpriteRenderer.color = playerWhoWasLastHit.GetComponent<PlayerScript>().PlayerTint;
        }
    }
    private void ConnectReferences()
    {
        ballRigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        ballSpriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        GAME = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>();
        BossScript.OnSpeedUpBall += IncreaseSpeed;
        PowerupScript.OnCollectPowerup += CollectPowerup;
        GAME.OnGameOver += EndGameCleanup;
        GAME.OnNewGame += NewGameSetup;
    }
    public void NewGameSetup()
    {
        isInLobby = false;
        transform.position = Vector2.zero;
        ballRigidbody2D.linearVelocity = new Vector2(-ballSpeed, -ballSpeed);

    }
    private void EndGameCleanup(GameManagerScript.WinCondition a) //because a is useless
    {
        isInLobby = true;
        ballRigidbody2D.linearVelocity = Vector2.zero;
        transform.position = new Vector2(20, 20); //we go off screen
    }
    private void IncreaseSpeed(float speedIncrease)
    {
        ballRigidbody2D.linearVelocity *= speedIncrease;
    }
    
    private void OnDestroy()
    {
        BossScript.OnSpeedUpBall -= IncreaseSpeed;
        PowerupScript.OnCollectPowerup -= CollectPowerup;
        GAME.OnNewGame -= NewGameSetup;
    }
    private float GetCurrentSpeed()
    {
        float x, y, speed;
        x = ballRigidbody2D.linearVelocityX;
        y = ballRigidbody2D.linearVelocityY;
        speed = Mathf.Sqrt((x * x) + (y * y)); //ily pythagoras
        return speed;
    }
    private void CollectPowerup(float duration, int damageBoost, float speedMultiplier)
    {
        StartCoroutine(ActivePowerup(duration, damageBoost, speedMultiplier));
    }
    private IEnumerator ActivePowerup(float dur, int dmg, float spe)
    {
        IncreaseSpeed(spe);
        BallDamage += dmg;
        yield return new WaitForSeconds(dur);
        IncreaseSpeed((1/spe)); //woah! math! this should just reverse the speed boost given
        BallDamage -= dmg;
    }
    [ContextMenu("Modify Ball Speed to create softlock")] void ForceSoftlock()
    {
        transform.position = new Vector2(transform.position.x, 4.9f);
        ballRigidbody2D.linearVelocityX = 5;
        ballRigidbody2D.linearVelocityY = 0;
    }
    [ContextMenu("Go away to clear field for debugging")] void GoAway()
    {
        ballRigidbody2D.linearVelocity = Vector3.zero;
        transform.position = new Vector2(0, 20);
    }
    [ContextMenu("Return to test field for debugging")] void ImSorryComeBackPlease()
    {
        transform.position = Vector2.zero;
        ballRigidbody2D.linearVelocity = new Vector2(1, 1);
    }
}
