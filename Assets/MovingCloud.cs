using UnityEngine;

public class MovingCloud : MonoBehaviour
{
    public enum MoveType { Horizontal, Vertical, Disappearing }
    public MoveType cloudType = MoveType.Horizontal;

    public float moveSpeed = 2.0f;
    public float moveRange = 1.5f;
    private Vector3 startPos;
    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxCollider;

    void Start()
    {
        startPos = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        if (cloudType == MoveType.Horizontal)
        {
            float newX = startPos.x + Mathf.Sin(Time.time * moveSpeed) * moveRange;
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
        }
        else if (cloudType == MoveType.Vertical)
        {
            float newY = startPos.y + Mathf.Sin(Time.time * moveSpeed) * moveRange;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "cat")
        {
            if (cloudType != MoveType.Disappearing)
            {
                collision.transform.SetParent(this.transform);
            }
            else
            {
                Invoke("HideCloud", 1.2f);
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.name == "cat" && this.gameObject.activeInHierarchy)
        {
            collision.transform.SetParent(null);
        }
    }

    void HideCloud()
    {
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        if (boxCollider != null) boxCollider.enabled = false;
        Invoke("ShowCloud", 2.0f);
    }

    void ShowCloud()
    {
        if (spriteRenderer != null) spriteRenderer.enabled = true;
        if (boxCollider != null) boxCollider.enabled = true;
    }
}
