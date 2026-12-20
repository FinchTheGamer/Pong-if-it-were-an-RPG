using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Events;
using System;

public class PlayerControllerScript : MonoBehaviour
{
    private PlayerScript playerScript;
    private PlayerMovementScript playerMovementScript;
    private Rigidbody2D playerRigidbody2D;
    private GameObject player;
    

    
    [SerializeField] private InputActionReference up; //what even is move?
    //I think because both were public, the two were sharing an InputActionReference which was causing the input problems
    [SerializeField] private InputActionReference down;
    //that wasn't it at all
    [SerializeField] private InputActionReference activateAbility;
    [SerializeField] private InputActionReference attackInputActionReference;
    private InputAction thisPlayerUp;               
    private InputAction thisPlayerDown;
    private InputAction thisPlayerActivateAbility;
    private InputAction thisPlayerAttackInputAction;        


    //Warning! The problem here that I spent five hours on was InputActionReference. This points directly to the file in hard drive, not any component or copy or thing
    private bool lastUp;
    private bool lastDown;
    private bool lastActivateAbility;
    private bool lastAttackInputAction;

    [SerializeField] private string thisPlayerControlSchemeName = "alalalala"; //terrible practice
    public delegate void PlayerMoveDirection(int upOrdown, bool isPressed); //1 up, 0 stasis, -1 down
    public PlayerMoveDirection OnPlayerMoveDirectionSet;
    public delegate void PlayerActivateAbility();
    public PlayerActivateAbility OnPlayerActivateAbility;
    public delegate void PlayerAttackAction();
    public PlayerAttackAction OnPlayerAttack;

    public UnityEvent MoveUp;
    public UnityEvent MoveDown;

    [SerializeField] private PlayerInput playerInput;

    private bool isUpPressed;
    private bool isDownPressed;
    private bool isActivateAbilityPressed;
    private bool isAttackInputPressed;
    


    //Input.GetKeyDown = action.WasPressedThisFrame(); true for a single frame after being pressed
    //Input.GetKey = action.IsPressed(); true every frame while being held
    //Input.GetKeyUp = action.WasReleasedThisFrame(); true the frame it was released
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.ConnectInput();
        ConnectReferences();
        ConnectEvents();
        

        

        //I might not even need this script
    }
    void Update()
    {
        KeyboardInputHandler();
    }

    /*WARNING! I'm aware that I probably could be using BroadcastMessages instead of sending unecessary events. 
     * I chose not to because I saw the superiority in using SendMessages (its easier for me for some reason)*/
    private void ConnectEvents()
    {
        //MoveUp.AddListener(playerMovementScript.MovePlayerUp);
        //MoveDown.AddListener(playerMovementScript.MovePlayerDown);
    }
    private void ConnectInput()
    {
        thisPlayerUp = playerInput.actions.FindAction(up.action.id);
        thisPlayerDown = playerInput.actions.FindAction(down.action.id);
        thisPlayerActivateAbility = playerInput.actions.FindAction(activateAbility.action.id);
        thisPlayerAttackInputAction = playerInput.actions.FindAction(attackInputActionReference.action.id);
        playerInput.SwitchCurrentControlScheme(thisPlayerControlSchemeName, Keyboard.current);
        

        //now both are listening for player 2 ?? and if I set it manually, both listen to player one? that points to thisPlayerControlScheme being the same or they lead to the same
        //I need to get all of the control schemes
    }
    private void ConnectReferences()
    {
        player = transform.parent.gameObject;
        playerRigidbody2D = player.GetComponent<Rigidbody2D>();
        playerScript = player.GetComponent<PlayerScript>();
        playerMovementScript = player.GetComponentInChildren<PlayerMovementScript>(); 
    }
    private void KeyboardInputHandler()
    {
        isUpPressed = thisPlayerUp.IsPressed();
        isDownPressed = thisPlayerDown.IsPressed();
        isActivateAbilityPressed = thisPlayerActivateAbility.IsPressed();
        isAttackInputPressed = thisPlayerAttackInputAction.IsPressed();
        if(isUpPressed && isUpPressed != lastUp) //if a new input is detected and the up button is pressed
        {
            
            OnPlayerMoveDirectionSet.Invoke(1, isUpPressed);
        }
        else if (!isUpPressed && isUpPressed != lastUp)
        {
            
            OnPlayerMoveDirectionSet.Invoke(0, isUpPressed);

        }
        
        if (isDownPressed && isDownPressed != lastDown) //if a new input is detected and the down button is pressed
        {
            
            OnPlayerMoveDirectionSet.Invoke(-1, isDownPressed);
        }
        else if (!isDownPressed && isDownPressed != lastDown)
        {
            //if a new input is detected and the down button isn't pressed
            
            OnPlayerMoveDirectionSet.Invoke(0, isDownPressed);
        }
        if (isActivateAbilityPressed && isActivateAbilityPressed != lastActivateAbility)
        {
            OnPlayerActivateAbility.Invoke();
        }
        if (isAttackInputPressed && isAttackInputPressed != lastAttackInputAction)
        {
            OnPlayerAttack.Invoke();
        }
        
        lastUp = isUpPressed;
        lastDown = isDownPressed;
        lastActivateAbility = isActivateAbilityPressed;
        lastAttackInputAction = isAttackInputPressed;
    }
    public void OnUp(InputAction.CallbackContext dos) //I'm not quite sure what an InputActionMap is
    {
        //dos is temporary
        
        //if (dos.performed)
        //{
        //    //Debug.Log("OnDown fired!");
        //    //Debug.Log($"dos.started = {dos.started}, dos.performed = {dos.performed}, dos.canceled = {dos.canceled}");
        //    //Debug.Log($"dos.action.IsPressed() = {dos.action.IsPressed()}");
        //    OnPlayerMoveDirectionSet.Invoke(1, dos.action.IsPressed());
        //}
       

    }
    public void OnDown(InputAction.CallbackContext context)
    {
        //but I don't want to know while its fired... I want to know while it is held
        
        //MoveDown.Invoke(); // is this being fired?
        //if (context.performed)
        //{
        //    //Debug.Log("OnDown fired!");
        //    //Debug.Log($"context.started = {context.started}, context.performed = {context.performed}, context.canceled = {context.canceled}");
        //    //Debug.Log($"context.action.IsPressed() = {context.action.IsPressed()}");
        //    OnPlayerMoveDirectionSet.Invoke(-1, context.action.IsPressed());
        //}
        


    }
  
}
