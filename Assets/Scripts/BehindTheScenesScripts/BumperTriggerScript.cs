using UnityEngine;

public class BumperTriggerScript : MonoBehaviour
{
    public delegate void BumperTriggerAction(bool ballInTrigger);
    public BumperTriggerAction OnBumperTrigger;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        OnBumperTrigger.Invoke(true);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        OnBumperTrigger.Invoke(false);
    }
}
