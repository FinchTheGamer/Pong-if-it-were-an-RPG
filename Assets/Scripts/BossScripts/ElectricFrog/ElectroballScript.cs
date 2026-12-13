using UnityEngine;

public class ElectroballScript : ProjectileScript
{
    void Start()
    {
        StartBehavior();
    }
    protected override void StartBehavior()
    {
        base.StartBehavior();
    }
    void Update()
    {
        UpdateBehavior();
    }
    protected override void UpdateBehavior()
    {
        base.UpdateBehavior();
    }
}
