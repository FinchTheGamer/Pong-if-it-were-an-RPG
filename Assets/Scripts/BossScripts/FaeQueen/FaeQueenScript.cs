using System.Collections;
using UnityEngine;

public class FaeQueenScript : BossScript
{
    protected override IEnumerator Taunt()
    {
        yield return new WaitForSeconds(1);
        transform.localScale = new Vector3(1, 1);
        yield return new WaitForSeconds(2);
        transform.localScale = new Vector3(0.5f, 0.5f);
        canBeginBattle = true;
    }
}
