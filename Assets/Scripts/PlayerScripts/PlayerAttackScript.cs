using System.Collections;
using UnityEngine;

public class PlayerAttackScript : MonoBehaviour
{
    GameObject player;
    PlayerScript playerScript;
    PlayerControllerScript playerControllerScript;
    Vector2 weaponSpawnOffset;
    float cooldown = 1;
    bool canAttack = true;
    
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
        OnWeaponSet(playerScript.weapon); 
    }

   
    void OnWeaponSet(GameObject weapon) //this has to run before OnBirth!
    {
        //OnLaunchAttack += weapon.GetComponent<WeaponScript>().OnAttack; //now this is crazy!
        cooldown = weapon.GetComponent<WeaponScript>().thisWeaponCooldown;
       
    }
    private void OnDisable()
    {
        playerControllerScript.OnPlayerAttack -= Attack;
    }
    void Attack()
    {
        if (canAttack)
        {
            //we need to start an attack here...
            GameObject createdWeapon = Instantiate(playerScript.weapon, player.transform.position + (Vector3)weaponSpawnOffset, Quaternion.Euler(0,0,0));
            createdWeapon.GetComponent<WeaponScript>().OnBirth(player, false);
            createdWeapon.GetComponent<WeaponScript>().OnAttack();
            canAttack = false;
            StartCoroutine(Cooldown());
        }
      
    }
    IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(cooldown); //should each weapon have a cooldown?
        canAttack = true;
    }
}
