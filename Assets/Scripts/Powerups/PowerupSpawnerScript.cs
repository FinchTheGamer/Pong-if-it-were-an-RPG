using UnityEngine;
using System.Collections;
public class PowerupSpawnerScript : MonoBehaviour
{
    [SerializeField] float cooldownBetweenPowerupSpawns = 10f;
    [SerializeField] GameObject powerupSpawned;
    bool shouldSpawnPowerups = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    // Update is called once per frame
    void Update()
    {
        
    }
    protected virtual void SpawnPowerup()
    {
        Instantiate(powerupSpawned, new Vector2(Random.Range(-7, 8), Random.Range(-4, 5)), Quaternion.identity);
    }
    protected IEnumerator DoSpawnPowerups()
    {
        while (shouldSpawnPowerups)
        {
            SpawnPowerup();
            yield return new WaitForSeconds(cooldownBetweenPowerupSpawns);
        }
    }
}
