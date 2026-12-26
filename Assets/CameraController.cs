using UnityEngine;

public class CameraController : MonoBehaviour
{
    GameObject player;
    public float minY = 0.0f;
    public float maxY = 17.0f;

    void Start()
    {
        this.player = GameObject.Find("cat");
    }

    void Update()
    {
        Vector3 playerPos = this.player.transform.position;
        float clampedY = Mathf.Clamp(playerPos.y, minY, maxY);
        transform.position = new Vector3(transform.position.x, clampedY, transform.position.z);
    }
}
