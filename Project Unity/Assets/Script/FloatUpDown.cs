using UnityEngine;

public class FloatUpDown : MonoBehaviour
{
    [Header("Float Settings")]
    public float amplitude = 0.5f;   // how high it moves
    public float speed = 2f;         // how fast it moves

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * speed) * amplitude;
        transform.localPosition = startPos + new Vector3(0, y, 0);
    }
}
