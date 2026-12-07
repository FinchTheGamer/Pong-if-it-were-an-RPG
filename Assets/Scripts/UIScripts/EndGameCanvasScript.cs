
using UnityEngine;

using UnityEngine.UI;

public class EndGameCanvasScript : MonoBehaviour
{
    [SerializeField] private GameObject EndGamePanel;
    [SerializeField] private Button ReturnToMenuButton;
    [SerializeField] private GameObject ScoreText;
    [SerializeField] private GameObject GameOverLiteralText; //like literally Game Over
    public delegate GameManagerScript.PlayerEndGameScore[] GetPlayerScore(); // crazy that they let me do that with structs
    public GetPlayerScore OnGetPlayerScore;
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

    void GameOver(GameManagerScript.WinCondition wasTheGameWonOrLost)
    {
        EndGamePanel.SetActive(true);
        UpdateScoreText();
        if (wasTheGameWonOrLost == GameManagerScript.WinCondition.WIN)
        {
            GameOverLiteralText.GetComponent<Text>().text = "YOU WIN";
        }
        else if(wasTheGameWonOrLost == GameManagerScript.WinCondition.LOSE)
        {
            GameOverLiteralText.GetComponent<Text>().text = "GAME OVER";
        }
        else
        {
            GameOverLiteralText.GetComponent<Text>().text = "NULL ENDING";
        }
    }
    private void UpdateScoreText()
    {
        GameManagerScript.PlayerEndGameScore[] scoresOfPlayers = OnGetPlayerScore.Invoke(); //incredible
        ScoreText.GetComponent<Text>().text = $"Player 1 Score: {scoresOfPlayers[0].playerScore} Lives Left: {scoresOfPlayers[0].playerHealth}\r\nPlayer 2 Score {scoresOfPlayers[1].playerScore}: Lives Left: {scoresOfPlayers[1].playerHealth}";
        foreach (GameManagerScript.PlayerEndGameScore healthNscore in scoresOfPlayers)
        {
            Debug.Log($"health: {healthNscore.playerHealth} score: {healthNscore.playerScore}");
        }
    }

    private void OnDestroy()
    {
        GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().OnGameOver -= GameOver;
        GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().OnNewGame -= NewGame;
    }

}
