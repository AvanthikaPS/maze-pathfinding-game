using UnityEngine;

public class MovingHazard : MonoBehaviour
{
    public Transform[] patrolPoints;
    public float speed = 2f;
    Vector3 originalScale;

    int currentIndex = 0;

    void Start()
    {
        originalScale = transform.localScale;   
        if (GameModeManager.Instance != null &&
            GameModeManager.Instance.IsHardcore())
        {
            speed *= 1.5f;
        }
    }

    void Update()
    {
        if (patrolPoints.Length == 0) return;

        Transform target = patrolPoints[currentIndex];

        // 🔥 MOVE
        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );


        // 🔥 FACE DIRECTION (IMPORTANT FOR YOUR FIREBALL)
        // Vector2 direction = (target.position - transform.position).normalized;

        // // 🔥 Rotate fireball to match movement direction
        // float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        // transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        // transform.Rotate(0, 0, 200 * Time.deltaTime);

        Vector2 direction = (target.position - transform.position).normalized;

        // Rotate fireball
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Stretch in movement direction
        float stretch = speed * 0.15f;

        transform.localScale = new Vector3(
            originalScale.x + stretch,
            originalScale.y - stretch * 0.5f,
            1
        );

        // 🔥 SWITCH POINT
        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            currentIndex = (currentIndex + 1) % patrolPoints.Length;
        }
    }
}