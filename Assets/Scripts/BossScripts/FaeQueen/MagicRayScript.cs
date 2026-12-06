using UnityEngine;

public class MagicRayScript : ProjectileScript
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DAMAGE = 1;

    }
    protected override void StartBehavior()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }
    protected override void BeFired()
    {
        
    }
    public override void OnBirth(int direction)
    {
        StartBehavior();
        speed *= direction;
        Flip(direction);
        Launch(direction);
    }
    protected override void Launch(int direction)
    {
        //we don't need to do anything!
    }

}
