using UnityEngine;
using UnityEngine.UI;

public class CanvasScript : MonoBehaviour
{
    GameManagerScript gameManagerScript;
    [SerializeField] private GameObject[] players;
    [SerializeField] private GameObject player1panel;
    [SerializeField] private GameObject player2panel;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        gameManagerScript = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>();
        gameManagerScript.OnUpdatePlayerUI += UpdatePlayerUI;
        
    }

   
    private void UpdatePlayerUI(GameObject toUpdate, int newHealth, int newScore)
    {
        GameObject playerToUpdate = toUpdate;
        /*Probably awful for more players in the future*/
        if (playerToUpdate == players[0])
        {
            player1panel.GetComponentInChildren<Text>().text = $"Player 1 Health: {newHealth}\r\nPlayer 1 Score: {newScore}";
        }
        else if (playerToUpdate == players[1])
        {
            player2panel.GetComponentInChildren<Text>().text = $"Player 2 Health: {newHealth}\r\nPlayer 2 Score: {newScore}";
        }
    }
    private void OnDestroy()
    {
        gameManagerScript.OnUpdatePlayerUI -= UpdatePlayerUI; 
    }
}
