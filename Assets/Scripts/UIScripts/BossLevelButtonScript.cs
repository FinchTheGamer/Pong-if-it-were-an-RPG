using UnityEngine;
using UnityEngine.UI;

public class BossLevelButtonScript : MonoBehaviour
{
    public delegate void StartLevel(string nameOfLevel, GameManagerScript.GameMode gameMode);
    public static StartLevel OnStartLevel;
    [SerializeField] private string levelThisBossOpensTo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.GetComponent<Button>().onClick.AddListener(OnThisButtonClick);
    }
    void OnThisButtonClick()
    {
        OnStartLevel.Invoke(levelThisBossOpensTo, GameManagerScript.OnGetCurrentGameMode.Invoke());
    }
}
