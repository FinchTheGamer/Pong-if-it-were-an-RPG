using UnityEngine;

public class BumperTriggerScript : MonoBehaviour
{
    public delegate void BumperTriggerAction(bool ballInTrigger);
    public BumperTriggerAction OnBumperTrigger;
    void Start()
    {
        gameObject.GetComponent<Rigidbody2D>().excludeLayers = LayerMask.GetMask("Wall");
        gameObject.GetComponent<Rigidbody2D>().excludeLayers = LayerMask.GetMask("Bumper");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"The trigger {gameObject.name} isn't touching the wall: {collision.gameObject.layer != 7}. It is also not touching the bumper: {collision.gameObject.CompareTag("BumperTag")}. If both of these are true, then it'll move forward");
        Debug.Log($"I did contact something, at least. Its called {collision.gameObject.name}");
        OnBumperTrigger.Invoke(true);
        Debug.Log($"{gameObject.name} called OnBumperTrigger to be {true}");

    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        //OnBumperTrigger.Invoke(false);
    }
}
//if things aren't working out... we could just have the thing withdraw automatically after a set period of time

//so what is going on is that both are moving back and forth... but only the south is moving bonus times}


//if (collision.gameObject.layer != 7 && !collision.gameObject.CompareTag("BumperTag"))
//{
//    OnBumperTrigger.Invoke(true);
//    Debug.Log($"{gameObject.name} called OnBumperTrigger to be {true}");
//}
//if (collision.gameObject.layer != 7 && !collision.gameObject.CompareTag("BumperTag"))
//{
//    OnBumperTrigger.Invoke(false);
//    Debug.Log($"{gameObject.name} called OnBumperTrigger to be {false}");
//}
