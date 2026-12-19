using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    public enum Player
    {
        air,
        earth,
    }

    public Player player;
    public bool Grounded;
    public bool right;
    public GameObject Ground;
    public float Offset;

    void Update()
    {
        if (player == Player.earth)
        {
            if (Keyboard.current.dKey.isPressed)
            {
                gameObject.transform.position += new Vector3(1.8f, 0, 0) * Time.deltaTime;
            }
            if (Keyboard.current.aKey.isPressed)
            {
                gameObject.transform.position += new Vector3(-1.8f, 0, 0) * Time.deltaTime;
            }
            if (Keyboard.current.wKey.wasPressedThisFrame && Grounded)
            {
                gameObject
                    .GetComponent<Rigidbody2D>()
                    .AddForce(new Vector2(0, 1) * 4, ForceMode2D.Impulse);
                Grounded = false;
            }
            if (Keyboard.current.eKey.wasPressedThisFrame && Ground != null)
            {
                var Clone = Instantiate(Ground, new Vector3(gameObject.transform.position.x, gameObject.transform.position.y - Offset, gameObject.transform.position.z), Quaternion.identity);
            }
        }
        else
        {
            if (Keyboard.current.lKey.isPressed)
            {
                gameObject.transform.position += new Vector3(1.8f, 0, 0) * Time.deltaTime;
                right = true;
            }
            if (Keyboard.current.jKey.isPressed)
            {
                gameObject.transform.position += new Vector3(-1.8f, 0, 0) * Time.deltaTime;
                right = false;
            }
            if (Keyboard.current.iKey.wasPressedThisFrame && Grounded)
            {
                gameObject
                    .GetComponent<Rigidbody2D>()
                    .AddForce(new Vector2(0, 1) * 4, ForceMode2D.Impulse);
                Grounded = false;
            }
            if (Keyboard.current.spaceKey.wasPressedThisFrame && right)
            {
                gameObject
                    .GetComponent<Rigidbody2D>()
                    .AddForce(new Vector2(1, 0) * 4, ForceMode2D.Impulse);
            }
            else if (Keyboard.current.spaceKey.wasPressedThisFrame && !right)
            {
                gameObject
                    .GetComponent<Rigidbody2D>()
                    .AddForce(new Vector2(-1, 0) * 4, ForceMode2D.Impulse);
            }
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Grounded = true;
        }
    }
}
