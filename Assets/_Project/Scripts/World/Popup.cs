using UnityEngine;
using TMPro;

public class Popup : MonoBehaviour
{
    [SerializeField] private float riseSpeed = 1.5f;
    [SerializeField] private float lifetime = 1f;

    private TMP_Text text;
    private float age;

    void Awake()
    {
        // Awake runs inside Instantiate before Show() is called
        text = GetComponent<TMP_Text>();
    }

    void Start()
    {
        if (Camera.main != null)
            transform.rotation = Camera.main.transform.rotation;
    }

    public void Show(string message)
    {
        if (text != null) text.text = message;
    }

    void Update()
    {
        age += Time.deltaTime;
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;

        if (text != null && lifetime > 0f)
            text.alpha = 1f - (age / lifetime);

        if (age >= lifetime)
            Destroy(gameObject);
    }
}