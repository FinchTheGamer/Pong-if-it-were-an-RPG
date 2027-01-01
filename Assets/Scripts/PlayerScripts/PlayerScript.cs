
using UnityEngine;
using System.Collections.Generic;
public class PlayerScript : MonoBehaviour
{
    [SerializeField] int playerID;
    [SerializeField] public GameObject myGoal;
    [SerializeField] public float myAxis;
    [SerializeField] public int myDirection;
    public int PlayerSpeed { get; private set; } = 10;
    private int playerHealth = 10;
    public int PlayerHealth 
    {
        get 
        { 
            return playerHealth; 
        } 
        private set 
        {
            //someone is directly setting this to 3...
            Debug.Log($"{gameObject.name} Health updated from {playerHealth} to {value}");
            playerHealth = value;
            
        } 
    }
    public int PlayerScore { get; private set; } = 0;
    public GameObject weapon;
    public List<string> myAvailableWeapons = new List<string>() { "Basic Sword" };
    public List<string> MyAvailableWeapons
    {
        get
        {
            return myAvailableWeapons;
        }
        set
        {
            Debug.Log($"someone set {gameObject.name} to {value}");
            myAvailableWeapons = value;
        }
    }
    public bool inAfterLife = false;
    [SerializeField ]private Vector2 thisPlayerSpawnLocation = new Vector2(-8, 0);
    private Color playerTint;
    public Color PlayerTint { get { return playerTint; } private set { playerTint = value; } }
    private GameObject GAME_Manager;
    private GameManagerScript GAME;
    public delegate void UpdatePlayerScoreOrHealth(GameObject thePlayer, int theHealth, int theScore);
    public static UpdatePlayerScoreOrHealth OnUpdatePlayerScoreOrHealth;
    public delegate void DieAction(GameObject who);
    public static DieAction OnDie;
    [SerializeField] DatabaseScript database;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        MyAvailableWeapons = new List<string>() { "Basic Sword"};
        DontDestroyOnLoad(gameObject);
        ConnectReferences();
        
        GAME.OnNewGame += NewGame;

        BossScript.OnBestowScore += AddOrSubtractToScore;
        BossScript.OnBestowWeapon += ReceiveWeapon;
        GameManagerScript.OnDEBUG_GetWeapon += ReceiveWeapon;
        GoalScript.OnDamagePlayer += AddOrSubtractToHealth;
        HealthPowerup.OnPlayerGetHealthBoost += AddOrSubtractToHealth;
        WeaponSelectDropdownScript.OnSetPlayerWeaponAction += UpdateEquippedWeapon;
        transform.localScale = new Vector3(1.5f, 1, 1);
        if (playerID == 1)
        {
            playerTint = Color.blue;
        }
        else if (playerID == 2)
        {
            playerTint = Color.red;
        }
        

    }
    void Update()
    {
        if (PlayerHealth <= 0 && !inAfterLife)
        {
            Die();
        }
        //DEBUG
        //if (MyAvailableWeapons.Count == 0)
        //{
        //    Debug.Log("I'm zero! You better do something!");
        //}
        //DEBUG
    }
    private void ConnectReferences()
    {
        GAME_Manager = GameObject.FindGameObjectWithTag("GameController");
        GAME = GAME_Manager.GetComponent<GameManagerScript>();
    }
    private void AddOrSubtractToScore(int howMuch, GameObject player)
    {
        if (player == gameObject)
        {
            PlayerScore += howMuch;
            OnUpdatePlayerScoreOrHealth.Invoke(gameObject, PlayerHealth, PlayerScore);
        }
    }
    private void AddOrSubtractToHealth(int howMuch, GameObject who)
    {
        
        if (who == gameObject)
        {
            Debug.Log($"{gameObject.name} was damaged/healed! By how much you ask? I believe by {howMuch} (if negative, damage; if positive, heal).");
            PlayerHealth += howMuch;
            
            OnUpdatePlayerScoreOrHealth.Invoke(gameObject, PlayerHealth, PlayerScore);
        }
    }
    private void Die()
    {
        Debug.Log($"Die() ran; OnDie invoked by {gameObject.name}");
        OnDie.Invoke(gameObject);
        inAfterLife = true;
        transform.position = new Vector2(100, 100);
    }
    public void NewGame()
    {
        
        transform.position = thisPlayerSpawnLocation;
        ConnectReferences();
        PlayerHealth = database.BASEPLAYERHEALTH;
        PlayerScore = database.BASEPLAYERSCORE;
        inAfterLife = false;

        
    }
    void UpdateEquippedWeapon(GameObject whichPlayerBecauseThisIsConnectedToAStaticEvent, int weaponID)
    {
        
        if (whichPlayerBecauseThisIsConnectedToAStaticEvent == gameObject)

        {
            Debug.Log($"Equipped weapon of {whichPlayerBecauseThisIsConnectedToAStaticEvent} updated to {GameManagerScript.allWeaponsInGame[weaponID].name}");
            try
            {
                weapon = GameManagerScript.allWeaponsInGame[weaponID].prefab;
            }
            catch 
            {
                Debug.Log("Weapon was not found in list");
            }
            Debug.Log($"After the operation happened, {whichPlayerBecauseThisIsConnectedToAStaticEvent}'s equipped weapon is {whichPlayerBecauseThisIsConnectedToAStaticEvent.GetComponent<PlayerScript>().weapon}");
        }
        
    }
    void ReceiveWeapon(int index, GameObject intendedRecipient)
    {
        if(intendedRecipient == gameObject)
        {
            MyAvailableWeapons.Add(GameManagerScript.totalWeaponsInGame[index]);
            string[] holdingList = new string[MyAvailableWeapons.Count];
            for (int n = 0; n < MyAvailableWeapons.Count; n++)
            {
                holdingList[n] = MyAvailableWeapons[n];
            }
        }
    }
    private void OnDestroy()
    {
        BossScript.OnBestowScore -= AddOrSubtractToScore;
        GoalScript.OnDamagePlayer -= AddOrSubtractToHealth;
        BossScript.OnBestowWeapon -= ReceiveWeapon;
        GameManagerScript.OnDEBUG_GetWeapon -= ReceiveWeapon;
        GAME.OnNewGame -= NewGame;
    }
}
