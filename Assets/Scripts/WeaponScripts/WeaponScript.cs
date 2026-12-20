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
    protected Vector2 startingPosition = new Vector2(1,0); //this is calculated in relative to the player
    protected float goalDegreesRotated = 180;
    protected float arcHeight = 1f;
    protected float duration = 1;
    protected int weaponDirection = 0;
    public float WeaponDamage { get; protected set; } = 1;
    public float thisWeaponCooldown = 2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }
    public virtual void OnBirth(GameObject player)
    {
        myPlayer = player;
        endingpointDistanceFromStart = new Vector2(0, -1);
        weaponDirection = player.GetComponent<PlayerScript>().myDirection;
        gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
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

            transform.RotateAround(snapshotPlayerPosition, Vector3.forward * weaponDirection, 180 * Time.deltaTime);
            degreesRotated += 180 * Time.deltaTime;
            /* 30 is the speed, multiplying by direction reverses for player */
            yield return null;
        }
        yield return new WaitForSeconds(1f);
        StartCoroutine(Dissipate());
    }
    protected virtual IEnumerator Dissipate()
    {
        Destroy(gameObject);
        yield return null;
    }

}
