using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class EPListOfVectors : EnemyPathfinding
{
    public List<Vector3> points;
    private int currentPoint = 0;

    public override void Move(float speed, Transform transform)
    {
        Debug.Log("walking");
        if (currentPoint < points.Count)
        {
            transform.Translate((transform.position - points[currentPoint]) * speed * Time.deltaTime);
        }
    }
}
