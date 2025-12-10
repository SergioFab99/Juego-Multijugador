using UnityEngine;
using Unity.Netcode;
using Unity.Cinemachine;

public class PlayerCameraBinder : NetworkBehaviour
{
    [SerializeField] private Transform cameraTarget;

    [System.Obsolete]
    private void Start()
    {
        if (!IsOwner) return;

        CinemachineFreeLook freeLook = FindObjectOfType<CinemachineFreeLook>();
        if (freeLook == null || cameraTarget == null) return;

        freeLook.Follow = cameraTarget;
        freeLook.LookAt = cameraTarget;
    }
}
