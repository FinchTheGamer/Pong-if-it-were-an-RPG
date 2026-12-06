using UnityEngine;

public class Key_Projectile_Script : ProjectileScript
{
    private Vector2 targetPosition;
    void Start()
    {
        StartBehavior();
    }
    void Update()
    {
        UpdateBehavior();
    }
    public override void OnBirth(int direction)
    {
        speed *= direction;
        Flip(direction);
    }
    protected override void BeFired()
    {
        rigidbody2D.linearVelocityX = speed;
        rigidbody2D.linearVelocityY = Mathf.Sin(Time.deltaTime);
    }
}
