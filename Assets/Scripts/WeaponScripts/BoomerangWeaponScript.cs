using System.Collections;
using UnityEngine;

public class BoomerangWeaponScript : WeaponScript
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void OnBirth(GameObject player)
    {

        myPlayer = player;
        endingpointDistanceFromStart = new Vector2(0, -2);
        weaponDirection = player.GetComponent<PlayerScript>().myDirection;
        arcHeight = 7;
        Debug.Log($"{arcHeight}");
        thisWeaponCooldown = 5;
    }
    
    protected override IEnumerator DoAttack()
    {
        //we need a start point...
        /*You know what a really cool and useful thing is? Vector2.Lerp! Lerp gets two points in space and cuts it into chunks!
         You can then pass one more value into it to get that step. That doesn't make sense at first. Imagine you had Point A at (0,0) and Point B at
        (10,0). Running Vector2.Lerp(A,B,0.3) gets us (3,0)*/
        /*That's how to move something in a straight line... but how about an arc? this is where Mathf.Sin(t * Mathf.PI) comes in!
         It starts at zero, peaks at 1 when t = 0.5, and hits 0 again when t = 1. For some reason, this is due to radians and Pi representing the top of a curve of a sine wave. I couldn't tell you why*/
        Vector2 startingPosition = transform.position;
        Vector2 goalPosition = (Vector2)transform.position + endingpointDistanceFromStart;
        Vector2 lerp = Vector2.zero;

        float elapsed = 0f;
        float t = 0; //for fun things!
        if (!(Vector2.Distance(transform.position, goalPosition) > 0.1f))
        {
            Debug.Log("No lerp..."); //depression
        }
        while (Vector2.Distance(transform.position, goalPosition) > 0.1f)
        {
            elapsed += Time.deltaTime;
            t = Mathf.Clamp01(elapsed / duration);
            lerp = Vector2.Lerp(startingPosition, goalPosition, t);
            transform.position = new Vector2(lerp.x + (Mathf.Sin(Mathf.PI * t) * arcHeight * weaponDirection), lerp.y);//so we should theoretically iterate along the arc
            //this needs to be changed depending on the direction...
            Debug.Log($"Lerping! Position: {transform.position}; Lerp: {Vector2.Lerp(startingPosition, goalPosition, t)}");

            //we also need to rotate a little
            transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z + 2);
            //do we need to rotate this by 2 * Time.deltaTime?
            yield return null;
        }
        StartCoroutine(Dissipate());

    }
}
