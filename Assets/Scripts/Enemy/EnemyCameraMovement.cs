using UnityEngine;

public class EnemyCameraMovement : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float rotationSpeed = 90f;

    [SerializeField] private Transform currentPoint;

    void Start()
    {
        currentPoint = pointA;
    }

    void Update()
    {
        Vector2 direction = currentPoint.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );

        if (Quaternion.Angle(transform.rotation, targetRotation) < 1f)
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
