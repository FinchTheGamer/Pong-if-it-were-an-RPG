using System.Collections;
using UnityEngine;

public class WeaponScript : MonoBehaviour
{
    GameObject myPlayer;
    Vector2 endingpointDistanceFromStart;
    float lerpStep = 0.1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void OnBirth(GameObject player)
    {
        myPlayer = player;
    }

    IEnumerator DoAttack()
    {
        //we need a start point...
        /*You know what a really cool and useful thing is? Vector2.Lerp! Lerp gets two points in space and cuts it into chunks!
         You can then pass one more value into it to get that step. That doesn't make sense at first. Imagine you had Point A at (0,0) and Point B at
        (10,0). Running Vector2.Lerp(A,B,0.3) gets us (3,0)*/
        Vector2 startingPosition = transform.position;
        Vector2 goalPosition = (Vector2)transform.position + endingpointDistanceFromStart;
        while (Vector2.Distance(startingPosition, goalPosition) > 0.1f)
        {
            transform.position = Vector2.Lerp(startingPosition, goalPosition, lerpStep);
            lerpStep += 0.1f;
            yield return null;
        }
        lerpStep = 0.1f;
        
    }
}
