using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class WaypointPoolSpawner : MonoBehaviour
{
    [Inject] private SignalBus signalBus;

    [Header("Objects")]
    [SerializeField] private List<WaypointFollower> prefabs = new();
    //[SerializeField] private int poolSize = 6;
    private Queue<WaypointFollower> pool = new();

    [Header("Waypoints")]
    [SerializeField] private List<Transform> waypoints = new();

    [Header("Spawning")]
    [SerializeField] private float minDelay;
    [SerializeField] private float maxDelay;

    private Coroutine spawnCoroutine;

    private void Awake()
    {
        for (int i = 0; i < prefabs.Count; i++)
        {
            //int random = Random.Range(0, prefabs.Count - 1);
            WaypointFollower follower = Instantiate(prefabs[i], transform.position, Quaternion.identity);
            follower.Initialize(waypoints);
            pool.Enqueue(follower);
            follower.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        signalBus.Subscribe<GamePhaseChangedSignal>(GamePhaseChanged);
    }

    private void OnDisable()
    {
        signalBus.Unsubscribe<GamePhaseChangedSignal>(GamePhaseChanged);

        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    private void GamePhaseChanged(GamePhaseChangedSignal signal)
    {
        if (signal.Phase == GamePhase.Play)
            spawnCoroutine = StartCoroutine(StartSpawn());

        else if (signal.Phase == GamePhase.Finish)
        {
            if (spawnCoroutine != null)
            {
                StopCoroutine(spawnCoroutine);
                spawnCoroutine = null;
            }
        }
    }

    private IEnumerator StartSpawn()
    {
        while (true)
        {
            if (!pool.TryDequeue(out WaypointFollower follower))
            {
                yield return null;
                continue;
            }

            int direction = Random.value < 0.5f ? 1 : -1;
            int startPoint = direction > 0 ? 0 : waypoints.Count - 1;

            follower.gameObject.SetActive(true);
            follower.Set(direction, startPoint, true);
            follower.OnWaypointsCompleted += FollowerCompletedRoute;

            float waitDuration = Random.Range(minDelay, maxDelay);
            float elapsed = 0f;

            while (elapsed < waitDuration)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }
        }
    }

    private void FollowerCompletedRoute(WaypointFollower follower)
    {
        follower.gameObject.SetActive(false);
        pool.Enqueue(follower);
        follower.OnWaypointsCompleted -= FollowerCompletedRoute;
    }
}