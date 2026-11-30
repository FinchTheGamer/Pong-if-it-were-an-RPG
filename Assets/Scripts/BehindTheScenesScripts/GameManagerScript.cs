using UnityEngine;
using System.Collections.Generic;
public class GameManagerScript : MonoBehaviour
{
    private GameObject[] players;
    private GameObject[] goals;
    public delegate void UpdatePlayerUIAction(GameObject whichPlayer, int newPlayerHealth, int newPlayerScore);
    public UpdatePlayerUIAction OnUpdatePlayerUI;
    public delegate void NewGameAction();
    public NewGameAction OnNewGame;
    public delegate void GameOverAction();
    public GameOverAction OnGameOver;
    private const int TOTALPLAYERS = 2;
    public int playersLeft = TOTALPLAYERS;
    private bool canRunGameOver = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is createdvo
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        PlayerScript.OnUpdatePlayerScoreOrHealth += UpdatePlayerUI;
        PlayerScript.OnDie += PlayerDies;
    }
    void Start()
    {

        players = GameObject.FindGameObjectsWithTag("Player");
        goals = GameObject.FindGameObjectsWithTag("GoalTag");
        Debug.Log($"{gameObject} has ran!");
 
    }
    public void NewGame()
    {
        canRunGameOver = true;
        playersLeft = TOTALPLAYERS;
        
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
    private void Update()
    {
        //as soon as one player dies players left just starts crashing!
        if (playersLeft <= 0)
        { 
            GameOver();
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
    private void OnDestroy()
    {
        PlayerScript.OnUpdatePlayerScoreOrHealth -= UpdatePlayerUI;
        PlayerScript.OnDie -= PlayerDies;
    }
    private void PlayerDies(GameObject playerThatDied)
    {
        playersLeft = playersLeft - 1;

        //this script is running twice per player for some reason
        playerThatDied.GetComponent<PlayerScript>().myGoal.SetActive(false);
        
    }
    private void GameOver()
    {
        if (canRunGameOver)
        {

            OnGameOver.Invoke();
            canRunGameOver = false;
        }
    }
}
