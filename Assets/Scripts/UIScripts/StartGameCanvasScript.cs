using UnityEngine;
using UnityEngine.UI;

public class StartGameCanvasScript : MonoBehaviour
{
    public GameObject[] PlayerStatBlocks;
    GameManagerScript.PlayerEndGameScore[] PlayerEndGameScores;
    public Button playButton;
    public Button BossSelectScreenActivate;
    public Button InventoryScreenActivate;
    public GameObject StartScreenPanel;
    public GameObject BossSelectScreenPanel;
    public GameObject InventoryScreenPanel;
    public delegate GameManagerScript.PlayerEndGameScore[] GetPlayerAllTimeScores();
    public static GetPlayerAllTimeScores OnGetPlayerAllTimeScores;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playButton.onClick.AddListener(GameObject.FindGameObjectWithTag("LevelLauncherTag").GetComponent<LevelLauncherScript>().LaunchMainGame);
        playButton.onClick.AddListener(GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().NewGame);
        BossSelectScreenActivate.onClick.AddListener(ChangeToBossSelectScreen);
        InventoryScreenActivate.onClick.AddListener(ChangeToInventoryScreen);
        ReturnToMenuButtonScript.OnReturnToMenuButtonPressed += ChangeToStartScreen;
        //BossSelectScreenActivate.onClick.AddListener(GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().NewGame);
        ChangeToStartScreen();
    }
    void ChangeToBossSelectScreen()
    {
        StartScreenPanel.SetActive(false);
        InventoryScreenPanel.SetActive(false);
        BossSelectScreenPanel.SetActive(true);
    }
    void ChangeToStartScreen()
    {
        StartScreenPanel.SetActive(true);
        InventoryScreenPanel.SetActive(false);
        BossSelectScreenPanel.SetActive(false);
    }
    //wait do we update the panel's scores in here? might be safer in a new script
    void ChangeToInventoryScreen()
    {
        StartScreenPanel.SetActive(false);
        InventoryScreenPanel.SetActive(true);
        BossSelectScreenPanel.SetActive(false);
        Debug.Log("Running Change To Inventory Screen");
        UpdatePlayerStatBlocks();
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
            Debug.Log(PlayerStatBlocks[i].GetComponentInChildren<Text>().text);
            
            PlayerStatBlocks[i].GetComponentInChildren<Text>().text = $"Highscore: {PlayerEndGameScores[i].playerScore}";
        }
    }
    private void OnDisable()
    {
        ReturnToMenuButtonScript.OnReturnToMenuButtonPressed -= ChangeToStartScreen;
    }
}
