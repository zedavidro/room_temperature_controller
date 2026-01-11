using UnityEngine;
using TMPro;

public class TemperatureDisplay : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RoomTemperature room;
    [SerializeField] private RLTemperatureController rlAgent;

    [Header("Target")]
    [SerializeField] private float targetTemperature = 22f;

    private TextMeshProUGUI text;

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        if (room == null || text == null)
            return;

        float roomTemp = room.RoomTemp;
        float error = targetTemperature - roomTemp;

        string mode =
            rlAgent != null && rlAgent.IsTraining
            ? "Training"
            : "Evaluation";

        text.text =
            $"Room Temperature: {roomTemp:F2} °C\n" +
            $"Target Temperature: {targetTemperature:F1} °C\n" +
            $"Error: {error:F2} °C\n" +
            $"Mode: {mode}";
    }
}

