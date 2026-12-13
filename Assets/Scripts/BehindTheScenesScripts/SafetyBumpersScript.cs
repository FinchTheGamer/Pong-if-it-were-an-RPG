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
    List<Bumper> Bumpers;
    //why don't we just make it so that bumpers are triggers that instantly change to not trigger? because the ball could get stuck
    void Start()
    {
        NorthBumper = new Bumper(northBumper, northBumperTrigger, BumperDirection.North, Vector2.zero, false);
        SouthBumper = new Bumper(southBumper, southBumperTrigger, BumperDirection.South, Vector2.zero, false);
        WestBumper = new Bumper(westBumper, westBumperTrigger, BumperDirection.West, Vector2.zero, false);
        EastBumper = new Bumper(eastBumper, eastBumperTrigger, BumperDirection.East, Vector2.zero, false);
        Bumpers.Add(NorthBumper);
        Bumpers.Add(SouthBumper);
        Bumpers.Add(WestBumper);
        Bumpers.Add(EastBumper);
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
                StartCoroutine(CheckIfBallIsInTriggerAfterSeconds(Bumpers[i], 3));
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
}
