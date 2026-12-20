using UnityEngine;
using System.Collections.Generic;
using NUnit.Framework.Internal;
using JetBrains.Annotations;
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
    public static List<string> totalWeaponsInGame = new List<string>() {"Basic Sword", "Boomerang"};
    // Start is called once before the first execution of Update after the MonoBehaviour is createdvo
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        PlayerScript.OnUpdatePlayerScoreOrHealth += UpdatePlayerUI;
        PlayerScript.OnDie += PlayerDies;
        BossLevelButtonScript.OnStartLevel += NEWGAME;
        BossScript.OnGameHasBeenWon += GameOver;
        StartGameCanvasScript.OnGetPlayerAllTimeScores += GetAllTimePlayerScores;
        Debug.Log(StartGameCanvasScript.OnGetPlayerAllTimeScores);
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
    private void NEWGAME(string str)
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
        BossScript.OnGameHasBeenWon -= GameOver;
        StartGameCanvasScript.OnGetPlayerAllTimeScores -= GetAllTimePlayerScores;
    }
    private void PlayerDies(GameObject playerThatDied)
    {
        playersLeft = playersLeft - 1;

        //this script is running twice per player for some reason
        playerThatDied.GetComponent<PlayerScript>().myGoal.SetActive(false);
        
    }
    private void GameOver(WinCondition winOrLose)
    {
        Debug.Log($"GameOver! {winOrLose}");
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
    private PlayerEndGameScore[] GetAllTimePlayerScores()
    {
        Debug.Log("Returning all scores...");
        return playerAllTimeScores;
    }
}
