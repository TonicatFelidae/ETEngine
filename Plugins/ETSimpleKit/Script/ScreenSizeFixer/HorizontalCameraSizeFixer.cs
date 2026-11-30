using UnityEngine;

/// <summary>
/// HorizontalCameraSizeFixer resizes camera height to fit the 2D gameobject height
/// </summary>
public class HorizontalCameraSizeFixer : MonoBehaviour
{
    public Transform targetObject; // Assign your game object here

    private Camera _camera;
    private float _initialOrthographicSize;
    private float _targetHeight;

    private void Start()
    {
        Resize();
    }

    private void OnValidate()
    {
        if (targetObject != null)
            Resize();
    }

    private float CalculateTargetHeight()
    {
        Bounds bounds = CalculateObjectBounds(targetObject);
        return bounds.size.y;
    }

    private Bounds CalculateObjectBounds(Transform objTransform)
    {
        Renderer renderer = objTransform.GetComponent<Renderer>();
        if (renderer != null)
        {
            return renderer.bounds;
        }
        else
        {
            Debug.LogWarning("Object does not have a renderer!");
            return new Bounds(objTransform.position, Vector3.zero);
        }
    }

    public void Resize()
    {
        _camera = GetComponent<Camera>();
        _initialOrthographicSize = _camera.orthographicSize;

        if (targetObject != null)
        {
            _targetHeight = CalculateTargetHeight();

            float newOrthographicSize = _targetHeight * 0.5f;
            Debug.Log("[HorizontalCameraSizeFixer] new OrthographicSize: " + newOrthographicSize);
            _camera.orthographicSize = newOrthographicSize;
        }
    }
}
