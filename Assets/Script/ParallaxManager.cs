using UnityEngine;

public class Parallax : MonoBehaviour
{

    [System.Serializable]
    public class ParallaxLayer
    {
        public Transform layer;
        [Range(0,1)]public float parallaxFactor;
    }

    public ParallaxLayer[] layers;

    public Transform camTransform;
    private Vector3 startCameraPosition;
    private Vector3[] startLayerPositions;

    void Awake()
    {
        if (camTransform == null && Camera.main != null)
            camTransform = Camera.main.transform;

        startLayerPositions = new Vector3[layers.Length];
        for (int i = 0; i < layers.Length; i++)
        {
            if (layers[i].layer != null)
                startLayerPositions[i] = layers[i].layer.position;
        }
    }

    void Start()
    {
        if (camTransform == null)
            return;

        startCameraPosition = camTransform.position;
    }

    void LateUpdate()
    {
        if (camTransform == null)
            return;

        Vector3 cameraDelta = camTransform.position - startCameraPosition;

        for (int i = 0; i < layers.Length; i++)
        {
            ParallaxLayer layer = layers[i];
            if (layer.layer == null)
                continue;

            float moveX = cameraDelta.x * layer.parallaxFactor;
            float moveY = cameraDelta.y * layer.parallaxFactor;

            layer.layer.position = startLayerPositions[i] + new Vector3(moveX, moveY, 0);
        }
    }
}
