using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private Transform[] gates;
    [SerializeField] private Transform[] patrolPoints; // used by a gate that has no points of its own
    [SerializeField] private Wave[] waves;

    [SerializeField] private TMP_Text waveText;
    [SerializeField] private AudioClip warnSound;

    [Header("Rising water")]
    [SerializeField] private RisingWater water;
    [SerializeField] private PlayerRespawn player;
    [SerializeField] private float aboveWater = 2f;  // a gate must be this far above the water
    [SerializeField] private float abovePlayer = 2f; // ...and this far above the player: enemies wait ahead

    private AudioSource speaker;
    private float clock;
    private int next;
    private readonly HashSet<Transform> used = new HashSet<Transform>(); // one enemy per platform

    void Start()
    {
        speaker = GetComponent<AudioSource>();
        if (waveText != null) waveText.text = "";
    }

    void Update()
    {
        clock += Time.deltaTime;

        if (waves == null || next >= waves.Length) return;
        if (clock < waves[next].startTime) return;

        // every gate is under water or already passed: wait
        List<Transform> open = OpenGates();
        if (open.Count == 0) return;

        SpawnWave(waves[next], open);
        next++;

        if (waveText != null)
            waveText.text = "Wave " + next + "/" + waves.Length;

        if (speaker != null && warnSound != null)
            speaker.PlayOneShot(warnSound);
    }

    // The gates that are free, dry and still ahead of the player, in list order (bottom to top)
    List<Transform> OpenGates()
    {
        var open = new List<Transform>();
        if (enemyPrefab == null || gates == null) return open;

        foreach (Transform gate in gates)
        {
            if (gate == null || used.Contains(gate)) continue;
            if (water != null && gate.position.y < water.TopY + aboveWater) continue;
            if (player != null && gate.position.y < player.FeetY + abovePlayer) continue;
            open.Add(gate);
        }
        return open;
    }

    void SpawnWave(Wave wave, List<Transform> open)
    {
        for (int i = 0; i < wave.count && i < open.Count; i++)
        {
            Transform gate = open[i];
            used.Add(gate);
            Enemy enemy = Instantiate(enemyPrefab, gate.position, gate.rotation);
            enemy.Setup(PatrolPointsOf(gate), wave.speed);
        }
    }

    // A gate's children are the patrol points of its own platform
    Transform[] PatrolPointsOf(Transform gate)
    {
        if (gate.childCount == 0) return patrolPoints;

        var points = new Transform[gate.childCount];
        for (int i = 0; i < points.Length; i++) points[i] = gate.GetChild(i);
        return points;
    }
}
