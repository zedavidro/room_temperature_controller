using UnityEngine;

using UnityEngine;

[System.Serializable]
public class PIDController
{
    [Header("PID Gains")]
    public float kp = 0.5f;
    public float ki = 0.05f;
    public float kd = 0.1f;

    [Header("Limits")]
    public float minOutput = -1f;
    public float maxOutput = 1f;

    private float integral;
    private float previousError;

    public void Reset()
    {
        integral = 0f;
        previousError = 0f;
    }

    public float Compute(float error, float deltaTime)
    {
        // Integral term
        integral += error * deltaTime;

        // Derivative term
        float derivative = (error - previousError) / deltaTime;

        // PID output
        float output =
            kp * error +
            ki * integral +
            kd * derivative;

        previousError = error;

        return Mathf.Clamp(output, minOutput, maxOutput);
    }
}
