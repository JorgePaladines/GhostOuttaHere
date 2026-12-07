using UnityEngine;
using System;

public interface IPossessable
{
    bool IsPossessed { get; }

    /// <summary>
    /// Possession time limit in seconds:
    /// -1 = infinite time
    /// 0 = unpossessable
    /// >0 = time limit in seconds
    /// </summary>
    float PossessionTimeLimit { get; }

    /// <summary>
    /// Optional camera offset from the possessed object, used to position the camera when possessing this object.
    /// </summary>
    Vector3 CameraOffset { get; }

    /// <summary>
    /// Optional launch direction that the Main Possesion will be launched towards when unpossessed, from the current forward vector
    /// </summary>
    Vector3 LaunchDirection { get; }

    /// <summary>
    /// Kinda required to be used, so the Main Possession can be launched from a specific position when unpossessed.
    /// Because if not, it will launch from inside the object and just get possessed again immediately.
    /// </summary>
    Vector3 LaunchPosition { get; }

    /// <summary>
    /// Optional launch force applied to the Main Possession when unpossessed, in addition to the LaunchDirection.
    /// If not specified, it will use the default launch force defined in the Main Possession.
    /// </summary>
    float LaunchForce { get; }
    
    /// <summary>
    /// Access to the GameObject's transform
    /// </summary>
    Transform transform { get; }

    Vector3 GetCurrentVelocity();
    
    // Called when possession starts
    void OnPossess(Vector3 velocityBefore);
    
    // Called when possession ends
    void OnUnpossess();

    // Input handlers - mirroring mobile zone events
    void OnLeftZonePressed();
    void OnLeftZoneHeld();
    void OnLeftZoneReleased();

    void OnRightZonePressed();
    void OnRightZoneHeld();
    void OnRightZoneReleased();

    void OnMiddleZonePressed();   
    void OnMiddleZoneHeld();
    void OnMiddleZoneReleased();
}