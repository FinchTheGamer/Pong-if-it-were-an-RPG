using UnityEngine;

public class PlayerAttackScript : MonoBehaviour
{
    GameObject player;
    PlayerScript playerScript;
    PlayerControllerScript playerControllerScript;
    Vector2 weaponSpawnOffset;
    
    public delegate void LaunchAttackAction();
    public LaunchAttackAction OnLaunchAttack; //the difference between launch and the other is that this one belongs to PlayerAttackScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        weaponSpawnOffset = Vector2.zero;
        player = transform.parent.gameObject;
        playerScript = player.GetComponent<PlayerScript>();
        playerControllerScript = player.GetComponentInChildren<PlayerControllerScript>();
        playerControllerScript.OnPlayerAttack += Attack;
        //OnWeaponSet(playerScript.weapon);
    }

   
    void OnWeaponSet(GameObject weapon)
    {
       OnLaunchAttack += weapon.GetComponent<WeaponScript>().OnAttack; //now this is crazy!
    }
    private void OnDisable()
    {
        playerControllerScript.OnPlayerAttack -= Attack;
    }
    void Attack()
    {
        //we need to start an attack here...
        GameObject createdWeapon = Instantiate(playerScript.weapon, player.transform.position + (Vector3)weaponSpawnOffset, Quaternion.identity);
        createdWeapon.GetComponent<WeaponScript>().OnBirth(player);
        createdWeapon.GetComponent<WeaponScript>().OnAttack();
    }
}
