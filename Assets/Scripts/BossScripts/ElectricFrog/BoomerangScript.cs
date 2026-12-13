using System.Collections;
using System.Runtime.CompilerServices;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class BoomerangScript : ProjectileScript
{
    private float distanceFromBirthThisProjectileReboundsAt = 3.5f;
    private Collider2D collider2D;
    private bool shallSpin = true;
    /*
     * there are two ways that this could be done: the object tracks where it was born and finds the distance from that,
     * or the object tracks how long it has gone and rebounds after a set limit of distance travelled
    */
    private int currentDirection = 1;
    private Vector2 birthPosition;
    private bool reboundable = true;
    void Start()
    {
        StartBehavior();
        StartCoroutine(SpinAroundForever(5, 0.01f));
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
        //speed *= direction;
        Flip(direction);
        currentDirection = direction; //say this were negative 1 (-1)
    }
    protected override void StartBehavior()
    {
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        collider2D = gameObject.GetComponent<Collider2D>();
        collider2D.excludeLayers = LayerMask.GetMask("Boss"); //woah
        
        birthPosition = transform.position;
    }
    private void TryRebound()
    {
        //Mathf.Abs(birthPosition.x - transform.position.x) is the distance from our starting position to our current one (x)
        //Mathf.Abs(birthPosition.y - transform.position.y) is the distance from our starting position to our current one (y)
        //d=Root(x^2+y^2)
        float distanceX = Mathf.Abs(birthPosition.x - transform.position.x);
        float distanceY = Mathf.Abs(birthPosition.y - transform.position.y);
        if ( Mathf.Sqrt((distanceX * distanceX)+(distanceY * distanceY)) >= distanceFromBirthThisProjectileReboundsAt && reboundable)
            //there is some hidden bug here where the positive is failing
        {
            Debug.Log($"Rebound! Distance: {Mathf.Sqrt((distanceX * distanceX) + (distanceY * distanceY))}");
            Flip(-1*currentDirection);
            Debug.Log(currentDirection);
            reboundable = false;
        }
    }
    protected override void BeFired() 
    {
        rigidbody2D.linearVelocityX = speed; //we are going to have to mod the fire...
        //when direction is -1, it does flip... but it keeps heading in its direction

    }
    protected override void Flip(int dir)
    {

        spriteRenderer.flipX = !(dir == 1);
        currentDirection = dir;
 
        speed = speed * -1; //silly me! I was multiplying by direction instead of just flipping
    }
    void Update()
    {
        UpdateBehavior();
    }
    private void FixedUpdate()
    {
        TryRebound();
    }
    private IEnumerator SpinAroundForever(int step, float interstepWait)
    {
        while (shallSpin)
        {
            transform.rotation = Quaternion.Euler(0,0, transform.rotation.eulerAngles.z + step);
            yield return new WaitForSeconds(interstepWait);
        }
    }
}
