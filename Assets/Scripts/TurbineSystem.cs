using UnityEngine;
using UnityEngine.Events;

public class TurbineSystem : MonoBehaviour
{
    [SerializeField] private Transform rotor;
    [SerializeField] private float spinSpeed = 220f;
    public UnityEvent onPowerOn;

    private bool bladeInstalled;
    private bool powered;

    public void InstallBlade()
    {
        bladeInstalled = true;
    }

    public void TryPowerOn()
    {
        if (powered) return;
        if (!bladeInstalled) return;

        powered = true;
        onPowerOn?.Invoke();
    }

    private void Update()
    {
        if (powered && rotor != null)
            rotor.Rotate(Vector3.forward, spinSpeed * Time.deltaTime, Space.Self);
    }
}