using UnityEngine;

public class LookAtPlayer : MonoBehaviour
{
    private SpriteRenderer sr;
    private Transform playerLocation;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        playerLocation = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        if (!playerLocation)
            return;

        float direction = (playerLocation.position - transform.position).normalized.x;
        sr.flipX = direction < 0;
    }
}
