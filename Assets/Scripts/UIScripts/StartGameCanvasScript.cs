using UnityEngine;
using UnityEngine.UI;

public class StartGameCanvasScript : MonoBehaviour
{
    public Button playButton;
    public Button BossSelectScreenActivate;
    public GameObject StartScreenPanel;
    public GameObject BossSelectScreenPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playButton.onClick.AddListener(GameObject.FindGameObjectWithTag("LevelLauncherTag").GetComponent<LevelLauncherScript>().LaunchMainGame);
        playButton.onClick.AddListener(GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().NewGame);
        BossSelectScreenActivate.onClick.AddListener(ChangeToBossSelectScreen);
        //BossSelectScreenActivate.onClick.AddListener(GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().NewGame);
        ChangeToStartScreen();
    }
    void ChangeToBossSelectScreen()
    {
        StartScreenPanel.SetActive(false);
        BossSelectScreenPanel.SetActive(true);
    }
    void ChangeToStartScreen()
    {
        StartScreenPanel.SetActive(true);
        BossSelectScreenPanel.SetActive(false);
    }


}
