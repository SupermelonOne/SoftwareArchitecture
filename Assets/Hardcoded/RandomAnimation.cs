using UnityEngine;

public class RandomAnimation : MonoBehaviour
{
    private Animator animator;
    private float idleTimer = 0;
    [SerializeField] private float idleTime = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetInteger("Idle", 0);
        animator.SetBool("Shoot", false);

        idleTimer += Time.deltaTime;
        if (idleTimer > idleTime)
        {
            //do animation
            animator.SetInteger("Idle", Random.Range(1, 5));
            idleTimer = 0;
        }

        if (Random.Range(1, 2000) <= 1)
        {
            animator.SetBool("Shoot", true);
        }
    }
}
