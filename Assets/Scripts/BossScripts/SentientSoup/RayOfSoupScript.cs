using UnityEngine;

public class RayOfSoupScript : ProjectileScript
{
    GameObject mySummoner;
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
        transform.position = mySummoner.transform.position;
    }
    public override void OnBirth(int direction, GameObject summoner)
    {
        StartBehavior();
        mySummoner = summoner;
        speed *= direction;
        Flip(direction);
    }
}
