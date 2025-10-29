using UnityEngine;

public class Waving : MonoBehaviour
{
    [SerializeField] private float maxSpeed = 0.1f;
    [SerializeField] private float acceleration = 0.1f;
    [SerializeField] private float velocity = 0;
    private bool goUp = false;
    void Start()
    {
        velocity = maxSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        if (velocity >= maxSpeed)
        {
            goUp = false;
        }
        if (velocity <= -maxSpeed)
        {
            goUp = true;
        }
        if (goUp)
        {
            velocity += acceleration * Time.deltaTime;
        }
        else
        {
            velocity -= acceleration * Time.deltaTime;
        }
        transform.Translate(new Vector3(0, velocity * Time.deltaTime, 0));
    }
}
