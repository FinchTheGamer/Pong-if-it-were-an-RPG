using UnityEngine;
using UnityEngine.UI;

public class StartGameCanvasScript : MonoBehaviour
{
    public Button playButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playButton.onClick.AddListener(GameObject.FindGameObjectWithTag("LevelLauncherTag").GetComponent<LevelLauncherScript>().LaunchMainGame);
        playButton.onClick.AddListener(GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().NewGame);
    }

    
}
