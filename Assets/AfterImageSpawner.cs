using UnityEngine;

public class AfterImageSpawner : MonoBehaviour
{
    public GameObject afterImagePrefab;
    public float spawnRate = 0.04f;
    public float lifeTime = 0.3f;

    Rigidbody2D rb;
    float timer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (rb.linearVelocity.magnitude > 8f)
        {
            timer += Time.deltaTime;
            if (timer >= spawnRate)
            {
                SpawnGhost();
                timer = 0f;
            }
        }
    }

    void SpawnGhost()
    {
        GameObject ghost = Instantiate(afterImagePrefab, transform.position, transform.rotation);
        Destroy(ghost, lifeTime);
    }
}
