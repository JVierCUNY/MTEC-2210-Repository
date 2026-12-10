using UnityEngine;
using UnityEngine.InputSystem;

public class wasd : MonoBehaviour
{

    public float speed = 8f;
    public float accel = 2f;
    public bool grounded = false;
    public bool moving = false;
    public bool jumping = false;
    public bool falling = false;
    public Vector2 direction;
    public Rigidbody2D littleGuy;
    public float ascend = 360f;
    public Animator myAnim;

    //we could declare keys as vars here


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        // clean direction vector before figuring out WASD
        direction = Vector2.zero;
        

        //if (Keyboard.current.wKey.isPressed)
        //{
        //    direction += Vector2.up * speed;
        //}

        //if (Keyboard.current.sKey.isPressed)
        //{
        //    direction += Vector2.down * speed;
        //}
        if (Keyboard.current.aKey.isPressed)
        {
            direction += Vector2.left * speed * Time.deltaTime;
            moving = true;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            direction += Vector2.right * speed * Time.deltaTime;
            moving = true;
        }
        else
        {
            moving = false;
        }

        transform.Translate(direction);

        //but to rotatE?
        //float rot = 0f;
        //if (Keyboard.current.qKey.isPressed)
        //{
        //    rot += 2f;
        //}
        //if (Keyboard.current.eKey.isPressed)
        //{
        //    rot -= 2f;
        //}

        //transform.Rotate(new Vector3(0, 0, rot));

        //if (Keyboard.current.spaceKey.wasPressedThisFrame)
		{
            //executes a jump

		}

        myAnim.SetBool("moving",moving);
        myAnim.SetBool("jumping",jumping);
        myAnim.SetBool("grounded",grounded);
        
    }
void FixedUpdate()
{
    if (Keyboard.current.spaceKey.isPressed && grounded)
    {
        littleGuy.AddForce(Vector2.up * ascend);

        jumping = true;
    }
    
    else if (littleGuy.linearVelocity.y < 0)
    {
        falling = true;
        jumping = false;
    }

        myAnim.SetBool("falling",falling);
}
void OnCollisionStay2D(Collision2D collision)
{
    Debug.Log("Colliding with " + collision.gameObject.name + " with tag " + collision.gameObject.tag);
    //this runs any frame we stay in contact with an object
    if (collision.gameObject.tag == "ground")
    {
        grounded = true;
        falling = false;
    }
}

private void OnCollisionExit2D(Collision2D collision)
{
    //this runs the frame we leave contact with an object
    if (collision.gameObject.tag == "ground")
    {
        grounded = false;
    }
}

}

//For paralax BG: Speed, accel, direction, playerspeed, and transform position of the background are all in update() moving alongside the player.


