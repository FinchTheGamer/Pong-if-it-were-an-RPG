using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [SerializeField] int playerID;
    public int PlayerSpeed { get; private set; } = 10;
    public int PlayerHealth { get; private set; } = 5;
    public int PlayerScore { get; private set; } = 0;

    private Color playerTint;
    public Color PlayerTint { get { return playerTint; } private set { playerTint = value; } }
    private GameManagerScript GAME;
    public delegate void UpdatePlayerScoreOrHealth(GameObject thePlayer, int theHealth, int theScore);
    public static UpdatePlayerScoreOrHealth OnUpdatePlayerScoreOrHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GAME = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>();
        OnUpdatePlayerScoreOrHealth.Invoke(gameObject, PlayerHealth, PlayerScore);
        BossScript.OnBestowScore += AddOrSubtractToScore;
        transform.localScale = new Vector3(1.5f, 1, 1);
        if (playerID == 1)
        {
            playerTint = Color.blue;
        }
        else if (playerID == 2)
        {
            playerTint = Color.red;
        }
    }
    private void AddOrSubtractToScore(int howMuch, GameObject player)
    {
        PlayerScore += howMuch;
        if (player == gameObject)
        {
            OnUpdatePlayerScoreOrHealth.Invoke(gameObject, PlayerHealth, PlayerScore);
        }
    }
    private void AddOrSubtractToHealth(int howMuch)
    {
        PlayerHealth += howMuch;
        OnUpdatePlayerScoreOrHealth.Invoke(gameObject, PlayerHealth, PlayerScore);
    }
    
}
