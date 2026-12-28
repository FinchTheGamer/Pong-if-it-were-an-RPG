using UnityEngine;

public class RayOfSoupScript : ProjectileScript
{
    GameObject mySummoner;
    BossScript mySummonerScript;
    public delegate void UpdateProjectilesOnScreenCountAction();
    public static UpdateProjectilesOnScreenCountAction OnUpdateProjectilesOnScreenCount;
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
        if (mySummoner != null)
        {
            transform.position = new Vector3(mySummoner.transform.position.x + (4 * mySummonerScript.EnemyDirection), mySummoner.transform.position.y);
        }
        
    }
    public override void OnBirth(int direction, GameObject summoner)
    {
        StartBehavior();
        mySummoner = summoner;
        mySummonerScript = summoner.GetComponent<BossScript>();
        originalColor = gameObject.GetComponent<SpriteRenderer>().color;
        speed *= direction;
        lifespan = 1.5f;
        Flip(direction);
        //StartCoroutine()
        StartCoroutine(Telegraph());
    }
    protected override void CollisionBehavior(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Hit(collision.gameObject);
        }
    }
    private void OnDestroy()
    {
        OnUpdateProjectilesOnScreenCount?.Invoke();
    }
}
