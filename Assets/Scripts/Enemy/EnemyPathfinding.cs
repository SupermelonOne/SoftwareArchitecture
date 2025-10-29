using UnityEngine;

public abstract class EnemyPathfinding : MonoBehaviour
{
    public abstract void Move(float speed, Transform transform);
}
