using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class WeaponScript : MonoBehaviour
{
    protected GameObject myPlayer;
    public GameObject MyPlayer
    {
        get
        {
            return myPlayer;
        }
        protected set { myPlayer = value; }

    }
    protected Vector2 endingpointDistanceFromStart;
    protected Vector2 startingPosition = new Vector2(0, -1); //this is calculated in relative to the player
    //can actually mean different things depending on the weapon
    protected float goalDegreesRotated = 180;
    protected float arcHeight = 1f;
    protected float duration = 1;
    protected int weaponDirection = 0;
    public float WeaponDamage { get; protected set; } = 1;
    public float thisWeaponCooldown = 2;
    public float WeaponSpeed { get; protected set; } = 520; //in this script it means rotation speed, but it can mean whatever is necessary
    public int weaponID;
    public bool amISubWeapon = false;
    protected Rigidbody2D rigidbody2D;
    public delegate void SublaunchWeapon(GameObject what, Vector2 where, GameObject originalPlayer);
    public SublaunchWeapon OnSubLaunchWeapon; //for when weapon launches a weapon
    public delegate void SubLaunchWeaponWithPresetLinearVelocity(GameObject what, Vector2 where, GameObject originalPlayer, Vector2 goingWhere);
    public SubLaunchWeaponWithPresetLinearVelocity OnSubLaunchWeaponWithPresetLinearVelocity;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnSubLaunchWeapon += SubLaunchWeapon;
        OnSubLaunchWeaponWithPresetLinearVelocity += SubLaunchWeapon;
    }
    public virtual void OnBirth(GameObject player, bool isSubWeapon)
    {
        myPlayer = player;
        amISubWeapon = isSubWeapon;
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        Debug.Log(myPlayer.name);
        endingpointDistanceFromStart = new Vector2(0, 1);
        weaponDirection = player.GetComponent<PlayerScript>().myDirection;
        rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
        transform.rotation = Quaternion.Euler(0, 0, -138);
    }
    public virtual void OnBirth(GameObject player, Vector2 goingWhere, bool isSubWeapon)
    {
        myPlayer = player;
        amISubWeapon = isSubWeapon;
        Debug.Log($"My name is {gameObject.name}. My player is {myPlayer}.");
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        Debug.Log(myPlayer.name);
        endingpointDistanceFromStart = new Vector2(0, 1);
        weaponDirection = player.GetComponent<PlayerScript>().myDirection;
        rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
        transform.rotation = Quaternion.Euler(0, 0, -138);
        rigidbody2D.linearVelocity = goingWhere;
    }
    public void OnAttack()
    {
        StartCoroutine(DoAttack());
    }
    protected virtual IEnumerator DoAttack()
    {
        Debug.Log("I'm doing attack");
        transform.position = (Vector2)transform.position + startingPosition;
        Debug.Log(transform.position);
        

        float degreesRotated = 0;
        Vector3 snapshotPlayerPosition = myPlayer.transform.position;
        while (goalDegreesRotated > degreesRotated)
        {
            transform.position += (myPlayer.transform.position - snapshotPlayerPosition); // the distance
            snapshotPlayerPosition = myPlayer.transform.position;

            transform.RotateAround(snapshotPlayerPosition, Vector3.forward * weaponDirection, WeaponSpeed * Time.deltaTime);
            degreesRotated += WeaponSpeed * Time.deltaTime;
            /* 30 is the speed, multiplying by direction reverses for player */
            yield return null;
        }
        StartCoroutine(Dissipate());
    }
    protected virtual IEnumerator Dissipate()
    {
        Destroy(gameObject);
        yield return null;
    }
    protected virtual void SubLaunchWeapon(GameObject what, Vector2 where, GameObject originalPlayer)
    {
        GameObject createdWeapon = Instantiate(what, where, Quaternion.Euler(0, 0, 0));
        createdWeapon.GetComponent<WeaponScript>().OnBirth(originalPlayer, true);
        createdWeapon.GetComponent<WeaponScript>().OnAttack();
    }
    protected virtual void SubLaunchWeapon(GameObject what, Vector2 where, GameObject originalPlayer, Vector2 goingWhere)
    {
        GameObject createdWeapon = Instantiate(what, where, Quaternion.Euler(0, 0, 0));
        createdWeapon.GetComponent<WeaponScript>().OnBirth(originalPlayer, true);
        //.GetComponent<WeaponScript>().OnAttack();
        createdWeapon.GetComponent<WeaponScript>().rigidbody2D.linearVelocity = goingWhere;
    }
    private void OnDestroy()
    {
        OnSubLaunchWeapon -= SubLaunchWeapon;
        OnSubLaunchWeaponWithPresetLinearVelocity -= SubLaunchWeapon;
    }
}
