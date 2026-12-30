using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartGameCanvasScript : MonoBehaviour
{
    public GameObject[] PlayerStatBlocks;
    GameManagerScript.PlayerEndGameScore[] PlayerEndGameScores;
    GameManagerScript GAME;
    public Button playButton;
    public Button BossSelectScreenActivate;
    public Button InventoryScreenActivate;
    public Button GameOptionsScreenActivate;
    public GameObject StartScreenPanel;
    public GameObject BossSelectScreenPanel;
    public GameObject InventoryScreenPanel;
    public GameObject GameOptionsScreenPanel;
    public delegate GameManagerScript.PlayerEndGameScore[] GetPlayerAllTimeScores();
    public static GetPlayerAllTimeScores OnGetPlayerAllTimeScores;
    public delegate void UpdateWeaponsAvailableToAPlayerAction(GameObject whichPlayer, List<string> availableWeapons);
    public UpdateWeaponsAvailableToAPlayerAction OnUpdateWeaponsAvailableToAPlayer;
    public delegate void UpdateDifficultyAction(GameManagerScript.Difficulty difficultyIndex);
    public static UpdateDifficultyAction OnUpdateDifficulty;
    [SerializeField] WeaponSelectDropdownScript[] weaponSelectDropdownScripts;
    public delegate void UpdateCanSpawnPowerupsAction(bool canIt);
    public static UpdateCanSpawnPowerupsAction OnUpdateCanSpawnPowerups;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GAME = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>();
        playButton.onClick.AddListener(GameObject.FindGameObjectWithTag("LevelLauncherTag").GetComponent<LevelLauncherScript>().LaunchMainGame);
        playButton.onClick.AddListener(GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().NewGame);
        BossSelectScreenActivate.onClick.AddListener(ChangeToBossSelectScreen);
        InventoryScreenActivate.onClick.AddListener(ChangeToInventoryScreen);
        GameOptionsScreenActivate.onClick.AddListener(ChangeToGameOptionsScreen);
        for (int m = 0; m < weaponSelectDropdownScripts.Length; m++)
        {
            OnUpdateWeaponsAvailableToAPlayer += weaponSelectDropdownScripts[m].UpdateWeaponsAvailable;   
        }
        ReturnToMenuButtonScript.OnReturnToMenuButtonPressed += ChangeToStartScreen;
        //BossSelectScreenActivate.onClick.AddListener(GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().NewGame);
        ChangeToStartScreen();
    }
    void ChangeToBossSelectScreen()
    {
        StartScreenPanel.SetActive(false);
        InventoryScreenPanel.SetActive(false);
        BossSelectScreenPanel.SetActive(true); //where is the issue?
        GameOptionsScreenPanel.SetActive(false);
    }
    void ChangeToStartScreen()
    {
        StartScreenPanel.SetActive(true);
        InventoryScreenPanel.SetActive(false);
        BossSelectScreenPanel.SetActive(false);
        GameOptionsScreenPanel.SetActive(false);
    }
    //wait do we update the panel's scores in here? might be safer in a new script
    void ChangeToInventoryScreen()
    {
        StartScreenPanel.SetActive(false);
        InventoryScreenPanel.SetActive(true);
        BossSelectScreenPanel.SetActive(false);
        GameOptionsScreenPanel.SetActive(false);
        Debug.Log("Running Change To Inventory Screen");
        UpdatePlayerStatBlocks();
        Debug.Log($"Players.Length:{GAME.players.Length}.");
        for (int k = 0; k < GAME.players.Length; k++)
        {
            UpdateWeaponsAvailableToAPlayer(GAME.players[k]);
        }
    }
    void ChangeToGameOptionsScreen()
    {
        StartScreenPanel.SetActive(false);
        InventoryScreenPanel.SetActive(false);
        BossSelectScreenPanel.SetActive(false);
        GameOptionsScreenPanel.SetActive(true);
    }
    void UpdatePlayerStatBlocks()
    {
        GameManagerScript.PlayerEndGameScore[] newPlayerAlltimeScores = OnGetPlayerAllTimeScores.Invoke();
        Debug.Log("Running UpdatePlayerStatBlocks");
        Debug.Log($"{PlayerEndGameScores}"); //uh oh this is empty. Why? 
        PlayerEndGameScores = new GameManagerScript.PlayerEndGameScore[newPlayerAlltimeScores.Length];
        for (int j = 0; j < newPlayerAlltimeScores.Length; j++)
        {
            PlayerEndGameScores[j] = 
                new GameManagerScript.PlayerEndGameScore
                (
                    ((PlayerEndGameScores[j].playerHealth) + (newPlayerAlltimeScores[j].playerHealth)), 
                    ((PlayerEndGameScores[j].playerScore) + (newPlayerAlltimeScores[j].playerScore)) //is it updating?
                );
            Debug.Log($"Old score: {(PlayerEndGameScores[j].playerScore)}; Added Score: {newPlayerAlltimeScores[j].playerScore}");
        }
        
        for (int i = 0; i < PlayerStatBlocks.Length; i++)
        {

            
            PlayerStatBlocks[i].GetComponentInChildren<Text>().text = $"Highscore: {PlayerEndGameScores[i].playerScore}";
        }
        Debug.Log("UpdatePlayerStatBlocks Finished");
    }
    void UpdateWeaponsAvailableToAPlayer(GameObject playerInQuestion)
    {
        //how are we even going to do this?
        //we need to change the weapons available to a player in the dropdown menu by grabbing their weapons available and updating their corresponding menu
        Debug.Log(OnUpdateWeaponsAvailableToAPlayer);
        //Null????? why is it null?? what does it even mean to be null??
        //Debug.Log(OnUpdateWeaponsAvailableToAPlayer.GetInvocationList().Length == 0);
        //foreach (System.Delegate thingThatIsListening in OnUpdateWeaponsAvailableToAPlayer.GetInvocationList())
        //{
        //    Debug.Log($"Listener: {thingThatIsListening.Target}");
        //}
        if (playerInQuestion.GetComponent<PlayerScript>().MyAvailableWeapons.Count == 0)
        {
            Debug.Log("Available weapons is... 0! Yayyyy");
        }
        //the problem was that list is a reference type and it was being cleared
        OnUpdateWeaponsAvailableToAPlayer.Invoke(playerInQuestion, new List<string>(playerInQuestion.GetComponent<PlayerScript>().MyAvailableWeapons));
        //for some reason its empty


        
    }
    public void UpdateDifficulty(int index)
    {
        Debug.Log($"Difficulty Set to: {(GameManagerScript.Difficulty)index}. Raw index: {index}");
        OnUpdateDifficulty.Invoke((GameManagerScript.Difficulty)index);
    }
    public void UpdateCanSpawnPowerups(bool well)
    {
        Debug.Log($"Can spawn powerups? {well}");
        OnUpdateCanSpawnPowerups.Invoke(well);
    }
    public void UpdateGameMode(int index)
    {
        //Convert index to GameMode
        //doesn't currently support values above 1
        if (index == 0)
        {
            GameManagerScript.OnSetCurrentGameMode(GameManagerScript.GameMode._1v1);
        }
        if (index == 1)
        {
            GameManagerScript.OnSetCurrentGameMode(GameManagerScript.GameMode.Singleplayer);
        }
            
    }
    
    private void OnDisable()
    {
        ReturnToMenuButtonScript.OnReturnToMenuButtonPressed -= ChangeToStartScreen;
        //for (int m = 0; m < weaponSelectDropdownScripts.Length; m++)
        //{
        //    OnUpdateWeaponsAvailableToAPlayer -= weaponSelectDropdownScripts[m].UpdateWeaponsAvailable;
        //}
    }
}
