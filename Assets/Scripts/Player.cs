using UnityEngine;
using Unity.Netcode;
using Unity.Collections;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(NetworkObject))]
public class Player : NetworkBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 5f;

    [Header("Visuals")]
    [SerializeField] private Material playerMaterial;
    [SerializeField] private Material enemyMaterial;

    private Rigidbody rb;
    private MeshRenderer meshRenderer;

    private NetworkVariable<FixedString32Bytes> playerName =
        new NetworkVariable<FixedString32Bytes>(
            "Player",
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Owner
        );

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        meshRenderer = GetComponent<MeshRenderer>();
    }

    public override void OnNetworkSpawn()
    {
        meshRenderer.material = IsOwner ? playerMaterial : enemyMaterial;
    }

    private void Update()
    {
        if (!IsOwner) return;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 currentVelocity = rb.linearVelocity;
        Vector3 targetVelocity = new Vector3(h * speed, currentVelocity.y, v * speed);
        rb.linearVelocity = targetVelocity;
    }

    public void SetName(string newName)
    {
        if (!IsOwner) return;

        if (string.IsNullOrWhiteSpace(newName))
        {
            newName = "Player";
        }

        playerName.Value = newName;
    }

    public string GetName()
    {
        return playerName.Value.ToString();
    }
}
