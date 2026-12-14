using UnityEngine;

public class BumperTriggerScript : MonoBehaviour
{
    public delegate void BumperTriggerAction(bool ballInTrigger);
    public BumperTriggerAction OnBumperTrigger;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"The trigger {gameObject.name} isn't touching the wall: {collision.gameObject.layer != 7}. It is also not touching the bumper: {collision.gameObject.CompareTag("BumperTag")}. If both of these are true, then it'll move forward");
        if (collision.gameObject.layer != 7 && !collision.gameObject.CompareTag("BumperTag"))
        {
            OnBumperTrigger.Invoke(true);
            Debug.Log($"{gameObject.name} called OnBumperTrigger to be {true}");
        }

    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer != 7 && !collision.gameObject.CompareTag("BumperTag"))
        {
            OnBumperTrigger.Invoke(false);
            Debug.Log($"{gameObject.name} called OnBumperTrigger to be {false}");
        }

    }
}

//so what is going on is that both are moving back and forth... but only the south is moving bonus times}
