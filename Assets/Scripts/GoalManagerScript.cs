using System;
using UnityEngine;

public class GoalManagerScript : MonoBehaviour
{
    private GameObject[] goals;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        goals = GameObject.FindGameObjectsWithTag("GoalTag");
        PlayerScript.OnDie += DisableGoalOfPlayer;

    }

    private void DisableGoalOfPlayer(GameObject player)
    {
        Debug.Log("DisableGoalOfPlayer called");
        if (player.GetComponent<PlayerScript>().myGoal.activeSelf != false) //what's the difference between activeSelf and activeInHierarchy ?
        {
            try
            {
                player.GetComponent<PlayerScript>().myGoal.SetActive(false);
            }
            catch (NullReferenceException e)
            {
                Debug.Log($"Error! Tried to disable goal of {player}, but {player} is not a player. {e}");
            }
        }
    }
    private void OnDisable()
    {
        PlayerScript.OnDie -= DisableGoalOfPlayer;
    }
}
