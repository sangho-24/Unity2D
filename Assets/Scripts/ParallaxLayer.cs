using UnityEngine;

[System.Serializable]
public class ParallaxLayer
{
    [SerializeField] private Transform bgTransform;
    [SerializeField] private float parallaxMultiplier;
    [SerializeField] private bool loopLayer;
    [SerializeField] private float loopOffset;

    private float layerWidth;
    public void UpdateLayer(float deltaX)
    {
        Vector3 newPosition = bgTransform.position;
        newPosition.x += deltaX * parallaxMultiplier;
        bgTransform.position = newPosition;
    }

    public void SetlayerWidth()
    {
        if (!loopLayer)
        {
            return;
        }
        layerWidth = bgTransform.GetComponent<SpriteRenderer>().bounds.size.x;
    }
    public void LoopLayer(float cameraLeftEdge, float cameraRightEdge)
    {
        if (!loopLayer)
        {
            return;
        }
        if (bgTransform.position.x + layerWidth / 2 < cameraLeftEdge)
        {
            bgTransform.position += new Vector3(layerWidth + loopOffset, 0, 0);
        }
        else if (bgTransform.position.x - layerWidth / 2 > cameraRightEdge)
        {
            bgTransform.position -= new Vector3(layerWidth + loopOffset, 0, 0);
        }
    }
}
