using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class MagicBallScript : ProjectileScript
{
    private int whatIThinkDirectionIs;
    private void Start()
    {
        StartBehavior();
    }
    private void Update()
    {

    }
    protected override void StartBehavior()
    {
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        speed = 3;
    }
    public override void OnBirth(int direction)
    {
        StartBehavior();
        speed *= direction;
        whatIThinkDirectionIs = direction;
        Flip(direction);

        Launch(whatIThinkDirectionIs);
    }
    
    protected override void BeFired()
    {
        rigidbody2D.linearVelocityX = speed; 
    }
    protected override void Launch(int dir)
    {
        rigidbody2D.linearVelocity = new Vector2(speed, speed);
    }
}
