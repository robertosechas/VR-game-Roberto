using UnityEngine;

public class PowerSystem : MonoBehaviour
{
    [Header("Levers")]
    public LeverSystem[] levers;

    [Header("Windows")]
    public Renderer[] windows;

    [Header("Audio")]
    public AudioSource startAudio;
    public AudioSource stopAudio;

    private bool powerOn = false;

    public void CheckLevers()
    {
        bool allOn = true;

        foreach (var lever in levers)
        {
            if (!lever.IsOn())
            {
                allOn = false;
                break;
            }
        }

        Debug.Log("All levers ON: " + allOn);
    }

    public void StartPower()
    {
        bool allOn = true;

        foreach (var lever in levers)
        {
            if (!lever.IsOn())
            {
                allOn = false;
                break;
            }
        }

        if (!allOn)
        {
            Debug.Log("Cannot start power — not all levers are ON!");
            return;
        }

        powerOn = true;
        UpdateWindows();

        // 🔊 PLAY START SOUND
        if (startAudio != null)
        {
            startAudio.Play();
        }

        Debug.Log("POWER ON");
    }

    public void StopPower()
    {
        powerOn = false;
        UpdateWindows();

        // 🔊 PLAY STOP SOUND
        if (stopAudio != null)
        {
            stopAudio.Play();
        }

        Debug.Log("POWER OFF");
    }

    void UpdateWindows()
    {
        foreach (var w in windows)
        {
            w.material.EnableKeyword("_EMISSION");

            if (powerOn)
                w.material.SetColor("_EmissionColor", Color.yellow * 3f);
            else
                w.material.SetColor("_EmissionColor", Color.black);
        }
    }
}