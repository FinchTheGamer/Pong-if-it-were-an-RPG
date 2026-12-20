using UnityEngine;

public class GoalScript : MonoBehaviour
{
    [SerializeField] GameObject myPlayer;
    public delegate void DamagePlayer(int byHowMuch, GameObject who);
    public static DamagePlayer OnDamagePlayer;


    void UpdatePlayerHealth(int damage)
    {
        OnDamagePlayer.Invoke(damage, myPlayer);
        //Debug.Log($"I, {gameObject.name}, have updated {myPlayer.name}'s health by {damage}, more or less");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("BallTag"))
        {
            UpdatePlayerHealth(collision.gameObject.GetComponent<BallScript>().BallDamage * -1);
        }
    }

}
