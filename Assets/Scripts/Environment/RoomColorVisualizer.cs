using UnityEngine;

public class RoomColorVisualizer : MonoBehaviour
{
    [Header("References")]
    public RoomTemperature room;   // drag Room GameObject here
    public float targetTemperature = 22f;

    [Header("Color Settings")]
    public Color coldColor = Color.blue;
    public Color neutralColor = Color.white;
    public Color hotColor = Color.red;

    [Header("Smoothing")]
    public float colorLerpSpeed = 2f; // how fast color changes

    private Renderer rend;

    private void Awake()
    {
        rend = GetComponent<Renderer>();
    }

    private void Update()
    {
        if (room == null) return;

        float roomTemp = room.RoomTemp;

        // Normalize temp between cold (-10°C) and hot (40°C) for visualization
        float t = Mathf.InverseLerp(18f, 26f, roomTemp);

        // Color blending: blue → white → red
        Color targetColor;
        if (t < 0.5f)
            targetColor = Color.Lerp(coldColor, neutralColor, t * 2f);
        else
            targetColor = Color.Lerp(neutralColor, hotColor, (t - 0.5f) * 2f);

        // Smooth transition
        rend.material.color = Color.Lerp(rend.material.color, targetColor, Time.deltaTime * colorLerpSpeed);
    }
}

