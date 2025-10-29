using UnityEngine;

public class Placeable : MonoBehaviour
{
    /*[SerializeField]*/
    protected float yOffset = .5f;
    [SerializeField] protected LayerMask layersToHit;

    [SerializeField] protected bool placed = false;
    private Camera mainCamera;
    
    protected void Placing()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            return;
        }
        RaycastHit hit;
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit, Mathf.Infinity, layersToHit))
        {
            PlaceableSpot spotHit = hit.transform.GetComponent<PlaceableSpot>();
            if (!spotHit.getCovered())
            {
                transform.position = hit.transform.position + new Vector3(0, yOffset, 0);
                if (Input.GetMouseButtonDown(0))
                {
                    placed = true;
                    spotHit.SetCovered(true);
                }
            }
        }
    }
}
