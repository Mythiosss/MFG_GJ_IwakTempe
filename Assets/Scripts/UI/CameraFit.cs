using UnityEngine;

[ExecuteAlways, RequireComponent(typeof(Camera))]
public class CameraFit : MonoBehaviour
{
    [SerializeField] float size = 7.91f;
    [SerializeField] Vector2 designResolution = new Vector2(1920f, 1080f);

    Camera cam;

    void OnEnable() => cam = GetComponent<Camera>();

    void Update() => cam.orthographicSize = size * Mathf.Max(1f, designResolution.x / designResolution.y / cam.aspect);
}
