using UnityEngine;

public class WindmillSetup : MonoBehaviour
{
    public Transform blade;
    public Transform pivot;

    void Start()
    {
        if (blade != null && pivot != null)
        {
            blade.SetParent(pivot, true);
            Debug.Log("Blade parented (position kept)");
        }
    }
}