using UnityEngine;
using UnityEngine.UI;

public class GameModeDropdownScript : MonoBehaviour
{
    [SerializeField] Dropdown dropdown;
    GameManagerScript.GameMode gameMode;
    int index;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnEnable()
    {
        gameMode = GameManagerScript.OnGetCurrentGameMode.Invoke();
        if (gameMode == GameManagerScript.GameMode._1v1)
        {
            index = 0;
        }
        if (gameMode == GameManagerScript.GameMode.Singleplayer)
        {
            index = 1;
        }
        dropdown.value = index;
    }
}
