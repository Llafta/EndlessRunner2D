using UnityEngine;

public class ObstacleMover : MonoBehaviour
{
    public float destroyX = -12f;

    void Update()
    {
        transform.Translate(Vector2.left * GameManager.currentSpeed * Time.deltaTime);

        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}