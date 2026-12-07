using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class MobileTouchController : MonoBehaviour
{
    // Zone is locked to where the finger first landed.
    // Set to false if you want the zone to follow the finger across regions.
    [SerializeField] private bool lockZoneOnPress = true;

    public event Action<ScreenZone> OnZonePressed;
    public event Action<ScreenZone> OnZoneHeld;    // fires every frame while held
    public event Action<ScreenZone> OnZoneReleased;

    // Maps finger index → the zone it started in
    private readonly Dictionary<int, ScreenZone> _activeTouches = new();

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();

        Touch.onFingerDown += HandleFingerDown;
        Touch.onFingerUp   += HandleFingerUp;
    }

    private void OnDisable()
    {
        Touch.onFingerDown -= HandleFingerDown;
        Touch.onFingerUp   -= HandleFingerUp;

        EnhancedTouchSupport.Disable();
        _activeTouches.Clear();
    }

    private void Update()
    {
        foreach (Finger finger in Touch.activeFingers)
        {
            if (!_activeTouches.TryGetValue(finger.index, out ScreenZone zone))
                continue;

            ScreenZone currentZone = lockZoneOnPress
                ? zone
                : GetZone(finger.screenPosition);

            OnZoneHeld?.Invoke(currentZone);
        }
    }

    private void HandleFingerDown(Finger finger)
    {
        ScreenZone zone = GetZone(finger.screenPosition);
        _activeTouches[finger.index] = zone;
        OnZonePressed?.Invoke(zone);
    }

    private void HandleFingerUp(Finger finger)
    {
        if (!_activeTouches.TryGetValue(finger.index, out ScreenZone zone))
            return;

        ScreenZone releaseZone = lockZoneOnPress
            ? zone
            : GetZone(finger.screenPosition);

        OnZoneReleased?.Invoke(releaseZone);
        _activeTouches.Remove(finger.index);
    }

    private static ScreenZone GetZone(Vector2 screenPosition)
    {
        float third = Screen.width / 3f;

        return screenPosition.x switch
        {
            var x when x < third       => ScreenZone.Left,
            var x when x < third * 2f  => ScreenZone.Middle,
            _                          => ScreenZone.Right
        };
    }
}