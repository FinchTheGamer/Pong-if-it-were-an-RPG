using UnityEngine;

public class BumperScript : MonoBehaviour
{
    public delegate void BumperTriggered(GameObject bumper, bool isBallInTrigger, SafetyBumpersScript.BumperDirection bumperID);
    public static BumperTriggered OnBumperTriggered;
    [SerializeField] SafetyBumpersScript.BumperDirection myDirectionID;
    [SerializeField] GameObject myTrigger;
    void Start()
    {
        myTrigger.GetComponent<BumperTriggerScript>().OnBumperTrigger += ReceiveAndSendOnTrigger;
    }
    void ReceiveAndSendOnTrigger(bool isInTrigger)
    {
        //I can't name a function for my life
        OnBumperTriggered.Invoke(gameObject, isInTrigger, myDirectionID);
    }
    private void OnDisable()
    {
        myTrigger.GetComponent<BumperTriggerScript>().OnBumperTrigger -= ReceiveAndSendOnTrigger;
    }
}
