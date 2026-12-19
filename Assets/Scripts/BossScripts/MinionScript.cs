using UnityEngine;

public class MinionScript : ProjectileScript
{
    protected GameObject playerToHunt;
    void Start()
    {
        StartBehavior();
    }
    protected override void StartBehavior()
    {
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        GameObject[] playersList = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().players;
        playerToHunt = playersList[Random.Range(0, playersList.Length)]; //grabs a random player
    }
    private void Update()
    {
        UpdateBehavior();
    }
    protected override void UpdateBehavior()
    {
        base.UpdateBehavior();
    }

    // do we make it find the nearest player and search? Or do we have it pick a random player and just hunt them?
    protected override void BeFired()
    {
        //rigidbody2D.linearVelocityX = speed;
        transform.position = Vector3.MoveTowards(transform.position, playerToHunt.transform.position, speed);
    }
}
