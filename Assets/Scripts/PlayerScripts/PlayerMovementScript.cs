using System.Collections;
using NUnit.Framework.Constraints;
using UnityEngine;

public class PlayerMovementScript : MonoBehaviour
{
    private PlayerScript playerScript;
    private PlayerControllerScript playerControllerScript;
    private Rigidbody2D playerRigidbody;
    private GameObject player;
    private Hashtable InputToValue;
    private int playerMoveDirection;
    private bool doesPlayerWantToGoUp = false; //true is up, false is down 
    private float dragbackSpeed = 1f;
    private bool shouldGoBackToAxis = true;
    private float abilityDuration = 5f;
    private float abilityCooldown = 10f;
    private bool canUseAbility = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ConnectReferences();
        StartCoroutine(DragBackToAxis());
        //broo I can't even make a player move anymore
    }
    void Update()
    {
        MovementHandler();

        //why don't we just get when it is held
    }
    private void ConnectReferences()
    {
        player = gameObject.transform.parent.gameObject;
        playerScript = player.GetComponent<PlayerScript>();
        playerControllerScript = player.GetComponentInChildren<PlayerControllerScript>();
        playerRigidbody = player.GetComponent<Rigidbody2D>();

        playerControllerScript.OnPlayerMoveDirectionSet += MovePlayerUpOrDown;
        playerControllerScript.OnPlayerActivateAbility += ActivateAbility;
    }

    private void MovementHandler()
    {
        //if (doesPlayerWantToGoUp)
        //{
        //    playerMoveDirection = 1;
        //}
        //else if (!doesPlayerWantToGoUp)
        //{
        //    playerMoveDirection = -1; //is that more inefficient?
        //}

        if (!playerScript.inAfterLife) //then if (the player is dead)
        {
            player.transform.position = new Vector2(Mathf.Clamp(player.transform.position.x, -8, 8), Mathf.Clamp(player.transform.position.y, -4.5f, 4.5f));
        }
        playerRigidbody.linearVelocity = new Vector2(playerRigidbody.linearVelocityX, playerMoveDirection * playerScript.PlayerSpeed); //wait is creating a new object every second expensive


    }
    public void MovePlayerUp() //broadcasted from the PlayerController PlayerInput Component
    {
        //lol new input system
        /*so because we have playerInput (component) . behavior set to Send Messages, it'll
         * send a default action to On{nameofinput}
          */
        /* I want this mostly just to send inputs, so I'll change it to fire actions direction which
         will be called in PlayerMovementScript*/
        /*New solution: what if we set the move direction to up?*/
        //doesPlayerWantToGoUp = true;
        /*so if we imagine the old input system for a second
        /we need to get 1 or -1 if any input is pressed along the vertical (W-S or UpKey-DownKey) axis
         I think the hardest part would be getting zero*/

        //lol forgot about the boolean
        //I'm still hoarding old code
    }
    public void ActivateAbility()
    {
        //playerRigidbody.linearVelocityY = -(playerScript.PlayerSpeed);
        //each time this is received, it makes the player once more move
        //Debug.Log("Down");
        //playerMoveDirection = new Vector2(playerRigidbody.linearVelocityX, playerRigidbody.linearVelocityY - 1);
        //doesPlayerWantToGoUp = false;

        /*So we want to activate an ability here...*/

        //No clue what is happening, but the surge ability is just... doing weird things to the ball. I'm going to have to scrap it.
        //StartCoroutine(SurgeAbility());
        if (canUseAbility)
        {
            StartCoroutine(StretchAbility());
        }


    }
    public IEnumerator StretchAbility()
    {
        player.transform.localScale = new Vector2(3, transform.localScale.y);
        yield return new WaitForSeconds(abilityDuration);
        player.transform.localScale = new Vector2(1.5f, transform.localScale.x);
        StartCoroutine(AbilityCooldown());
        //hmmm how can we make this reset....
    }
    private IEnumerator AbilityCooldown()
    {
        canUseAbility = false;
        yield return new WaitForSeconds(abilityCooldown);
        canUseAbility = true;
    }
    public IEnumerator SurgeAbility() //defunct
    {
        playerRigidbody.linearVelocityX = 10 * playerScript.myDirection;
        yield return new WaitForSeconds(0.1f); //wow I'm going to need an entire script separate for this
        playerRigidbody.linearVelocityX = -10 * playerScript.myDirection;
    }
    public IEnumerator DragBackToAxis()
    {
        while (shouldGoBackToAxis)
        { //probably really inefficient
            transform.position = Vector3.MoveTowards(transform.position, new Vector2(playerScript.myAxis, transform.position.y), dragbackSpeed);
            yield return null;
        }

    }
    private void MovePlayerUpOrDown(int dir, bool isPressed)
    {
         //ugh OKay little steppe little steppe (i'm aware that is closer to the landscape of central asia than a "step")
        //we are going to use isPressed to check
        if(isPressed)
        {
            playerMoveDirection = dir;
        }
        else
        {
            playerMoveDirection = 0;
        }
        //for somereason, it isn't being reset to 0 when down?
    }
}
