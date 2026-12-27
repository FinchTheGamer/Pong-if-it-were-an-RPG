using System.Collections;
using UnityEngine;

public class Key_Projectile_Script : ProjectileScript
{
    private Vector2 targetPosition;
    private float startingYValue;
    void Start()
    {
        StartBehavior();
    }
    void Update()
    {
        this.UpdateBehavior(); //is this... is t his working?
    }
    public override void OnBirth(int direction, GameObject summoner)
    {
        StartBehavior();
        speed *= direction;
        Flip(direction);
    }
    
    protected override void UpdateBehavior()
    {
        BeFired();
    }
    protected override void StartBehavior()
    {
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        startingYValue = transform.position.y;
        speed = 4;
        Debug.Log($"spriteRenderer = {spriteRenderer}");
        StartCoroutine(floatInSineWave());
    }
    protected override void BeFired()
    {
        rigidbody2D.linearVelocityX = speed;
        


    }
    protected override void Flip(int dir)
    {
        Debug.Log($"spriteRenderer = {spriteRenderer}; dir = {dir} !(dir == 1) = {!(dir == 1)}");
        //spriteRenderer is null???
        spriteRenderer.flipX = !(dir == 1);
    }
    private IEnumerator floatInSineWave()
    {
        while (true)
        {
            transform.position = new Vector2(transform.position.x, (startingYValue + (2*Mathf.Sin(2*Time.time)) ) ); //this is running all the time!
            yield return null;
        }
    }
}
