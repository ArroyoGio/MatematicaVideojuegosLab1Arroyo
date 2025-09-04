using UnityEngine;

public class Raycast : MonoBehaviour
{
    public float rayLength = 2f;

    private void Update()
    {
        Vector2 direction = Vector2.down;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, rayLength);

        Debug.DrawRay(transform.position, direction*rayLength, Color.red);

        if (hit.collider != null)
        {
            Debug.Log("Golpeé a: " + hit.collider.name);
        }
    }
}
