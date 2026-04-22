using UnityEngine;

public class ObstacleDestroyer : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Obstacle obstacle = collision.GetComponentInParent<Obstacle>();
        
        if (obstacle != null)
        {
            Destroy(obstacle.gameObject);
        }
    }
}
