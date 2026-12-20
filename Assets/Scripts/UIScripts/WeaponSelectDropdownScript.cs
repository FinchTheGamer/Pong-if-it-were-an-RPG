using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class WeaponSelectDropdownScript : MonoBehaviour
{

    public List<string> weaponsAvailable = new List<string>();
    [SerializeField] string RISKYNameOfMyPlayer;
    [SerializeField] GameObject myPlayer;
    GameObject startGameCanvas;
    StartGameCanvasScript startGameCanvasScript;
    Dropdown dropdown;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dropdown = gameObject.GetComponent<Dropdown>();
        myPlayer = GameObject.Find(RISKYNameOfMyPlayer);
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
        Debug.Log($"Weapon Select of {who} updated.");
        //gameObject.GetComponent<Dropdown>().options = wA;
        for (int somethingsomethingthenamedoesntmatter = 0; somethingsomethingthenamedoesntmatter < wA.Count; somethingsomethingthenamedoesntmatter++)
        {
            Debug.Log(wA[somethingsomethingthenamedoesntmatter]);
        }
        if (who == myPlayer)
        {
            dropdown.ClearOptions(); //first, get rid of all the old options.
            dropdown.AddOptions(wA); //add all the new items
            dropdown.value = 0; //get to the first value
            dropdown.RefreshShownValue(); //refreshed
        }
        
    }
    private void OnDisable()
    {
        startGameCanvasScript.OnUpdateWeaponsAvailableToAPlayer -= UpdateWeaponsAvailable;
    }


    //how can we update the dropdown?
}
