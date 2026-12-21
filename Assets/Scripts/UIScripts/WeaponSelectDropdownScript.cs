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
        Debug.Log($"Start Game Canvas: {startGameCanvas.name}; Start Game Canvas Script: {startGameCanvasScript.name}");
        startGameCanvasScript.OnUpdateWeaponsAvailableToAPlayer += UpdateWeaponsAvailable;
        Debug.Log($"Subscribed to {startGameCanvasScript.OnUpdateWeaponsAvailableToAPlayer}");
        //DEBUG
        UpdateWeaponsAvailable(myPlayer, weaponsAvailable);
        //DEBUG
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
            dropdown.value = 0; //get to the first value
            dropdown.RefreshShownValue(); //refreshed
            
        }
        
    }
    private void OnDisable()
    {
        
        
    }


    //how can we update the dropdown?
}
