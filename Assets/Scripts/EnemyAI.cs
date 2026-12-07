
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float detectionRange = 15f;
    public float moveSpeed = 3f;
    public float attackRange = 2f;

    private HealthSystem playerHealth;

    void Start()
    {
        if (player != null)
            playerHealth = player.GetComponent<HealthSystem>();
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(
            transform.position, player.position
        );

        if (distance <= detectionRange)
        {
            if (distance > attackRange)
            {
                transform.LookAt(player.position);

                transform.position = Vector3.MoveTowards(
                    transform.position,
                    player.position,
                    moveSpeed * Time.deltaTime
                );
            }
        }
    }
}
