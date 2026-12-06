using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "DatabaseScript", menuName = "Scriptable Objects/DatabaseScript")]
public class DatabaseScript : ScriptableObject
{

    //stuff was removed because unity won't serialize structs or arrays
    public  int BASEPLAYERHEALTH = 10;
    public  int BASEPLAYERSCORE = 0;

}
