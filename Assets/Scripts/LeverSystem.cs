using UnityEngine;

public class LeverSystem : MonoBehaviour
{
    [Header("Setup")]
    public GameObject cover;
    public Renderer lightObj;
    public Transform leverHandle;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip flipOnSound;
    public AudioClip flipOffSound;

    [Header("Settings")]
    public float moveThreshold = 1f;

    [Header("Power System")]
    public PowerSystem powerSystem;

    [Header("Windmill (optional)")]
    public WindmillController windmill;

    private Vector3 coverStartPos;
    private bool isOn = false;

    [Header("Lever Positions")]
    public Vector3 leverUpPos;
    public Vector3 leverDownPos;
    public Vector3 leverUpRot;
    public Vector3 leverDownRot;

    void Start()
    {
        if (cover != null)
        {
            coverStartPos = cover.transform.position;
        }
    }

    public void FlipLever()
    {
        Debug.Log("LEVER USED");

        // 🚨 Cover check
        if (cover != null)
        {
            float moved = Vector3.Distance(coverStartPos, cover.transform.position);

            if (moved < moveThreshold)
            {
                Debug.Log("Move cover first!");
                return;
            }
        }

        // 🚨 Windmill lever requires ALL main levers ON
        if (windmill != null && powerSystem != null)
        {
            foreach (var lever in powerSystem.levers)
            {
                if (!lever.IsOn())
                {
                    Debug.Log("Main levers not ready!");
                    return;
                }
            }
        }

        isOn = !isOn;

        // 🎯 Move lever
        if (leverHandle != null)
        {
            if (isOn)
            {
                leverHandle.localPosition = leverDownPos;
                leverHandle.localEulerAngles = leverDownRot;
            }
            else
            {
                leverHandle.localPosition = leverUpPos;
                leverHandle.localEulerAngles = leverUpRot;
            }
        }

        // 💡 Light
        if (lightObj != null)
        {
            lightObj.material.EnableKeyword("_EMISSION");
            lightObj.material.SetColor("_EmissionColor", isOn ? Color.green * 3f : Color.red * 3f);
        }

        // 🔊 Sound
        if (audioSource != null)
        {
            if (isOn && flipOnSound != null)
                audioSource.PlayOneShot(flipOnSound);
            else if (!isOn && flipOffSound != null)
                audioSource.PlayOneShot(flipOffSound);
        }

        // 🌪 Start / Stop windmill
        if (windmill != null)
        {
            if (isOn)
                windmill.StartWindmill();
            else
                windmill.StopWindmill();
        }

        // 🔄 Notify system
        if (powerSystem != null)
        {
            powerSystem.CheckLevers();
        }
    }

    public bool IsOn()
    {
        return isOn;
    }
}