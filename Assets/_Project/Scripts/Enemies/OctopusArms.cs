using UnityEngine;

// Waves the octopus's arms. Each child is one arm; its joints are nested inside each other.
// Only the look: the enemy's collider and movement are on the root object.
public class OctopusArms : MonoBehaviour
{
    [SerializeField] private float waveSpeed = 4f;
    [SerializeField] private float waveAngle = 14f;

    private Transform[][] arms;
    private Quaternion[][] rest;

    void Awake()
    {
        Collect();
    }

    void Update()
    {
        Pose(Time.time);
    }

    void Collect()
    {
        arms = new Transform[transform.childCount][];
        rest = new Quaternion[arms.Length][];
        for (int i = 0; i < arms.Length; i++)
        {
            var joints = new System.Collections.Generic.List<Transform>();
            for (Transform j = transform.GetChild(i); j != null; j = j.Find("Joint")) joints.Add(j);
            arms[i] = joints.ToArray();
            rest[i] = new Quaternion[arms[i].Length];
            for (int k = 0; k < arms[i].Length; k++) rest[i][k] = arms[i][k].localRotation;
        }
    }

    // Neighbouring arms are out of step, and the wave travels from the body to the tip
    public void Pose(float time)
    {
        if (arms == null) Collect();
        for (int i = 0; i < arms.Length; i++)
            for (int k = 0; k < arms[i].Length; k++)
            {
                float wave = time * waveSpeed + i * 2.2f - k * 0.9f;
                float size = waveAngle * (0.4f + 0.5f * k);
                arms[i][k].localRotation = rest[i][k] * Quaternion.Euler(Mathf.Sin(wave) * size, Mathf.Cos(wave * 0.8f) * size * 0.7f, 0f);
            }
    }
}
