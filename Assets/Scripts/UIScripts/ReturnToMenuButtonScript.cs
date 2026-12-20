using UnityEngine;
using UnityEngine.UI;

public class ReturnToMenuButtonScript : MonoBehaviour
{
    public delegate void ReturnToMenuButtonPressedAction();
    public static ReturnToMenuButtonPressedAction OnReturnToMenuButtonPressed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.GetComponent<Button>().onClick.AddListener(ThisReturnToMenuButtonPressed);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void ThisReturnToMenuButtonPressed()
    {
        OnReturnToMenuButtonPressed.Invoke();
    }
}
