using System.Runtime.CompilerServices;
using UnityEngine;

public class BoomerangScript : ProjectileScript
{
    private int distanceFromBirthThisProjectileReboundsAt = 3;
    private SpriteRenderer spriteRenderer;
    private int currentDirection = 1;
    private Vector2 birthPosition;
    void Start()
    {
        StartBehavior();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        Debug.Log(spriteRenderer);
    }
    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        base.CollisionBehavior(collision2D);
    }
    //how are we going to flip it...
    public override void OnBirth(int direction)
    {
        StartBehavior();
        speed *= direction;
        Flip(direction);
        currentDirection = direction;
    }
    protected override void StartBehavior()
    {
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        birthPosition = transform.position;
    }
    private void TryRebound()
    {
        //Mathf.Abs(birthPosition.x - transform.position.x) is the distance from our starting position to our current one (x)
        //Mathf.Abs(birthPosition.y - transform.position.y) is the distance from our starting position to our current one (y)
        //d=Root(x^2+y^2)
        float distanceX = Mathf.Abs(birthPosition.x - transform.position.x);
        float distanceY = Mathf.Abs(birthPosition.y - transform.position.y);
        Debug.Log($"X: {distanceX} Y: {distanceY} Distance: {Mathf.Sqrt((distanceX * distanceX) + (distanceY * distanceY))}");
        if ( Mathf.Sqrt((distanceX * distanceX)+(distanceY * distanceY)) >= distanceFromBirthThisProjectileReboundsAt)
        {
            Debug.Log("Rebound!");
            Flip(currentDirection);
        }
    }
    protected override void BeFired()
    {
        rigidbody2D.linearVelocityX = speed; //we are going to have to mod the fire...
    }
    protected override void Flip(int dir)
    {
        spriteRenderer.flipX = !(dir == 1);
        currentDirection = dir;
    }
    void Update()
    {
        UpdateBehavior();
    }
    private void FixedUpdate()
    {
        TryRebound();
    }
}
