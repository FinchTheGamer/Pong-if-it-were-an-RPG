using UnityEngine;
using System.Collections;
using System.Linq.Expressions;
public class PowerupSpawnerScript : MonoBehaviour
{
    [SerializeField] float cooldownBetweenPowerupSpawns = 1f;
    [SerializeField] GameObject powerupSpawned;
    [SerializeField] int maxPowerupsInScene = 3;
    //might be a little dangeorus to listen for CollectPowerup
    bool shouldSpawnPowerups = true;
    private int powerupsInScene = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        PowerupScript.OnCollectPowerup += PowerupCollected;
        StartCoroutine(DoSpawnPowerups());
        
    }
    protected virtual void SpawnPowerup()
    {
        GameObject clone = Instantiate(powerupSpawned, new Vector2(0, 0), Quaternion.identity); //it doesn't matter where since each power up moves itself
        powerupsInScene++;
    }
    protected IEnumerator DoSpawnPowerups()
    {
        while (shouldSpawnPowerups)
        {


            yield return new WaitForSeconds(cooldownBetweenPowerupSpawns);
            if (maxPowerupsInScene < 3)
            {
                SpawnPowerup();
            }


        }
    }
    private void PowerupCollected(float a, int b, float c)
    {
        //a, b, and c are discarded, really
        powerupsInScene--;
    }
}
