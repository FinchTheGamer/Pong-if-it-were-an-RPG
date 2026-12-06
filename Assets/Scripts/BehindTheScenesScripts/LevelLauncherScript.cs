using UnityEngine;
using UnityEngine.SceneManagement;
public class LevelLauncherScript : MonoBehaviour
{
    private StartGameCanvasScript startGameCanvasScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        ReturnToMenu();
        BossLevelButtonScript.OnStartLevel += LaunchLevel;
    }

    private void LaunchLevel(string LevelToLaunch)
    {
        SceneManager.LoadScene(LevelToLaunch);
    }
    public void LaunchMainGame()
    {
        LaunchLevel("GameScene");
    }
    public void ReturnToMenu()
    {
        LaunchLevel("TitleSceneScreen");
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
