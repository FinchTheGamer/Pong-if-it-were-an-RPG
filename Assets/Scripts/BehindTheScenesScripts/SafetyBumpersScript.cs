using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SafetyBumpersScript : MonoBehaviour
{
    [SerializeField] GameObject northBumper;
    [SerializeField] GameObject southBumper;
    [SerializeField] GameObject westBumper;
    [SerializeField] GameObject eastBumper;
    [SerializeField] GameObject northBumperTrigger;
    [SerializeField] GameObject southBumperTrigger;
    [SerializeField] GameObject westBumperTrigger;
    [SerializeField] GameObject eastBumperTrigger;
    //Never use these ^
    [SerializeField] float bumperSpeed = 0.2f;
    public enum BumperDirection
    {
        North,
        South,
        West,
        East,
        Northwest,
        Northeast,
        Southwest,
        Southeast
    }

    public struct Bumper
    {
        public GameObject bumperGameObject;
        public GameObject bumperTriggerGameObject;
        public BumperDirection directionID;
        public Vector2 directionToShow;
        public bool isInTrigger;

        public Bumper(GameObject b, GameObject t, BumperDirection bd, Vector2 v2, bool intrigger)
        {
            bumperGameObject = b;
            bumperTriggerGameObject = t;
            directionID = bd;
            directionToShow = v2;
            isInTrigger = intrigger;
        }
    }
    Bumper NorthBumper;
    Bumper SouthBumper;
    Bumper WestBumper;
    Bumper EastBumper;
    List<Bumper> Bumpers = new List<Bumper>();
    //why don't we just make it so that bumpers are triggers that instantly change to not trigger? because the ball could get stuck
    void Start()
    {
        NorthBumper = new Bumper(northBumper, northBumperTrigger, BumperDirection.North, new Vector2(0,-1), false);
        SouthBumper = new Bumper(southBumper, southBumperTrigger, BumperDirection.South, new Vector2(0, 1), false);
        WestBumper = new Bumper(westBumper, westBumperTrigger, BumperDirection.West, new Vector2(1,0), false);
        EastBumper = new Bumper(eastBumper, eastBumperTrigger, BumperDirection.East, new Vector2(-1,0), false);
        Bumpers.Add(NorthBumper);
        Bumpers.Add(SouthBumper);
        Bumpers.Add(WestBumper);
        Bumpers.Add(EastBumper);
        Debug.Log($"Bumpers: {Bumpers} I'll also print below");
        //I suck at coding
        BumperScript.OnBumperTriggered += UpdateIsInBumper;
        StartCoroutine(UpdateLoop());
    }
    IEnumerator UpdateLoop()
    {
        for (int i = 0; i < Bumpers.Count; i++)
        {
            if (Bumpers[i].isInTrigger)
            {
                //then we need to check if its still there
                //StartCoroutine(CheckIfBallIsInTriggerAfterSeconds(Bumpers[i], 3));
                StartCoroutine(MoveBumper(Bumpers[i], Bumpers[i].isInTrigger));
            }
            yield return null;
        }

    }
    IEnumerator CheckIfBallIsInTriggerAfterSeconds(Bumper bumper, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (bumper.isInTrigger)
        {
            Debug.Log("Its in the bumper!!!!");
        }

    } //when will this run....
    IEnumerator MoveBumper(Bumper bumper, bool toOrFro)
    {
        Vector3 snapshotOfCurrentPosition = bumper.bumperGameObject.transform.position;
        Debug.Log($"Beginning move {bumper.bumperGameObject.name} {toOrFro} (true for to and false for fro)");
        if (toOrFro)
        {
            
            //
            var goalPosition = snapshotOfCurrentPosition + (Vector3)bumper.directionToShow;
            while (Vector3.Distance(bumper.bumperGameObject.transform.position, goalPosition) > 0.01f)
            {
                bumper.bumperGameObject.transform.position = Vector3.MoveTowards(bumper.bumperGameObject.transform.position, goalPosition, bumperSpeed);
                Debug.Log($"Snapshot of current position: {snapshotOfCurrentPosition}");
                Debug.Log($"Current position: {bumper.bumperGameObject.transform.position} and direction to {bumper.directionToShow}");
                Debug.Log($"Goal position: {bumper.bumperGameObject.transform.position + (Vector3)bumper.directionToShow}");
                Debug.Log(Vector3.Distance(bumper.bumperGameObject.transform.position, bumper.bumperGameObject.transform.position + (Vector3)bumper.directionToShow));
                yield return null;
                
            }
            bumper.bumperGameObject.transform.position = goalPosition;
            //Debug stuff... maybe temp
            yield return new WaitForSeconds(3);
            StartCoroutine(ReturnBumper(bumper));
        }
        else
        {
            var goalPosition = snapshotOfCurrentPosition - (Vector3)bumper.directionToShow;
            while(Vector3.Distance(bumper.bumperGameObject.transform.position, bumper.bumperGameObject.transform.position - (Vector3)bumper.directionToShow) > 0.1f)
            {
                bumper.bumperGameObject.transform.position = Vector3.MoveTowards(bumper.bumperGameObject.transform.position, goalPosition, bumperSpeed);
                yield return null;
            }
            bumper.bumperGameObject.transform.position = goalPosition;
        }
        
    }
    IEnumerator ReturnBumper(Bumper bumper)
    {
        Debug.Log("Returning bumper...");
        Vector3 snapshotOfCurrentPosition = bumper.bumperGameObject.transform.position; 
        var goalPosition = snapshotOfCurrentPosition - (Vector3)bumper.directionToShow;
        while (Vector3.Distance(bumper.bumperGameObject.transform.position, goalPosition) > 0.01f)
        {
            bumper.bumperGameObject.transform.position = Vector3.MoveTowards(bumper.bumperGameObject.transform.position, goalPosition, bumperSpeed);
            Debug.Log($"Snapshot of current position: {snapshotOfCurrentPosition}");
            Debug.Log($"Current position: {bumper.bumperGameObject.transform.position} and direction to {bumper.directionToShow}");
            Debug.Log($"Goal position: {bumper.bumperGameObject.transform.position - (Vector3)bumper.directionToShow}");
            Debug.Log(Vector3.Distance(bumper.bumperGameObject.transform.position, bumper.bumperGameObject.transform.position + (Vector3)bumper.directionToShow));
            yield return null;

        }
        bumper.bumperGameObject.transform.position = goalPosition;
    }
    private void OnDisable()
    {
        BumperScript.OnBumperTriggered -= UpdateIsInBumper;
    }
    private void UpdateIsInBumper(GameObject bumper, bool isInTriggerOrNot, BumperDirection directionID)
    {
      //how are we going to update the bumper..
      for (int i = 0; i < Bumpers.Count; i++)
      {
            if (Bumpers[i].directionID == directionID)
            {
                Bumpers[i] = new Bumper(Bumpers[i].bumperGameObject, Bumpers[i].bumperTriggerGameObject, Bumpers[i].directionID, Bumpers[i].directionToShow, isInTriggerOrNot);
            }
      }
        /*iterates through Bumpers to see if there is a bumper that matches the requested bumper's direction ID.
         * if there is, update its trigger bool*/
    }
    [ContextMenu("Trigger move north bumper")] void MoveNorthBumper()
    {
        StartCoroutine(MoveBumper(NorthBumper, true));
    }
    [ContextMenu("Trigger move south bumper")] void MoveSouthBumper()
    {
        StartCoroutine(MoveBumper(SouthBumper, true));
    }
    [ContextMenu("Trigger move north bumper backwards")] void MoveNorthBumperBack()
    {
        StartCoroutine(MoveBumper(NorthBumper, false));
    }
    [ContextMenu("Trigger move south bumper backwards")] void MoveSouthBumperBack()
    {
        StartCoroutine(MoveBumper(SouthBumper, false)); //for some reason, if you move up, then back, then up again... it gets weird
    }
}
