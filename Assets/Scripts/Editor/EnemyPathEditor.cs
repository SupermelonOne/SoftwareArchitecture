using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EnemyPath))]
public class EnemyPathEditor : Editor
{
    private EnemyPath enemyPath;
    private void OnEnable()
    {
        enemyPath = (EnemyPath)target;
    }

    private void OnSceneGUI()
    {
        if (enemyPath.points == null)
            return;
        //DrawAndMovePoints();

        ShowAndMovePoints();
    }

    void DrawAndMovePoints()
    {
        Transform handleTransform = enemyPath.transform;
        Quaternion handleRotation = Tools.pivotRotation == PivotRotation.Local ?
        handleTransform.rotation : Quaternion.identity;

        EditorGUI.BeginChangeCheck();
        Vector3 newPosition = Handles.PositionHandle(handleTransform.position, handleRotation);
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(enemyPath.transform, "Move curve");
            EditorUtility.SetDirty(enemyPath);
            enemyPath.transform.position = newPosition;
        }

    }

    private void ShowAndMovePoints()
    {
        Vector3 previousPoint = Vector3.zero;
        for (int i = 0; i < enemyPath.points.Count; i++)
        {
            Vector3 currentPoint = enemyPath.points[i];

            // TODO (1.2): Draw a line from previous point to current point, in white
            if (i < enemyPath.points.Count - 1)
            {
                Debug.DrawLine(currentPoint, enemyPath.points[i + 1]);
            }
            else
            {
                Debug.DrawLine(currentPoint, enemyPath.points[0]);
            }

            previousPoint = currentPoint;

            // TODO (1.2): 
            // Draw position handles (see the above example code)
            // Record in the undo list and mark the scene dirty when the handle is moved.

            //Vector3 newLocation = curve.GetPoint(i);
            Vector3 worldPoint = enemyPath.points[i];

            EditorGUI.BeginChangeCheck();

            Vector3 movedWorldPoint = Handles.PositionHandle(worldPoint, enemyPath.transform.rotation);

            //newLocation = Handles.PositionHandle(newLocation, Quaternion.identity);

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(enemyPath, "move location");
                enemyPath.points[i] = enemyPath.transform.InverseTransformPoint(movedWorldPoint);
                EditorUtility.SetDirty(enemyPath);
            }

        }
    }
}
