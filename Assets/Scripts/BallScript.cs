using UnityEngine;

public class BallScript : MonoBehaviour
{
    [SerializeField] private int ballSpeed = 6;
    private Rigidbody2D ballRigidbody2D;
    private SpriteRenderer ballSpriteRenderer;
    private GameObject playerWhoWasLastHit;
    public int BallDamage { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ConnectReferences();
        NewGameSetup();
        ballSpriteRenderer.color = Color.red;
    }
    void Update()
    {
        if (GetCurrentSpeed() <= ballSpeed - 1 )
        {
            ballRigidbody2D.linearVelocity *= 1.06f;
        }
        Debug.Log(ballSpriteRenderer.color);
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
    }
    private void ConnectReferences()
    {
        ballRigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        ballSpriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        BossScript.OnSpeedUpBall += IncreaseSpeed;
    }
    public void NewGameSetup()
    {
        transform.position = Vector2.zero;
        ballRigidbody2D.linearVelocity = new Vector2(ballSpeed, ballSpeed);
    }
    private void IncreaseSpeed(float speedIncrease)
    {
        ballRigidbody2D.linearVelocity *= speedIncrease;
    }
    private void OnDestroy()
    {
        BossScript.OnSpeedUpBall -= IncreaseSpeed;
    }
    private float GetCurrentSpeed()
    {
        float x, y, speed;
        x = ballRigidbody2D.linearVelocityX;
        y = ballRigidbody2D.linearVelocityY;
        speed = Mathf.Sqrt((x * x) + (y * y)); //ily pythagoras
        return speed;
    }
}
