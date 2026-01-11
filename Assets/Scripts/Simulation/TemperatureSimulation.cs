using UnityEngine;

public class TemperatureSimulation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RoomTemperature room;

    [Header("Target Settings")]
    [SerializeField] private float targetTemperature = 22f;

    [Header("Controller")]
    [SerializeField] private PIDController pidController = new PIDController();

    [Header("Simulation")]
    [SerializeField] private float simulationInterval = 1f;

    private float timer;

    private void Start()
    {
        pidController.Reset();
    }

    private void Update()
    {
        if (room == null)
        {
            Debug.LogError("RoomTemperature reference not set!");
            return;
        }

        timer += Time.deltaTime;

        if (timer >= simulationInterval)
        {
            timer = 0f;
            StepSimulation();
        }
    }

    private void StepSimulation()
    {
        float error = targetTemperature - room.RoomTemp;

        float controlSignal = pidController.Compute(error, simulationInterval);

        room.Step(controlSignal);

        Debug.Log(
            $"RoomTemp: {room.RoomTemp:F2} °C | " +
            $"Target: {targetTemperature:F2} °C | " +
            $"Control: {controlSignal:F2}"
        );
    }
}

