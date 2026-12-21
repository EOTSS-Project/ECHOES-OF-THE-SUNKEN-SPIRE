using UnityEngine;
using TMPro;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private Transform[] gates;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private Wave[] waves;

    [SerializeField] private TMP_Text waveText;
    [SerializeField] private AudioClip warnSound;

    private AudioSource speaker;
    private float clock;
    private int next;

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

        SpawnWave(waves[next]);
        next++;

        if (waveText != null)
            waveText.text = "Wave " + next + "/" + waves.Length;

        if (speaker != null && warnSound != null)
            speaker.PlayOneShot(warnSound);
    }

    void SpawnWave(Wave wave)
    {
        if (enemyPrefab == null || gates == null || gates.Length == 0) return;

        for (int i = 0; i < wave.count; i++)
        {
            Transform gate = gates[i % gates.Length];
            Enemy enemy = Instantiate(enemyPrefab, gate.position, gate.rotation);
            enemy.Setup(patrolPoints, wave.speed);
        }
    }
}
