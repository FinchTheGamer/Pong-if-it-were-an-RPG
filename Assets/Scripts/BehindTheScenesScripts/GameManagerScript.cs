using UnityEngine;
using System.Collections.Generic;
public class GameManagerScript : MonoBehaviour
{
    public List<GameObject> players;
    public delegate void UpdatePlayerUIAction(GameObject whichPlayer, int newPlayerHealth, int newPlayerScore);
    public UpdatePlayerUIAction OnUpdatePlayerUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is createdvo
    private void Awake()
    {
        PlayerScript.OnUpdatePlayerScoreOrHealth += UpdatePlayerUI;
        PlayerScript.OnDie += PlayerDies;
    }
    void Start()
    {
        
        players.AddRange(GameObject.FindGameObjectsWithTag("Player"));

        Debug.Log($"{gameObject} has ran!");
        NewGame();
    }
    void NewGame()
    {
        for (int i = 0; i < players.Count; ++i)
        {
            Debug.Log($"Getting player {i - 1}");
            UPDATEPLAYERUI(players[i], players[i].GetComponent<PlayerScript>().PlayerHealth, players[i].GetComponent<PlayerScript>().PlayerScore);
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
    }
    private void PlayerDies(GameObject playerThatDied)
    {
        Debug.Log("Received! killing goal...");
        Destroy(playerThatDied.GetComponent<PlayerScript>().myGoal);
        Debug.Log(playerThatDied.GetComponent<PlayerScript>().myGoal);

  
    }

}
