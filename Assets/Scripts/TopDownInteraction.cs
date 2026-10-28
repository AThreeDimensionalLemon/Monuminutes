using UnityEngine;
using UnityEngine.InputSystem;

public class TopDownInteraction : MonoBehaviour
{
    [SerializeField] private Camera sceneCamera;
    [SerializeField] private LayerMask interactableLayers;
    [SerializeField] private float rotationSpeed = 120f;

    private Transform selected;
    private Plane dragPlane;
    private Vector3 dragOffset;
    private bool dragging;

    private void Awake()
    {
        if (sceneCamera == null)
            sceneCamera = Camera.main;
    }

    private void Update()
    {
        if (sceneCamera == null || Mouse.current == null)
            return;

        Ray ray = sceneCamera.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            dragging = false;
            selected = null;

            if (Physics.Raycast(
                ray, out RaycastHit hit,
                Mathf.Infinity, interactableLayers))
            {
                selected = hit.collider.transform;

                // Keep movement at the cube's current height.
                dragPlane = new Plane(Vector3.up, selected.position);

                if (dragPlane.Raycast(ray, out float distance))
                {
                    dragOffset = selected.position - ray.GetPoint(distance);
                    dragging = true;
                }
            }
        }

        if (dragging &&
            selected != null &&
            Mouse.current.leftButton.isPressed &&
            dragPlane.Raycast(ray, out float dragDistance))
        {
            selected.position = ray.GetPoint(dragDistance) + dragOffset;
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
            dragging = false;

        if (selected != null && Keyboard.current != null)
        {
            float direction = 0f;

            if (Keyboard.current.qKey.isPressed) direction -= 1f;
            if (Keyboard.current.eKey.isPressed) direction += 1f;

            selected.Rotate(
                Vector3.up,
                direction * rotationSpeed * Time.deltaTime,
                Space.World
            );
        }
    }

    private void OnDisable()
    {
        dragging = false;
        selected = null;
    }
}