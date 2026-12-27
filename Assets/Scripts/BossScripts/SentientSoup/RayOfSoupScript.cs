using UnityEngine;

public class RayOfSoupScript : ProjectileScript
{
    protected override void StartBehavior()
    {
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        UpdateBehavior();
    }
    protected override void UpdateBehavior()
    {
        //how do we grab our creator to follow them?
    }
    public override void OnBirth(int direction, GameObject summoner)
    {
        StartBehavior();
        speed *= direction;
        Flip(direction);
    }
}
