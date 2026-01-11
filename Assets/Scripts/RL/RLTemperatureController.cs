using UnityEngine;

public class RLTemperatureController : MonoBehaviour
{
    private static bool instanceExists;

    private void Awake()
    {
        if (instanceExists)
        {
            Destroy(gameObject);
            return;
        }
        instanceExists = true;
    }
    public enum AgentMode
    {
        Training,
        Evaluation
    }

    [Header("Mode")]
    [SerializeField] private AgentMode mode = AgentMode.Training;

    [Header("References")]
    [SerializeField] private RoomTemperature room;

    [Header("Target")]
    [SerializeField] private float targetTemperature = 22f;

    [Header("Episode Settings")]
    [SerializeField] private int maxStepsPerEpisode = 300;
    [SerializeField] private float minStartTemp = 10f;
    [SerializeField] private float maxStartTemp = 30f;

    [Header("RL Parameters")]
    [SerializeField] private float learningRate = 0.1f;
    [SerializeField] private float discountFactor = 0.95f;
    [SerializeField] private float explorationRate = 0.3f;
    [SerializeField] private float explorationDecay = 0.995f;
    [SerializeField] private float minExploration = 0.05f;

    [Header("Evaluation Speed")]
    [SerializeField] private float evaluationStepInterval = 0.25f; // seconds

    private float evaluationTimer = 0f;


    private readonly float[] actions = { -1f, -0.5f, 0f, 0.5f, 1f };
    private const int stateRange = 11; // error bins -5 to +5

    private QLearningAgent agent;

    private int stepCount;
    private int episodeNumber;
    private float episodeReward;

    private void Start()
    {
        agent = new QLearningAgent(stateRange, actions.Length)
        {
            learningRate = learningRate,
            discountFactor = discountFactor,
            explorationRate = explorationRate
        };

        episodeNumber = 0;

        if (mode == AgentMode.Training)
        {
            ResetEpisode();
        }
        else
        {
            // Evaluation: single infinite episode
            stepCount = 0;
            episodeReward = 0f;
            room.SetTemperature(targetTemperature - 3f);
            agent.explorationRate = 0f;
        }
    }

    private void Update()
    {
       if (mode == AgentMode.Training)
    {
        // Training runs as fast as possible
        StepRL();
    }
    else
    {
        // Evaluation runs slower for visualization
        evaluationTimer += Time.deltaTime;

        if (evaluationTimer >= evaluationStepInterval)
        {
            evaluationTimer = 0f;
            StepRL();
        }
    }
    }

    private void StepRL()
    {
        int state = GetState();
        int actionIndex = agent.ChooseAction(state);
        float control = actions[actionIndex];

        room.Step(control);

        float error = targetTemperature - room.RoomTemp;
        float reward = -Mathf.Abs(error);

        int nextState = GetState();

        if (mode == AgentMode.Training)
        {
            agent.UpdateQ(state, actionIndex, reward, nextState);
        }

        episodeReward += reward;
        stepCount++;

        if (mode == AgentMode.Training && stepCount >= maxStepsPerEpisode)
        {
            EndEpisode();
            ResetEpisode();
        }
    }

    private void ResetEpisode()
    {
        stepCount = 0;
        episodeReward = 0f;
        episodeNumber++;

        float startTemp = Random.Range(minStartTemp, maxStartTemp);
        room.SetTemperature(startTemp);
        room.RandomizeOutsideTemperature();

        if (mode == AgentMode.Training)
    {
    room.RandomizeOutsideTemperature();
    }



        agent.explorationRate = Mathf.Max(
            minExploration,
            agent.explorationRate * explorationDecay
        );

        Debug.Log(
            $"--- Episode {episodeNumber} START | " +
            $"StartTemp: {startTemp:F2} | " +
            $"Exploration: {agent.explorationRate:F2} ---"
        );
    }

    private void EndEpisode()
    {
        Debug.Log(
            $"=== Episode {episodeNumber} END | " +
            $"Total Reward: {episodeReward:F2} ==="
        );
    }

    private int GetState()
    {
        float error = targetTemperature - room.RoomTemp;
        int state = Mathf.RoundToInt(error) + 5;
        return Mathf.Clamp(state, 0, stateRange - 1);
    }

    public bool IsTraining => mode == AgentMode.Training;
}
