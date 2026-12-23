# pico-vr-toolkit

PICO XR spatial app toolkit — a collection of Unity utility scripts for building PICO XR spatial apps, designed to work alongside VRLibrary.

## Utilities (Assets/Scripts)

- **SpatialPanelAnchor.cs** — keeps a spatial UI panel at a comfortable distance in front of the user's head pose, smoothly following head movement.
- **HeadPoseTracker.cs** — reads the head-mounted display pose through Unity XR (the XR runtime used by the PICO Unity SDK) and mirrors it onto a transform.
- **GazeRaycaster.cs** — casts a ray from the user's head pose for gaze-based selection, with enter/exit events.

## Usage

Copy the scripts into a Unity project targeting PICO XR (PICO Unity SDK / Unity XR), add the components to GameObjects in your spatial scene, and wire the head transform to your XR camera rig.

Early-stage toolkit, growing alongside VRLibrary.
