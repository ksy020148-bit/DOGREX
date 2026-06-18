using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private float speed;
    private float despawnX;

    public void Init(float moveSpeed, float despawnPositionX)
    {
        speed = moveSpeed;
        despawnX = despawnPositionX;
    }

    private void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < despawnX)
            Destroy(gameObject);
    }
}
