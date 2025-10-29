using UnityEngine;

public abstract class EnemyBase : MonoBehaviour
{
    protected float health;
    protected float defense;
    protected float speed;

    abstract protected bool canWalk();
    protected EnemyPathfinding pathfinding;
    [SerializeField] protected GameObject pathFindingSystem;
    private void Start()
    {
        pathfinding = pathFindingSystem.GetComponent<EnemyPathfinding>();
        GameManager.Instance.enemies.Add(this);
    }

    private void Update()
    {
        if (canWalk())
        {
            pathfinding.Move(speed, transform);
        }
    }
}
