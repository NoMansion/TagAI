using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;
using System.Collections;

public class TaggerAgent : Agent
{
    public Transform Runner;
    public StatsDisplay statsDisplay;

    private Rigidbody rBody;
    private int episodeCount = 0;
    private float episodeTimer = 0f;
    private float prevDistanceToRunner;
    private bool isPaused = true;

    private const float maxEpisodeDuration = 20f;
    private DecisionRequester decisionRequester;

    public override void Initialize()
    {
        decisionRequester = GetComponent<DecisionRequester>();
        if (decisionRequester != null) decisionRequester.enabled = false;
    }

    void Start()
    {
        rBody = GetComponent<Rigidbody>();
        StartCoroutine(InitialDelay());
    }

    private IEnumerator InitialDelay()
    {
        Debug.Log("Tagger is paused for 15 seconds.");
        yield return new WaitForSeconds(15f);
        Debug.Log("Tagger starting.");

        isPaused = false;
        if (decisionRequester != null) decisionRequester.enabled = true;
        EndEpisode();
    }

    void Update()
    {
        if (isPaused) return;

        episodeTimer += Time.deltaTime;
        statsDisplay?.UpdateTimer(episodeTimer);

        if (episodeTimer >= maxEpisodeDuration)
        {
            EndEpisode();
        }
    }

    public override void OnEpisodeBegin()
    {
        if (isPaused) return;

        episodeCount++;
        episodeTimer = 0f;
        statsDisplay?.UpdateEpisode(episodeCount);
        statsDisplay?.UpdateTimer(episodeTimer);

        rBody.angularVelocity = Vector3.zero;
        rBody.linearVelocity = Vector3.zero;

        // Fixed spawn positions
        transform.localPosition = new Vector3(-5f, 0.5f, 0f);
        Runner.localPosition = new Vector3(5f, 0.5f, 0f);

        prevDistanceToRunner = Vector3.Distance(transform.localPosition, Runner.localPosition);
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(Runner.localPosition);
        sensor.AddObservation(transform.localPosition);
        sensor.AddObservation(rBody.linearVelocity.x);
        sensor.AddObservation(rBody.linearVelocity.z);
    }

    public override void OnActionReceived(ActionBuffers actionBuffers)
    {
        if (isPaused) return;

        Vector3 controlSignal = new Vector3(actionBuffers.ContinuousActions[0], 0, actionBuffers.ContinuousActions[1]);
        rBody.AddForce(controlSignal * 10);

        float distanceToRunner = Vector3.Distance(transform.localPosition, Runner.localPosition);
        float deltaDistance = prevDistanceToRunner - distanceToRunner;
        AddReward(deltaDistance * 0.1f);
        AddReward(-0.001f);
        prevDistanceToRunner = distanceToRunner;

        if (distanceToRunner < 1.42f)
        {
            SetReward(+1.0f);
            if (Runner.TryGetComponent(out RunnerAgent runner))
            {
                runner.SetReward(-1.0f);
                runner.EndEpisode();
            }
            EndEpisode();
        }

        if (transform.localPosition.y < 0)
        {
            EndEpisode();
        }
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var ca = actionsOut.ContinuousActions;
        ca[0] = Input.GetAxis("Horizontal");
        ca[1] = Input.GetAxis("Vertical");
    }
}
