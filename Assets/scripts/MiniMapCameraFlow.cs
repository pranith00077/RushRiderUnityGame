using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    public Transform player;
    public float height = 25f;

    void LateUpdate()
    {
        if (player == null) return;

        transform.position = new Vector3(
            player.position.x,
            height,
            player.position.z + 6f
        );

        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }
}