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
    }
    public void OnAttack()
    {
        StartCoroutine(DoAttack());
    }
    protected virtual IEnumerator DoAttack()
    {
        for (int i = 0; i < 10; i++)
        {
            transform.position = new Vector2(transform.position.x + Time.deltaTime, transform.position.y);
            yield return null;
        }
        StartCoroutine(Dissipate());
    }
    protected virtual IEnumerator Dissipate()
    {
        Destroy(gameObject);
        yield return null;
    }

}
