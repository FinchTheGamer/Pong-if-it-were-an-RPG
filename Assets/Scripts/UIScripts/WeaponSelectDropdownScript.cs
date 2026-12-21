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
    GameObject startGameCanvas;
    StartGameCanvasScript startGameCanvasScript;
    Dropdown dropdown;
    int lastDropdownValue = 0;
    public delegate void SetPlayerWeaponAction(GameObject player, int weaponID);
    public static SetPlayerWeaponAction OnSetPlayerWeaponAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        dropdown = gameObject.GetComponent<Dropdown>();
        myPlayer = GameObject.Find(RISKYNameOfMyPlayer);
    }
    void Start()
    {
        
        startGameCanvas = GameObject.FindGameObjectWithTag("StartGameCanvasTag");
        startGameCanvasScript = startGameCanvas.GetComponent<StartGameCanvasScript>();
        dropdown.onValueChanged.AddListener(DropdownSelectionMade);
        Debug.Log($"Start Game Canvas: {startGameCanvas.name}; Start Game Canvas Script: {startGameCanvasScript.name}");
        startGameCanvasScript.OnUpdateWeaponsAvailableToAPlayer += UpdateWeaponsAvailable;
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
            dropdown.value = lastDropdownValue; //get to the first value
            dropdown.RefreshShownValue(); //refreshed
            
        }
        
    }
    private void DropdownSelectionMade(int index)//make sure index is consistent across all those things
    {
        lastDropdownValue = index;
        Debug.Log($"DropdownSelectionMade called! Index passed: {index};");
        for (int ü = 0; ü < GameManagerScript.OBJECTSListOfWeaponsInGame.Count; ü++)
        {
            //POV You are using cool characters that your language doesn't normally use because its boring
            Debug.Log($"Index {ü} of list of weapons in game is {GameManagerScript.OBJECTSListOfWeaponsInGame[ü].name}");
        }
        Debug.Log($"Invoking an update to {myPlayer}'s weapon. Trying to update to {GameManagerScript.OBJECTSListOfWeaponsInGame[index].name}");
        OnSetPlayerWeaponAction.Invoke(myPlayer, index); //so we need to pass this... to who?
    }


    //how can we update the dropdown?
}
