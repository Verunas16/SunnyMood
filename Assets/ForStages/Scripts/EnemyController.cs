using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] public float enemySpeed = 2.0f;
    [SerializeField] public float platformLength = 6.0f;

    private float movementX = -1;
    private SpriteRenderer spriteRenderer;
    private Vector2 startingPosition;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    // Start is called before the first frame update
    void Start()
    {
        startingPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        ChangeDirection();
    }

    void FixedUpdate()
    {
        transform.Translate(enemySpeed * Time.deltaTime * new Vector2(movementX, 0), Space.World);
    }

    private void ChangeDirection()
    {
        if (transform.position.x < startingPosition.x - (platformLength / 2))
        {
            movementX = 1;
            spriteRenderer.flipX = true;
        }
        else if (transform.position.x > startingPosition.x + (platformLength / 2))
        {
            movementX = -1;
            spriteRenderer.flipX = false;
        }
    }
}
