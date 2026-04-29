using UnityEngine;

public class LeverSwitch : MonoBehaviour
{
    [SerializeField] private TurbineSystem turbine;
    [SerializeField] private HingeJoint hinge;
    [SerializeField] private float triggerAngle = 25f;
    private bool triggered;

    private void Update()
    {
        if (triggered || turbine == null || hinge == null) return;

        if (Mathf.Abs(hinge.angle) >= triggerAngle)
        {
            triggered = true;
            turbine.TryPowerOn();
        }
    }
}
