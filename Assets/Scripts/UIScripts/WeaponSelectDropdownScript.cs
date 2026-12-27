using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;

public class WeaponSelectDropdownScript : MonoBehaviour
{

    public List<string> weaponsAvailable = new List<string>();
    [SerializeField] string RISKYNameOfMyPlayer;
    [SerializeField] GameObject myPlayer;
    [SerializeField] GameObject startGameCanvas;
    [SerializeField] StartGameCanvasScript startGameCanvasScript;
    Dropdown dropdown;
    int lastDropdownValue = 0;
    public delegate void SetPlayerWeaponAction(GameObject player, int weaponID);
    public static SetPlayerWeaponAction OnSetPlayerWeaponAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        dropdown = gameObject.GetComponent<Dropdown>();
        myPlayer = GameObject.Find(RISKYNameOfMyPlayer);
        //startGameCanvasScript.OnUpdateWeaponsAvailableToAPlayer += UpdateWeaponsAvailable;
        /*Already subscribed to in StartCanvasScript*/
    }
    void Start()
    {
        

        dropdown.onValueChanged.AddListener(DropdownSelectionMade);
        Debug.Log($"Start Game Canvas: {startGameCanvas.name}; Start Game Canvas Script: {startGameCanvasScript.name}");
        
        Debug.Log($"Subscribed to {startGameCanvasScript.OnUpdateWeaponsAvailableToAPlayer}");
        ////DEBUG
        //UpdateWeaponsAvailable(myPlayer, weaponsAvailable);
        ////DEBUG
    }
    public void UpdateWeaponsAvailable(GameObject who, List<string> wA)
    {
        Debug.Log($"Weapon Select of {who} called to be updaed.");
        //gameObject.GetComponent<Dropdown>().options = wA;
        if (who == null)
        {
            Debug.Log("\"who\" is null. Why???");
        }
        if (myPlayer == null)
        {
            Debug.Log("My Player is null!");
            myPlayer = GameObject.Find(RISKYNameOfMyPlayer);
        }
        if (who == myPlayer)
        {
            Debug.Log("Hey! That's me!");
            if (wA.Count == 0)
            {
                Debug.Log($"So the problem is that wA.Count is {wA.Count}");
            }
            for (int somethingsomethingthenamedoesntmatter = 0; somethingsomethingthenamedoesntmatter < wA.Count; somethingsomethingthenamedoesntmatter++)
            {
                Debug.Log($"Weapon in {who}'s weapon list: {wA[somethingsomethingthenamedoesntmatter]}");
            }
            dropdown.ClearOptions(); //first, get rid of all the old options.
            dropdown.AddOptions(wA); //add all the new items

            if (dropdown.options.Count > 0)
            {
                lastDropdownValue = Mathf.Clamp(lastDropdownValue, 0, dropdown.options.Count - 1);
                //protects against invalid last value
            }
            dropdown.value = lastDropdownValue; //get to the first value
            dropdown.RefreshShownValue(); //refreshed
            
        }
        
    }
    private void DropdownSelectionMade(int index)//make sure index is consistent across all those things
    {
        lastDropdownValue = index;
        bool tempFlag = false;
        int trueIndex = -1;
        Debug.Log($"DropdownSelectionMade called! Index passed: {index};");
        for (int y = 0; y < GameManagerScript.allWeaponsInGame.Count; y++)
        {
            Debug.Log($"Index {y} of list of weapons in game is {GameManagerScript.allWeaponsInGame[y].name}");
        }
        Debug.Log($"ACTUAL WEAPON SELECTED: {dropdown.options[index].text}");
        //Debug.Log($"Invoking an update to {myPlayer}'s weapon. Trying to update to {GameManagerScript.allWeaponsInGame[index].name}");
        //the problem here is that it treats the options in the dropdown as equivalent to the weapon index!!!
        for (int i = 0; i < GameManagerScript.allWeaponsInGame.Count; i++)
        {
            Debug.Log($"Iteration upon {i}");
            Debug.Log($"Comparing values {GameManagerScript.allWeaponsInGame[i].name} and {dropdown.options[index].text}");
            if (GameManagerScript.allWeaponsInGame[i].name == dropdown.options[index].text)
            {
                Debug.Log($"Found weapon in list: {GameManagerScript.allWeaponsInGame[i].name}. It's index is {GameManagerScript.allWeaponsInGame[i].ID}, which might be unlike what we were trying to grab, {index}");
                trueIndex = GameManagerScript.allWeaponsInGame[i].ID;
                tempFlag = true;
                break;
            }
        }
        if (tempFlag == false)
        {
            Debug.Log("Weapon not found");
        }
        OnSetPlayerWeaponAction.Invoke(myPlayer, trueIndex); //so we need to pass this... to who?
    }


    //how can we update the dropdown?
}
