using UnityEngine;

public class EnemyMovmentPatrol : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;

    public float moveSpeed = 2f;
    [SerializeField] private Transform currentPoint;

    void Start()
    {
        currentPoint = pointA;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, currentPoint.position, moveSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, currentPoint.position) < 0.1f)
        {
            if (currentPoint == pointA)
            {
                currentPoint = pointB;
            }
            else
            {
                currentPoint = pointA;
            }
        }
    }
    private void OnDrawGizmos()
    {
        if (pointA != null)
            Gizmos.DrawWireSphere(pointA.position, 0.3f);

        if (pointB != null)
            Gizmos.DrawWireSphere(pointB.position, 0.3f);
    }
}
