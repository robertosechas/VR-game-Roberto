using UnityEngine;

public class WindmillController : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 150f;

    private bool isSpinning = false;

    public void StartWindmill()
    {
        isSpinning = true;
        Debug.Log("Windmill started");
    }

    public void StopWindmill()
    {
        isSpinning = false;
        Debug.Log("Windmill stopped");
    }

    void Update()
    {
        if (isSpinning)
        {
            // ✅ Correct axis + correct direction
            transform.Rotate(-transform.forward * speed * Time.deltaTime, Space.World);
        }
    }
}