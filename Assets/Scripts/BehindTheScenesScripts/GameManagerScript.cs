using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class GameManagerScript : MonoBehaviour
{
    public GameObject[] players;
    
    private GameObject[] goals;
    private PlayerEndGameScore[] playerAllTimeScores;
    public delegate void UpdatePlayerUIAction(GameObject whichPlayer, int newPlayerHealth, int newPlayerScore);
    public UpdatePlayerUIAction OnUpdatePlayerUI;
    public delegate void NewGameAction();
    public NewGameAction OnNewGame;
    public delegate void GameOverAction(WinCondition DIDWINORLOSE);
    public GameOverAction OnGameOver;
    public delegate void DEBUG_GetWeaponAction(int index, GameObject who);
    public static DEBUG_GetWeaponAction OnDEBUG_GetWeapon;
    [SerializeField] int indexOfWeaponToGetViaDebug = 2;
    private const int TOTALPLAYERS = 2;
    public int playersLeft = TOTALPLAYERS;
    private bool canRunGameOver = false;
    private WinCondition isWin = WinCondition.NONE; 
    public enum WinCondition
    {
        LOSE,
        NONE,
        WIN
    }
    public enum GameMode
    {
        None,
        _1v1,
        Singleplayer
    }

    public struct PlayerEndGameScore
    {
        public int playerHealth;
        public int playerScore;
        public PlayerEndGameScore(int hp, int score)
        {
            playerHealth = hp;
            playerScore = score;
        }
    }
    public class Weapon
    {
        public string name;
        public GameObject prefab;
        public int ID;
        public Weapon(string n, GameObject p, int i)
        {
            name = n;
            prefab = p;
            ID = i;
        }
    }
    public static List<string> totalWeaponsInGame = new List<string>() {"Basic Sword", "Boomerang", "Soup Bomb"};
    //the above are names
    public static List<GameObject> OBJECTSListOfWeaponsInGame = new List<GameObject>();
    public static List<Weapon> allWeaponsInGame = new List<Weapon>(); //is therefore a reference type, so be careful passing it

    // Start is called once before the first execution of Update after the MonoBehaviour is createdvo
    public delegate void BroadcastUpdateDifficultyAction(Difficulty difficulty); //these might not even be needed...
    public static BroadcastUpdateDifficultyAction OnBroadcastUpdateDifficulty;
    public delegate GameMode GetCurrentGameModeAction();
    public static GetCurrentGameModeAction OnGetCurrentGameMode;
    public delegate void SetCurrentGameModeAction(GameMode newGameMode);
    public static SetCurrentGameModeAction OnSetCurrentGameMode;
    //public delegate void SetCurrentGameModeAction();
    //public static SetCurrentGameModeAction OnSetCurrentGameMode;
    public Difficulty currentDifficulty = Difficulty.Normal;
    public GameMode currentGameMode = GameMode.None;
    public bool canSpawnPowerups = true;
    public enum Difficulty
    {
        Normal,
        Easy,
        Hard,
        Lemion,
    }
    private void Awake()
    {
        
        DontDestroyOnLoad(gameObject);
        BootListOfWeaponsInGame();
        PlayerScript.OnUpdatePlayerScoreOrHealth += UpdatePlayerUI;
        PlayerScript.OnDie += PlayerDies;
        BossLevelButtonScript.OnStartLevel += NEWGAME;
        BossScript.OnGameHasBeenWon += GameOver;
        StartGameCanvasScript.OnGetPlayerAllTimeScores += GetAllTimePlayerScores;
        BossScript.OnGetCurrentDifficulty += GetDifficulty;
        Debug.Log(StartGameCanvasScript.OnGetPlayerAllTimeScores);
        StartGameCanvasScript.OnUpdateDifficulty += BroadcastUpdateDifficulty;
        StartGameCanvasScript.OnUpdateCanSpawnPowerups += SetPowerupsAllowed;
        PowerupSpawnerScript.OnGetCanSpawnPowerups += GetPowerupsAllowed;
        OnGetCurrentGameMode += GetGameMode;
        OnSetCurrentGameMode += SetGameMode;
    }
    void Start()
    {
        isWin = WinCondition.NONE;
        players = GameObject.FindGameObjectsWithTag("Player");
        goals = GameObject.FindGameObjectsWithTag("GoalTag");
        GameObject.FindGameObjectWithTag("EndGameCanvasTag").GetComponent<EndGameCanvasScript>().OnGetPlayerScore += ReturnFinalPlayerScores;

        
        Debug.Log($"{gameObject} has ran!");
        float[] temporaryHolderArray = new float[players.Length];
        for (int i = 0; i < players.Length; i++)
        {
            temporaryHolderArray[i] = players[i].GetComponent<PlayerScript>().PlayerScore;
            Debug.Log($"players[i].GetComponent<PlayerScript>().PlayerScore = {players[i].GetComponent<PlayerScript>().PlayerScore}");
        }
        PlayerEndGameScore[] temporaryEndGameScoreHolderArray = new PlayerEndGameScore[players.Length];
        for (int x = 0; x < temporaryHolderArray.Length; x++)
        {
            Debug.Log($"player {x} health: {players[x].GetComponent<PlayerScript>().PlayerHealth}");
            temporaryEndGameScoreHolderArray[x] = new PlayerEndGameScore(players[x].GetComponent<PlayerScript>().PlayerHealth, (int)temporaryHolderArray[x]);
            Debug.Log($"{players[x].name}");
        }
        playerAllTimeScores = temporaryEndGameScoreHolderArray;
    }
    public void NewGame()
    {
        canRunGameOver = true;
        playersLeft = TOTALPLAYERS;
        isWin = WinCondition.NONE;
        OnNewGame.Invoke();
        for (int i = 0; i < players.Length; ++i)
        {
            UPDATEPLAYERUI(players[i], players[i].GetComponent<PlayerScript>().PlayerHealth, players[i].GetComponent<PlayerScript>().PlayerScore);
        }
        foreach (GameObject goal in goals)
        {
            goal.SetActive(true);
        }
    }
    private void NEWGAME(string str, GameMode gameMode)
    {
        //i love useless encapsulation someone gon hate me for this
        Debug.Log($"Useless encapsulation! NEWGAME, a simple wrapper for NewGame, was made and ran because BossLevelButton has a string args. This args is discarded here. Maybe fix it?");
        NewGame();
    }
    private void Update()
    {
        if (playersLeft <= 0)
        {
            isWin = WinCondition.LOSE;
            GameOver(isWin);
        }
        
    }
    private void UpdatePlayerUI(GameObject player, int health, int score) //there will never be a player 0
    {
        //just update all of them lols
        OnUpdatePlayerUI.Invoke(player, health, score);
    }
    public void UPDATEPLAYERUI(GameObject p, int h, int s)
    {
        UpdatePlayerUI(p, h, s);
    }
    private PlayerEndGameScore[] ReturnFinalPlayerScores()
    {
        PlayerEndGameScore[] playerEndGameScore = new PlayerEndGameScore[players.Length];
        for (int i = 0; i < players.Length; i++)
        {
            playerEndGameScore[i] = new PlayerEndGameScore(players[i].GetComponent<PlayerScript>().PlayerHealth, players[i].GetComponent<PlayerScript>().PlayerScore);
        }
        return playerEndGameScore;
    }
    private void OnDestroy()
    {
        PlayerScript.OnUpdatePlayerScoreOrHealth -= UpdatePlayerUI;
        PlayerScript.OnDie -= PlayerDies;
    }
    private void OnDisable()
    {
        GameObject.FindGameObjectWithTag("EndGameCanvasTag").GetComponent<EndGameCanvasScript>().OnGetPlayerScore -= ReturnFinalPlayerScores;
        StartGameCanvasScript.OnUpdateDifficulty -= BroadcastUpdateDifficulty;
        BossScript.OnGameHasBeenWon -= GameOver;
        StartGameCanvasScript.OnGetPlayerAllTimeScores -= GetAllTimePlayerScores;
        BossScript.OnGetCurrentDifficulty -= GetDifficulty;
        PowerupSpawnerScript.OnGetCanSpawnPowerups -= GetPowerupsAllowed;
        //GAMEMODE
        OnGetCurrentGameMode -= GetGameMode;
        OnSetCurrentGameMode -= SetGameMode;
    }
    private void PlayerDies(GameObject playerThatDied)
    {
        playersLeft = playersLeft - 1;

        /*
         *playerThatDied.GetComponent<PlayerScript>().myGoal.SetActive(false); 
         *disabling goals is now controlled by the GoalManagerScript when PlayerScript.OnDie is called
        */
        
        
    }
    private void GameOver(WinCondition winOrLose)
    {
        if (canRunGameOver)
        {
            OnGameOver.Invoke(winOrLose);
            canRunGameOver = false;
            float[] temporaryHolderArray = new float[players.Length];
            for (int i = 0; i < players.Length; i++)
            {
                temporaryHolderArray[i] = players[i].GetComponent<PlayerScript>().PlayerScore;
            }
            for (int x = 0; x < temporaryHolderArray.Length; x++)
            {
                playerAllTimeScores[x] = new PlayerEndGameScore(players[x].GetComponent<PlayerScript>().PlayerHealth, (int)temporaryHolderArray[x]); 
                //adds the playerhealth they ended the game at and their score this round 
            }
            
        }
    }
    void BootListOfWeaponsInGame()
    {
        //allWeaponsInGame = new List<Weapon>() { new Weapon("Basic Sword", null, 0), new Weapon("Boomerang", null, 1), new Weapon("Soup Bomb", null, 2) };
        OBJECTSListOfWeaponsInGame = new List<GameObject>(Resources.LoadAll<GameObject>("Weapons"));
        //GameObject[] OBJECTSArrayOfWeaponsInGAme = new GameObject[OBJECTSListOfWeaponsInGame.Count];
        

        foreach (GameObject weapon in OBJECTSListOfWeaponsInGame)
        {
            Debug.Log(weapon.name); //it can't get weapon?
            Debug.Log(weapon.GetComponent<WeaponScript>().weaponID);
            allWeaponsInGame.Add(new Weapon(weapon.name, weapon, weapon.GetComponent<WeaponScript>().weaponID));
        }
        allWeaponsInGame.Sort((a, b) => a.ID.CompareTo(b.ID)); 
        foreach (Weapon weapon in allWeaponsInGame)
        {
            if (weapon.ID != weapon.prefab.GetComponent<WeaponScript>().weaponID)
            {
                Debug.Log($"{weapon.name}'s ID, {weapon.ID}, doesn't match their weaponID, {weapon.prefab.GetComponent<WeaponScript>().weaponID}");
            }
            else
            {
                Debug.Log($"{weapon.name}'s identification numbers are in order.");
            }
        }
        //for (int x = 0; x < OBJECTSListOfWeaponsInGame.Count; x++)
        //{
        //    OBJECTSArrayOfWeaponsInGAme[x] = OBJECTSListOfWeaponsInGame[x];
        //    //sets this array to equal all the objects in allWeapons
        //}

        //System.Array.Sort(OBJECTSArrayOfWeaponsInGAme, (a,b) => a.GetComponent<WeaponScript>().weaponID.CompareTo(b.GetComponent<WeaponScript>().weaponID));


        //for(int u = 0; u < OBJECTSArrayOfWeaponsInGAme.Length; u++)
        //{
        //    allWeaponsInGame[u].prefab = OBJECTSArrayOfWeaponsInGAme[u];
        //}

        PrintList(allWeaponsInGame); //sooo for some reason this is like... empty
        PrintList(OBJECTSListOfWeaponsInGame);
        //PrintList(OBJECTSArrayOfWeaponsInGAme);
        //should sort everything from least WeaponID to greatest
        //I think this'll work?

        /*This code is necessary for the Player to be able to sort through the list in an intended order, rather than through name, which would disrupt everything as more weapons are added.
         It works by creating a temporary array, writing the contents of allWeaponsInGame into the array, sorting the array, then writing the contents of the array back into the list*/
    }
    private PlayerEndGameScore[] GetAllTimePlayerScores()
    {
        Debug.Log("Returning all scores...");
        return playerAllTimeScores;
    }
    void PrintList(List<GameObject> list)
    {
        Debug.Log("Printing GameObject List:");
        for (int i = 0; i < list.Count; i++)
        {
            Debug.Log(list[i]);
        }
    }
    void PrintList(List<Weapon> list)
    {
        Debug.Log("Printing Weapon List");
        for (int i = 0; i < list.Count; i++)
        {
            Debug.Log($"{list[i].name}, because its ID is {list[i].ID}");
        }
    }
    void PrintList(GameObject[] list)
    {
        for (int i = 0; i < list.Length; i++)
        {
            Debug.Log(list[i].name);
        }
    }
    public static IEnumerator RotateInCirclesForever(GameObject who, int direction, float speed, Vector3 rotateAround)
    {
        //I don't really think that works

        float degreesRotated = 0;
        //Vector3 snapshotPlayerPosition = myPlayer.transform.position;
        while (degreesRotated < 360)
        {
            //who.transform.position += (myPlayer.transform.position - snapshotPlayerPosition); // the distance
            //snapshotPlayerPosition = myPlayer.transform.position;

            who.transform.RotateAround(rotateAround, Vector3.forward * direction, speed * Time.deltaTime);
            degreesRotated += speed * Time.deltaTime;
            /* 30 is the speed, multiplying by direction reverses for player */
            yield return null;
        }
    }
    public static IEnumerator MoveInCirclesForever(GameObject who, int direction, float speed, Vector3 centerPoint, float radius)
    {
        float t = 0; 
        float x, y;

        while (true)
        {
            //Debug.Log($"Lerp: {Vector2.Lerp(new Vector2(centerPoint.x, centerPoint.y + radius), new Vector2(centerPoint.x, centerPoint.y - radius), t)}, t: {t}");
            t += speed * Time.deltaTime;
            x = Mathf.Cos(t) * radius;
            y = Mathf.Sin(t) * radius; //I hate trignometry. Perhaps learning it would help
            /* Really cool thing while learning: You can make a one line if else statement:
             condition ? value_if_true : value_if_false is the same as 
             bool variable
             if (2+2 == 4)
            { variable = true; // can also be false just an example}
            else 
            { variable = false; //again, can be set to anything}
             
             */
            who.transform.position = centerPoint + new Vector3(x, y);
            yield return null;
        }

    }
    [ContextMenu("GetWeapon")]public void DEBUG_GetWeapon()
    {
         //can be changed
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i].GetComponent<PlayerScript>().myAvailableWeapons.Contains(GameManagerScript.allWeaponsInGame[indexOfWeaponToGetViaDebug].name))
            {
                //if the current player's availabe weapon include this weapon
                continue;
            }
            else
            {
                OnDEBUG_GetWeapon.Invoke(indexOfWeaponToGetViaDebug, GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().players[i]);
            }

        }
    }
    void BroadcastUpdateDifficulty(Difficulty difficulty)
    {
        currentDifficulty = difficulty;
        OnBroadcastUpdateDifficulty?.Invoke(difficulty); //we might not even need this
    }
    Difficulty GetDifficulty()
    {
        Debug.Log($"Returning current difficulty: {currentDifficulty}");
        return currentDifficulty;
    }
    void SetPowerupsAllowed(bool well)
    {
        canSpawnPowerups = well;
    }
    bool GetPowerupsAllowed()
    {
        Debug.Log("Getting if powerups allowed...");
        return canSpawnPowerups;
    }
    void SetGameMode(GameMode gm)
    {
        Debug.Log($"Game mode set from {currentGameMode} to {gm}");
        currentGameMode = gm;
        
    }
    GameMode GetGameMode()
    {
        Debug.Log($"Returning Game Mode: {currentGameMode}");
        return currentGameMode;
    }
}
