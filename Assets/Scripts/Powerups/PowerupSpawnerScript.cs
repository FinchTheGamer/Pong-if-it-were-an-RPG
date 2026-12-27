using UnityEngine;
using System.Collections;
using System.Linq.Expressions;
public class PowerupSpawnerScript : MonoBehaviour
{
    [SerializeField] float cooldownBetweenPowerupSpawns = 1f;
    float powerupCooldownModifier = 1f;
    [SerializeField] GameObject[] powerupSpawned;
    [SerializeField] int maxPowerupsInScene = 3;
    //might be a little dangeorus to listen for CollectPowerup
    bool shouldSpawnPowerups = true;
    private int powerupsInScene = 0;
    public int PowerupsInScene
    {
        get
        {
            return powerupsInScene;
        }
        set
        {
            if (value < 0)
            {
                powerupsInScene = 0;
            }
            else
            {
                powerupsInScene = value;
            }
        }
    }
    public delegate bool GetCanSpawnPowerupsAction();
    public static GetCanSpawnPowerupsAction OnGetCanSpawnPowerups;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        PowerupScript.OnCollectPowerup += PowerupCollected;
        shouldSpawnPowerups = OnGetCanSpawnPowerups.Invoke();
        SetDifficultyDependentValues(BossScript.OnGetCurrentDifficulty.Invoke()); //crazy that that might work
        StartCoroutine(DoSpawnPowerups());
        
        
    }
    void SetDifficultyDependentValues(GameManagerScript.Difficulty difficulty)
    {
        switch((int)difficulty)
        {
            case 0:
                break;
            case 1:
                //easy
                Debug.Log("The powerup spawner knows its easy mode!");
                powerupCooldownModifier = 1.5f;
                break;
            case 2:
                powerupCooldownModifier = 0.5f;
                break;
            case 3:

                powerupCooldownModifier = 0f;
                break;
                
        }
        powerupCooldownModifier *= powerupCooldownModifier;
    }
    protected virtual void SpawnPowerup()
    {
        if (powerupSpawned.Length == 1)
        {
            GameObject clone = Instantiate(powerupSpawned[0], new Vector2(0, 0), Quaternion.identity); //it doesn't matter where since each power up moves itself
        }
        else
        {
            GameObject clone = Instantiate(powerupSpawned[Random.Range(0, powerupSpawned.Length)], new Vector2(0, 0), Quaternion.identity);
        }
        PowerupsInScene++;
    }
    protected IEnumerator DoSpawnPowerups()
    {
        while (shouldSpawnPowerups)
        {


            yield return new WaitForSeconds(cooldownBetweenPowerupSpawns);
            if (powerupsInScene < maxPowerupsInScene)
            {
                SpawnPowerup();
            }


        }
    }
    private void PowerupCollected(float a, int b, float c)
    {
        //a, b, and c are discarded, really
        PowerupsInScene--;
    }
}
