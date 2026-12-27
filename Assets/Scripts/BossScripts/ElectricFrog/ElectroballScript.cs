using UnityEngine;

public class ElectroballScript : ProjectileScript
{
    float sin;
    Vector2 originalScale;
    float minimumScaleXorY = 2;
    void Start()
    {
        StartBehavior();
    }
    protected override void StartBehavior()
    {
        originalScale = transform.localScale;
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        UpdateBehavior();
    }
    protected override void UpdateBehavior()
    {
        sin = Mathf.Sin(Time.time);
        transform.localScale = new Vector2(Mathf.Abs(sin * originalScale.x) + minimumScaleXorY, Mathf.Abs(sin * originalScale.y) + minimumScaleXorY);
        //hey! this is kind of like what I wrote in powerup!
        
    }
    public override void OnBirth(int direction, GameObject summoner)
    {
        StartBehavior();
        speed *= direction;
        Flip(direction);
        Launch(direction);
    }
    protected override void Launch(int direction)
    {
        rigidbody2D.linearVelocity = new Vector2(speed, speed);
    }
    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        CollisionBehavior(collision2D);
    }
    protected override void CollisionBehavior(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Hit(collision.gameObject);
            Destroy(gameObject);
        }
    }
   
}
