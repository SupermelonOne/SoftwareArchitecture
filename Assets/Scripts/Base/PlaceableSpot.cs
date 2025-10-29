using UnityEngine;

public class PlaceableSpot : MonoBehaviour
{
    private bool covered = false;
    public void SetCovered(bool setTo)
    {
        covered = setTo;
    }
    public bool getCovered()
    {
        return covered;
    }
}
