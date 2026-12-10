using UnityEngine;

public class ParallaxManager : MonoBehaviour
{
    public Camera your_camera;
    public float parallax_value;
    Vector3 startposition;

    void Start()
    {
        startposition = transform.position;
    }

    void Update()
    {
        Vector3 relative_pos = your_camera.transform.position * parallax_value;
        relative_pos.z = startposition.z;
        transform.position = startposition + relative_pos;
    }
}