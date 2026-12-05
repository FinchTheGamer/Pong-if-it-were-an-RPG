using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
    private Rigidbody2D rigidbody2D;
    private SpriteRenderer spriteRenderer;
    private const int DAMAGE = 2; //temp
    protected int speed = 5;
    public delegate void DamagePlayerFromBossAttack(int damageToBeDealt);
    public static DamagePlayerFromBossAttack OnDamagePlayerFromBossAttack;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }
    private void Update()
    {
        BeFired();
    }
    protected void BeFired()
    {
        rigidbody2D.linearVelocityX = speed; //we are going to have to mod the fire...
    }
    protected void Hit(GameObject who)
    {
        GoalScript.OnDamagePlayer.Invoke(DAMAGE * -1, who);
    }
    public virtual void OnBirth(int direction) //my own custom birth that can take stuff
    {
        speed *= direction;
        Flip(direction);
    }
    protected void Flip(int dir)
    {
        spriteRenderer.flipX = (dir == 1);
    }
    protected virtual void CollisionBehavior(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Hit(collision.gameObject);
        }
        Destroy(gameObject);
        //why on earth can we call static events from OTHER SCRIPTS //hilarious nevertheless
    }
    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        CollisionBehavior(collision2D);
    }
}
