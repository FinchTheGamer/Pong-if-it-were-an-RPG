using UnityEngine;

public class BumperTriggerScript : MonoBehaviour
{
    public delegate void BumperTriggerAction(bool ballInTrigger);
    public BumperTriggerAction OnBumperTrigger;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer != 7 && collision.gameObject.CompareTag("BumperTag"))
        {
            OnBumperTrigger.Invoke(true);
            Debug.Log($"{gameObject.name} called OnBumperTrigger to be {true}");
        }
        
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.layer != 7 && collision.gameObject.CompareTag("BumperTag"))
        {
            OnBumperTrigger.Invoke(false);
            Debug.Log($"{gameObject.name} called OnBumperTrigger to be {false}");
        }
        
    }
}
