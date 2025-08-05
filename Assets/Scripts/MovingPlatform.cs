using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Puntos de destino (Waypoints)")]
    public Transform[] points;

    [Header("Velocidad de movimiento")]
    public float speed = 2f;

    [Header("¿Volver hacia atrás al llegar al final?")]
    public bool pingPong = true;

    private int currentIndex = 0;
    private bool goingForward = true;

    void FixedUpdate()
    {
        if (points.Length < 2) return;

        Transform target = points[currentIndex];
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.fixedDeltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.01f)
        {
            if (pingPong)
            {
                if (goingForward)
                {
                    if (currentIndex < points.Length - 1) currentIndex++;
                    else { goingForward = false; currentIndex--; }
                }
                else
                {
                    if (currentIndex > 0) currentIndex--;
                    else { goingForward = true; currentIndex++; }
                }
            }
            else
            {
                currentIndex = (currentIndex + 1) % points.Length;
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        for (int i = 0; i < points.Length; i++)
        {
            if (points[i] == null) continue;
            Gizmos.DrawSphere(points[i].position, 0.1f);
            if (i < points.Length - 1)
                Gizmos.DrawLine(points[i].position, points[i + 1].position);
            if (!pingPong && points.Length > 1 && i == points.Length - 1)
                Gizmos.DrawLine(points[i].position, points[0].position);
        }
    }
}
