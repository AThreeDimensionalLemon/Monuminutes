using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class TopDownInteraction : MonoBehaviour
{
    [SerializeField] private Camera sceneCamera;
    [SerializeField] private LayerMask interactableLayers;
    [SerializeField] private float smoothRotationSpeed = 120f;
    [SerializeField] private float scrollRotationSpeed = 15f; // degrees per scroll tick
    [SerializeField] private float scaleRate = 0.5f;

    [Header("Block Sound Effects")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private AudioClip releaseSound;
    [SerializeField, Range(0f, 1f)] private float pickupVolume = 0.65f;
    [SerializeField, Range(0f, 1f)] private float releaseVolume = 0.8f;
    [SerializeField, Range(0.5f, 2f)] private float pickupPitch = 1.2f;
    [SerializeField, Range(0.5f, 2f)] private float releasePitch = 1f;

    private AudioSource pickupSource;
    private AudioSource releaseSource;
    private Transform selected;
    private Plane dragPlane;
    private Vector3 dragOffset;
    private bool dragging;

    private void Awake()
    {
        if (sceneCamera == null)
            sceneCamera = Camera.main;

        pickupSource = CreateSoundSource();
        releaseSource = CreateSoundSource();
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

            // Raycast UI directly: input module pointer state may lag Update by one frame.
            if (IsPointerOverUI()) return;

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
                    PlaySound(pickupSource, pickupSound, pickupVolume, pickupPitch);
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
        {
            if (dragging && selected != null)
                PlaySound(releaseSource, releaseSound, releaseVolume, releasePitch);
            dragging = false;
        }

        if (selected != null)
        {
            bool scaleFlag = false;
            if (Keyboard.current != null)
            {
                float direction = 0f;

                if (Keyboard.current.qKey.isPressed) direction -= 1f;
                if (Keyboard.current.eKey.isPressed) direction += 1f;

                selected.Rotate(
                    Vector3.up,
                    direction * smoothRotationSpeed * Time.deltaTime,
                    Space.World
                );

                // scrollwheel object scaling
                if (dragging && Keyboard.current.shiftKey.isPressed)
                {
                    scaleFlag = true;
                    if (Mouse.current != null && Mouse.current.scroll.ReadValue().y != 0f)
                    {
                        float scrollDirection = Mouse.current.scroll.ReadValue().y / Mathf.Abs(Mouse.current.scroll.ReadValue().y);
                        selected.localScale += new Vector3(scrollDirection * scaleRate, scrollDirection * scaleRate, 0);
                        selected.localScale = new Vector3(Mathf.Max(0.1f, selected.localScale.x), Mathf.Max(0.1f, selected.localScale.y), selected.localScale.z);
                    }
                }
            }

            // scrollwheel rotation
            if (dragging && !scaleFlag && Mouse.current != null && Mouse.current.scroll.ReadValue().y != 0f)
            {
                float scrollDirection = Mouse.current.scroll.ReadValue().y / Mathf.Abs(Mouse.current.scroll.ReadValue().y);
                selected.Rotate(
                    Vector3.up,
                    scrollDirection * scrollRotationSpeed,
                    Space.World
                );
            }
        }
    }

    private AudioSource CreateSoundSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f; // Consistent volume with the fixed overhead camera.
        return source;
    }

    private static void PlaySound(AudioSource source, AudioClip clip, float volume, float pitch)
    {
        if (source == null || clip == null) return;
        source.pitch = pitch;
        source.PlayOneShot(clip, volume);
    }

    private static bool IsPointerOverUI()
    {
        if (EventSystem.current == null) return false;
        var pointer = new PointerEventData(EventSystem.current)
        {
            position = Mouse.current.position.ReadValue()
        };
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, hits);
        return hits.Exists(hit => hit.module is UnityEngine.UI.GraphicRaycaster);
    }

    private void OnDisable()
    {
        dragging = false;
        selected = null;
    }
}