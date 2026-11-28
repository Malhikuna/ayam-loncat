using Unity.VisualScripting;
using UnityEngine;

public class ObstacleMover : MonoBehaviour
{
    public float speed = 7f;
    public float leftBound = -12f;

    void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        if (transform.position.x < leftBound)
        {
            Destroy(gameObject);
        }
    }
}
