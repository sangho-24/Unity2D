using UnityEngine;

[DefaultExecutionOrder(200)]
public class ParallaxBackground : MonoBehaviour
{
    [SerializeField] private ParallaxLayer[] parallaxLayers;

    private Camera mainCamera;
    private float lastCameraX;
    private float cameraHalfWidth;

    void Awake()
    {
        mainCamera = Camera.main;
        cameraHalfWidth = mainCamera.orthographicSize * mainCamera.aspect;
        foreach (ParallaxLayer layer in parallaxLayers)
        {
            layer.SetlayerWidth();
        }
    }

    void Start()
    {
        lastCameraX = mainCamera.transform.position.x;
    }

    void LateUpdate()
    {
        float cameraX = mainCamera.transform.position.x;
        float deltaX = cameraX - lastCameraX;
        lastCameraX = cameraX;

        float cameraLeftEdge = cameraX - cameraHalfWidth;
        float cameraRightEdge = cameraX + cameraHalfWidth;

        foreach (ParallaxLayer layer in parallaxLayers)
        {
            layer.UpdateLayer(deltaX);
            layer.LoopLayer(cameraLeftEdge, cameraRightEdge);
        }
    }
}
