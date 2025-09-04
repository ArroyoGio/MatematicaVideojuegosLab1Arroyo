using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed = 5.0f;

    private void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        Vector2 movement = new Vector2(moveX, moveY);

        movement = movement.normalized;

        transform.Translate(movement*speed*Time.deltaTime);
    }
}
