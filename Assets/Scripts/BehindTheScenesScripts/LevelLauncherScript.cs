using UnityEngine;
using UnityEngine.SceneManagement;
public class LevelLauncherScript : MonoBehaviour
{
    private StartGameCanvasScript startGameCanvasScript;
    GameManagerScript GAME;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GAME = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>();
        DontDestroyOnLoad(gameObject);
        ReturnToMenu();
        BossLevelButtonScript.OnStartLevel += LaunchLevel;
    }

    private void LaunchLevel(string LevelToLaunch, GameManagerScript.GameMode gameMode)
    {
        SceneManager.LoadScene(LevelToLaunch);
    }
    public void LaunchMainGame() //who calls this
    {
        LaunchLevel("GameScene", GAME.currentGameMode);
    }
    public void ReturnToMenu() //who calls this?
    {
        LaunchLevel("TitleSceneScreen", GAME.currentGameMode);
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
    {
        startGameCanvasScript = GameObject.FindGameObjectWithTag("StartGameCanvasTag").GetComponent<StartGameCanvasScript>();
    }
    void OnDisable()
    {
        BossLevelButtonScript.OnStartLevel -= LaunchLevel;
    }
    
}
