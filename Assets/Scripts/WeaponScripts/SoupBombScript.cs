using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SoupBombScript : WeaponScript
{
    [SerializeField] GameObject[] chickenSoup;
    bool hasExploded = false;
    void Start()
    {
        Debug.Log($"Running Start() of {gameObject.name}");
        OnSubLaunchWeapon += SubLaunchWeapon;
        OnSubLaunchWeaponWithPresetLinearVelocity += SubLaunchWeapon;
    }
    public override void OnBirth(GameObject player, bool isSubWeapon)
    {
        myPlayer = player;
        WeaponSpeed = 2;
        amISubWeapon = isSubWeapon;
        Debug.Log($"My name is {gameObject.name}. Do I have a player? {myPlayer != null}.");
        if (myPlayer != null)
        {
            Debug.Log($"If so, their name is {myPlayer.name}");
        }
        endingpointDistanceFromStart = new Vector2(0, 5);
        weaponDirection = player.GetComponent<PlayerScript>().myDirection;
        //gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        transform.rotation = Quaternion.Euler(0, 0, 0);
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        weaponDirection = 3;
    }
    protected override IEnumerator DoAttack()
    {
        rigidbody2D.linearVelocityX = WeaponSpeed * weaponDirection;
        yield return new WaitForSeconds(3);
        if (!hasExploded)
        {
            Explode();
        }
    }
    void Explode()
    {
        hasExploded = true;
        Debug.Log("KABOOM");
        OnSubLaunchWeaponWithPresetLinearVelocity.Invoke(chickenSoup[0], transform.position + new Vector3(0,1), myPlayer, new Vector2(0, (1 * WeaponSpeed * 1.5f) ));
        OnSubLaunchWeaponWithPresetLinearVelocity.Invoke(chickenSoup[1], transform.position + new Vector3(1,-1), myPlayer, new Vector2((1 * WeaponSpeed * 1.5f), (-1 * WeaponSpeed * 1.5f)));
        OnSubLaunchWeaponWithPresetLinearVelocity.Invoke(chickenSoup[2], transform.position + new Vector3(-1, -1), myPlayer, new Vector2((-1 * WeaponSpeed * 1.5f), (-1 * WeaponSpeed)));
        Destroy(gameObject);
    }
    //protected override void SubLaunchWeapon(GameObject what, Vector2 where)
    //{
    //    GameObject createdWeapon = Instantiate(what, where, Quaternion.Euler(0, 0, 0));
    //    createdWeapon.GetComponent<WeaponScript>().OnBirth(myPlayer);
    //    //createdWeapon.GetComponent<WeaponScript>().OnAttack();
    //}
    private void OnDestroy()
    {
        OnSubLaunchWeapon -= SubLaunchWeapon;
        OnSubLaunchWeaponWithPresetLinearVelocity -= SubLaunchWeapon;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject != myPlayer)
        {
            if (!amISubWeapon)
            {
                Explode();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
    }
}
