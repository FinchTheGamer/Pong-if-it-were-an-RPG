using UnityEngine;
using System.Collections;
using System.Linq.Expressions;
public class PowerupSpawnerScript : MonoBehaviour
{
    [SerializeField] float cooldownBetweenPowerupSpawns = 1f;
    [SerializeField] GameObject powerupSpawned;
    bool shouldSpawnPowerups = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        StartCoroutine(DoSpawnPowerups());

    }
    protected virtual void SpawnPowerup()
    {
        GameObject clone = Instantiate(powerupSpawned, new Vector2(0, 0), Quaternion.identity); //it doesn't matter where since each power up moves itself
    }
    protected IEnumerator DoSpawnPowerups()
    {
        while (shouldSpawnPowerups)
        {


            yield return new WaitForSeconds(cooldownBetweenPowerupSpawns);
            SpawnPowerup();

        }
    }
}
