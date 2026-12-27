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
    [SerializeField] GameObject northeastBumper;
    [SerializeField] GameObject northwestBumper;
    [SerializeField] GameObject southeastBumper;
    [SerializeField] GameObject southwestBumper;
    [SerializeField] GameObject northeastBumperTrigger;
    [SerializeField] GameObject northwestBumperTrigger;
    [SerializeField] GameObject southeastBumperTrigger;
    [SerializeField] GameObject southwestBumperTrigger;
    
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

    [System.Serializable]public class Bumper //the problem the whole time was that bumper was a struct, not a class. This meant it couldn't be passed by reference.
    {
        public GameObject bumperGameObject;
        public GameObject bumperTriggerGameObject;
        public BumperDirection directionID;
        public Vector2 directionToShow;
        public bool isInTrigger;
        public bool isMoving;
        public Vector2 startingPosition;

        public Bumper(GameObject b, GameObject t, BumperDirection bd, Vector2 v2, bool intrigger, bool im, Vector2 st)
        {
            bumperGameObject = b;
            bumperTriggerGameObject = t;
            directionID = bd;
            directionToShow = v2;
            isInTrigger = intrigger;
            isMoving = im;
            startingPosition = st;
        }
    }
    Bumper NorthBumper;
    Bumper SouthBumper;
    Bumper WestBumper;
    Bumper EastBumper;
    Bumper NorthwestBumper;
    Bumper NortheastBumper;
    Bumper SouthwestBumper;
    Bumper SoutheastBumper;
    List<Bumper> Bumpers = new List<Bumper>();
    bool continueGame = true;
    int DEBUGnorthbumpermovesran = 0;
    //why don't we just make it so that bumpers are triggers that instantly change to not trigger? because the ball could get stuck
    void Start()
    {
        NorthBumper = new Bumper(northBumper, northBumperTrigger, BumperDirection.North, new Vector2(0,-1), false, false, northBumper.transform.position);
        SouthBumper = new Bumper(southBumper, southBumperTrigger, BumperDirection.South, new Vector2(0, 1), false, false, southBumper.transform.position);
        WestBumper = new Bumper(westBumper, westBumperTrigger, BumperDirection.West, new Vector2(1,0), false, false, westBumper.transform.position);
        EastBumper = new Bumper(eastBumper, eastBumperTrigger, BumperDirection.East, new Vector2(-1,0), false, false, eastBumper.transform.position);
        NorthwestBumper = new Bumper(northwestBumper, northwestBumperTrigger, BumperDirection.Northwest, new Vector2(1, -1), false, false, northwestBumper.transform.position); //could probably add that last one in the class
        NortheastBumper = new Bumper(northeastBumper, northeastBumperTrigger, BumperDirection.Northeast, new Vector2(-1, -1), false, false, northeastBumper.transform.position);
        SouthwestBumper = new Bumper(southwestBumper, southwestBumperTrigger, BumperDirection.Southwest, new Vector2(1, 1), false, false, southwestBumper.transform.position);
        SoutheastBumper = new Bumper(southeastBumper, southeastBumperTrigger, BumperDirection.Southeast, new Vector2(-1, 1), false, false, southeastBumper.transform.position);


        Bumpers.Add(NorthBumper);
        Bumpers.Add(SouthBumper);
        Bumpers.Add(WestBumper);
        Bumpers.Add(EastBumper);
        Bumpers.Add(NorthwestBumper);
        Bumpers.Add(NortheastBumper);
        Bumpers.Add(SouthwestBumper);
        Bumpers.Add(SoutheastBumper);
        Debug.Log($"Bumpers: {Bumpers} I'll also print below");
        //I suck at coding
        BumperScript.OnBumperTriggered += UpdateIsInBumper;
        StartCoroutine(UpdateLoop());
    }
    IEnumerator UpdateLoop()
    {
        while(continueGame)
        {
            for (int i = 0; i < Bumpers.Count; i++)
            {
                if (Bumpers[i].isInTrigger)
                {
                    //then we need to check if its still there
                    //StartCoroutine(CheckIfBallIsInTriggerAfterSeconds(Bumpers[i], 3));
                    //Debug.Log($"Oh goodness heavens! {Bumpers[i].bumperGameObject}'s isInTrigger is... is... {Bumpers[i].isInTrigger}!");
                    //I don't understand they are just... exploding?? they just rush outward and onward!
                    if (!Bumpers[i].isMoving)
                    {
                        StartCoroutine(MoveBumper(Bumpers[i], Bumpers[i].isInTrigger)); //ughhhh argh eekkk 
                    }
                    
                }
                
            }
            yield return null;
        }
        
        //that's why isn't it.... this doesn't go on forever...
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

        //soo the real problem here is that c# is a weirdo and this Bumper bumper is not a reference...
        if(bumper.bumperGameObject == northBumper)
            {
            DEBUGnorthbumpermovesran++;
        }
        //Debug.Log($"North bumper's moves ran: {DEBUGnorthbumpermovesran}; is the bumper already moving {bumper.isMoving}"); //ugh its just not... who is running it again and again?
        //haha! We found the reason why its failing at least! this is running over... and over... and over
        //Debug.Log($"Move Bumper {bumper.bumperGameObject.name} started!");
        if (!bumper.isMoving) //if the bumper isn't moving...
        {
            bumper.isMoving = true;
            //Debug.Log($"Well... I'm running now! There's not enough room for two MoveBumpers of {bumper.bumperGameObject.name}... so bumper.isMoving is now true. See! {bumper.isMoving}");
            
            Vector3 snapshotOfCurrentPosition = bumper.startingPosition; //do we really need to snapshot?
            //I'm pretty lazy. so... DEBUG I'll just create snapshot unnecessarily due to its prevalence in debug.... even though its not necessary.
            //It was previously set to bumper.bumperGameObject.transform.position;
            //Debug.Log($"Beginning move {bumper.bumperGameObject.name} {toOrFro} (true for to and false for fro)");
            if (toOrFro)
            {

                var goalPosition = snapshotOfCurrentPosition + (Vector3)bumper.directionToShow;
                while (Vector3.Distance(bumper.bumperGameObject.transform.position, goalPosition) > 0.01f)
                {
                    //DEBUG
                    if (Vector3.Distance(bumper.bumperGameObject.transform.position, goalPosition) < 0.01f)
                    {
                        Debug.Log($"The problem is that the distance between the bumper and the goal is {Vector3.Distance(bumper.bumperGameObject.transform.position, goalPosition)}");
                        break;
                    }
                    //DEBUG
                    bumper.bumperGameObject.transform.position = Vector3.MoveTowards(bumper.bumperGameObject.transform.position, goalPosition, bumperSpeed * Time.deltaTime);
                    //Debug.Log($"Snapshot of current position: {snapshotOfCurrentPosition}");
                    //Debug.Log($"Current position: {bumper.bumperGameObject.transform.position} and direction to {bumper.directionToShow}");
                    //Debug.Log($"Goal position: {bumper.bumperGameObject.transform.position + (Vector3)bumper.directionToShow}");
                    //Debug.Log($"Distance: {Vector3.Distance(bumper.bumperGameObject.transform.position, bumper.bumperGameObject.transform.position + (Vector3)bumper.directionToShow)}");
                    //what's going on here? distance is always 1 for somereason

                    yield return null;
                    //maybe... once it misses (if it misses)... it'll just explode...
                }
                bumper.bumperGameObject.transform.position = goalPosition;
                //Debug stuff... maybe temp
                yield return new WaitForSeconds(3);
                
                StartCoroutine(ReturnBumper(bumper));
            }
            else
            {
                var goalPosition = snapshotOfCurrentPosition - (Vector3)bumper.directionToShow;
                while (Vector3.Distance(bumper.bumperGameObject.transform.position, goalPosition) > 0.1f)
                {
                    bumper.bumperGameObject.transform.position = Vector3.MoveTowards(bumper.bumperGameObject.transform.position, goalPosition, bumperSpeed);
                    yield return null;
                }
                bumper.bumperGameObject.transform.position = goalPosition;
            }
            
            //Debug.Log($"I cease... bumper.isMoving shall be false now. Watch! Its false now: {bumper.isMoving}");
            
        }
        
        
    }
    IEnumerator ReturnBumper(Bumper bumper)
    {
        //Debug.Log("Returning bumper...");
        Vector3 snapshotOfCurrentPosition = bumper.bumperGameObject.transform.position; 
        var goalPosition = snapshotOfCurrentPosition - (Vector3)bumper.directionToShow;
        while (Vector3.Distance(bumper.bumperGameObject.transform.position, goalPosition) > 0.01f)
        {
            bumper.bumperGameObject.transform.position = Vector3.MoveTowards(bumper.bumperGameObject.transform.position, goalPosition, bumperSpeed);
            //Debug.Log($"Snapshot of current position: {snapshotOfCurrentPosition}");
            //Debug.Log($"Current position: {bumper.bumperGameObject.transform.position} and direction to {bumper.directionToShow}");
            //Debug.Log($"Goal position: {bumper.bumperGameObject.transform.position - (Vector3)bumper.directionToShow}");
            //Debug.Log($"Distance: {Vector3.Distance(bumper.bumperGameObject.transform.position, bumper.bumperGameObject.transform.position + (Vector3)bumper.directionToShow)}");
            yield return null;

        }
        bumper.bumperGameObject.transform.position = goalPosition;
        bumper.isMoving = false;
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
            //Debug.Log($"Iteration upon {Bumpers[i].bumperGameObject.name}");
            if (Bumpers[i].directionID == directionID)
            {
                Bumpers[i].isInTrigger = isInTriggerOrNot; 
                //Debug.Log($"Updated {Bumpers[i].bumperGameObject.name}'s bool (is it in trigger or not) to be {isInTriggerOrNot}. That's what it is supposed to be anyways. Right now (after), its {Bumpers[i].isInTrigger}");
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
