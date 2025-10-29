using UnityEngine;

public class ScrollingMaterial : MonoBehaviour
{
    [SerializeField] private float scrollspeedX = 1;
    [SerializeField] private float scrollspeedY = 1;
    [SerializeField] private Material material;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (material == null)
            return;
        material.mainTextureOffset = new Vector2((Time.realtimeSinceStartup * scrollspeedX) % 1, (Time.realtimeSinceStartup * scrollspeedY) % 1);
    }
}
