using UnityEngine;

public class RoomTemperature : MonoBehaviour
{
    [Header("Temperatures (°C)")]
    [SerializeField] private float roomTemperature = 20f;
    [SerializeField] private float outsideTemperature = 5f;
    [SerializeField] private float minOutsideTemperature = 0f;
    [SerializeField] private float maxOutsideTemperature = 30f;

    
    public void RandomizeOutsideTemperature()
{
    outsideTemperature = Random.Range(minOutsideTemperature, maxOutsideTemperature);
}

    

    [Header("Thermal Properties")]
    [Tooltip("How fast the room exchanges heat with the outside")]
    [SerializeField] private float heatTransferCoefficient = 0.1f;

    [Tooltip("Maximum heating/cooling power")]
    [SerializeField] private float maxHeatingPower = 5f;

    [Header("Simulation")]
    [Tooltip("Simulation time step in seconds")]
    [SerializeField] private float timeStep = 1f;

    /// <summary>
    /// Advance the temperature simulation by one step.
    /// controlSignal should be in [-1, 1]
    /// </summary>
    /// 
    public void SetTemperature(float temp)
    {
    roomTemperature = temp;
    }

    public void Step(float controlSignal)
    {
        controlSignal = Mathf.Clamp(controlSignal, -1f, 1f);

        // Heating or cooling effect
        float heatingEffect = controlSignal * maxHeatingPower;

        // Heat exchange with outside
        float heatLoss = heatTransferCoefficient * (outsideTemperature - roomTemperature);

        // Temperature update
        roomTemperature += (heatingEffect + heatLoss) * timeStep;
    }

    // -------- Getters / Setters --------

    public float RoomTemp => roomTemperature;
    public float OutsideTemp => outsideTemperature;

    public void SetOutsideTemperature(float newOutsideTemp)
    {
        outsideTemperature = newOutsideTemp;
    }

    public void ResetTemperature(float newRoomTemp)
    {
        roomTemperature = newRoomTemp;
    }
}


