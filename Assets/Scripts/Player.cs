using UnityEngine;
using Unity.Netcode;

public class Player : NetworkBehaviour
{
[SerializeField] private float speed;
private Rigidbody rb;
[SerializeField] private Material playerMaterial;
[SerializeField] private Material enemyMaterial;

private MeshRenderer meshRenderer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        meshRenderer = GetComponent<MeshRenderer>();
    }
private void Start()
    {
        if (IsOwner)
        {
            meshRenderer.material = playerMaterial;
        }
        else
        {
            meshRenderer.material = enemyMaterial;
        }
    }
private void Update()
    {
        if (IsOwner)
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            rb.linearVelocity = new Vector3(h * speed, rb.linearVelocity.y, v * speed);
        }
    }
}