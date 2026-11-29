using UnityEngine;
using System.Collections.Generic;
public class GameManagerScript : MonoBehaviour
{
    public List<GameObject> players;
    public delegate void UpdatePlayerUIAction(GameObject whichPlayer, int newPlayerHealth, int newPlayerScore);
    public UpdatePlayerUIAction OnUpdatePlayerUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        players.AddRange(GameObject.FindGameObjectsWithTag("Player"));
        PlayerScript.OnUpdatePlayerScoreOrHealth += UpdatePlayerUI;
    }

    private void UpdatePlayerUI(GameObject player, int health, int score) //there will never be a player 0
    {
        //just update all of them lols
        OnUpdatePlayerUI.Invoke(player, health, score);
    }
    
}
