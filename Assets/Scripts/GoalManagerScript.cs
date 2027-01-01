using System;
using System.Reflection.Metadata.Ecma335;
using Unity.VisualScripting;
using UnityEngine;

public class GoalManagerScript : MonoBehaviour
{
    private GameObject[] goals;
    GameManagerScript GAME;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        goals = GameObject.FindGameObjectsWithTag("GoalTag");
        GAME = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>();
        PlayerScript.OnDie += DisableGoalOfPlayer;
        GAME.OnNewGame += StartGame;

    }
    void StartGame()
    {
        SetGameModeDependentValues(GAME.currentGameMode);
    }
    void SetGameModeDependentValues(GameManagerScript.GameMode gameMode)
    {
        /*if (gameMode == GameManagerScript.GameMode._1v1) isn't used just yet because 1v1 is the default game mode, assumed*/
        if (gameMode == GameManagerScript.GameMode.Singleplayer)
        {
            if (GAME.players.Length != 1 && GAME.players.Length != 0)
            {
                for (int o = GAME.players.Length; o > 1; o--)
                {
                    GAME.players[o].SetActive(false);
                    DisableGoalOfPlayer(GAME.players[o]);
                    //disables every player except one 
                }
            }
        }
        
    }
    private void DisableGoalOfPlayer(GameObject player)
    {
        Debug.Log("DisableGoalOfPlayer called");
        if (player.GetComponent<PlayerScript>().myGoal.activeSelf != false) //what's the difference between activeSelf and activeInHierarchy ?
        {
            try
            {
                player.GetComponent<PlayerScript>().myGoal.SetActive(false);
            }
            catch (NullReferenceException e)
            {
                Debug.Log($"Error! Tried to disable goal of {player}, but {player} is not a player. {e}");
            }
        }
    }
    private void OnDisable()
    {
        GAME.OnNewGame -= StartGame;
        PlayerScript.OnDie -= DisableGoalOfPlayer;

    }
}
