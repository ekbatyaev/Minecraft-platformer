using UnityEngine;

public class PatrolWithAutoPoints : MonoBehaviour
{
    public float speed = 2f;
    public float leftX = -3f;
    public float rightX = 3f;

    private Transform pointA;
    private Transform pointB;
    private Transform currentTarget;

    void Start()
    {
        // Создаём точки автоматически
        pointA = new GameObject("PointA").transform;
        pointB = new GameObject("PointB").transform;

        pointA.position = new Vector3(leftX, transform.position.y, 0);
        pointB.position = new Vector3(rightX, transform.position.y, 0);

        transform.position = pointA.position;
        currentTarget = pointB;

        Debug.Log("✅ Точки созданы автоматически");
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, currentTarget.position, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, currentTarget.position) < 0.1f)
        {
            currentTarget = currentTarget == pointA ? pointB : pointA;
            Debug.Log("🎯 Смена направления");
        }
    }
}