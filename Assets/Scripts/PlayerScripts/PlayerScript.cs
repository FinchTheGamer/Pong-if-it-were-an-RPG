using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [SerializeField] int playerID;
    [SerializeField] public GameObject myGoal;
    public int PlayerSpeed { get; private set; } = 10;
    public int PlayerHealth { get; private set; } = 5;
    public int PlayerScore { get; private set; } = 0;

    private Color playerTint;
    public Color PlayerTint { get { return playerTint; } private set { playerTint = value; } }
    private GameObject GAME_Manager;
    private GameManagerScript GAME;
    public delegate void UpdatePlayerScoreOrHealth(GameObject thePlayer, int theHealth, int theScore);
    public static UpdatePlayerScoreOrHealth OnUpdatePlayerScoreOrHealth;
    public delegate void DieAction(GameObject who);
    public static DieAction OnDie;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GAME_Manager = GameObject.FindGameObjectWithTag("GameController");
        GAME = GAME_Manager.GetComponent<GameManagerScript>();

        BossScript.OnBestowScore += AddOrSubtractToScore;
        GoalScript.OnDamagePlayer += AddOrSubtractToHealth;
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
    void Update()
    {
        if (PlayerHealth <= 0)
        {
            Debug.Log("I have died! calling die...");
            Die();
        }
    }
    private void AddOrSubtractToScore(int howMuch, GameObject player)
    {
        if (player == gameObject)
        {
            PlayerScore += howMuch;
            OnUpdatePlayerScoreOrHealth.Invoke(gameObject, PlayerHealth, PlayerScore);
        }
    }
    private void AddOrSubtractToHealth(int howMuch, GameObject who)
    {
        if (who == gameObject)
        {
            Debug.Log($"Health updated by {howMuch} for {who}");
            PlayerHealth += howMuch;
            OnUpdatePlayerScoreOrHealth.Invoke(gameObject, PlayerHealth, PlayerScore);
        }
    }
    private void Die()
    {
        Debug.Log("Die() called! invoking OnDie");
        OnDie.Invoke(gameObject);
        Destroy(gameObject);
    }
    private void OnDestroy()
    {
        BossScript.OnBestowScore -= AddOrSubtractToScore;
        GoalScript.OnDamagePlayer -= AddOrSubtractToHealth;
    }
}
