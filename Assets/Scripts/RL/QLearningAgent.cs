using UnityEngine;

public class QLearningAgent
{
    private float[,] qTable;

    private int stateCount;
    private int actionCount;

    public float learningRate = 0.1f;
    public float discountFactor = 0.95f;
    public float explorationRate = 0.2f;

    public QLearningAgent(int states, int actions)
    {
        stateCount = states;
        actionCount = actions;
        qTable = new float[states, actions];
    }

    public int ChooseAction(int state)
    {
        if (Random.value < explorationRate)
            return Random.Range(0, actionCount);

        float bestValue = float.MinValue;
        int bestAction = 0;

        for (int a = 0; a < actionCount; a++)
        {
            if (qTable[state, a] > bestValue)
            {
                bestValue = qTable[state, a];
                bestAction = a;
            }
        }

        return bestAction;
    }

    public void UpdateQ(int state, int action, float reward, int nextState)
    {
        float bestNext = float.MinValue;

        for (int a = 0; a < actionCount; a++)
            bestNext = Mathf.Max(bestNext, qTable[nextState, a]);

        qTable[state, action] += learningRate *
            (reward + discountFactor * bestNext - qTable[state, action]);
    }
}
