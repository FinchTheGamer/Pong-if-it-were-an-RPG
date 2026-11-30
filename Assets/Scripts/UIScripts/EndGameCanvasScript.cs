using UnityEngine;
using UnityEngine.UI;

public class EndGameCanvasScript : MonoBehaviour
{
    [SerializeField] private GameObject EndGamePanel;
    [SerializeField] private Button ReturnToMenuButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        ReturnToMenuButton.onClick.AddListener(GameObject.FindGameObjectWithTag("LevelLauncherTag").GetComponent<LevelLauncherScript>().ReturnToMenu);
        GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().OnGameOver += GameOver;
        GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().OnNewGame += NewGame;
       
        NewGame(); 
    }
  
    void NewGame()
    {
        EndGamePanel.SetActive(false);

    }
    void GameOver()
    {
        EndGamePanel.SetActive(true);
    }
    private void OnDestroy()
    {
        GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().OnGameOver -= GameOver;
        GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().OnNewGame -= NewGame;
    }

}
