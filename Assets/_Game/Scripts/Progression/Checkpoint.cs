using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider))]
public sealed class Checkpoint : MonoBehaviour
{
    [SerializeField, Tooltip("Unique and stable within the level. Keep it when moving the checkpoint.")]
    private string checkpointId;
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private MeshRenderer[] indicators;
    [SerializeField] private Material inactiveMaterial;
    [SerializeField] private Material activeMaterial;

    public string Id => checkpointId;
    public Transform RespawnPoint => respawnPoint;
    public bool IsActivated { get; private set; }

    private void OnTriggerEnter(Collider other)
    {
        var body = other.attachedRigidbody;
        if (isActiveAndEnabled && !IsActivated && body && body.CompareTag("Player") &&
            body.TryGetComponent(out ScoreManager score))
            score.TryActivate(this);
    }

    internal bool CanRespawn(Rigidbody body, BoxCollider hull)
    {
        if (!respawnPoint || !isActiveAndEnabled)
            return false;

        Vector3 scale = hull.transform.lossyScale;
        Vector3 center = respawnPoint.position + respawnPoint.rotation * Vector3.Scale(hull.center, scale);
        Vector3 half = Vector3.Scale(hull.size * 0.5f, new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
        Physics.SyncTransforms();
        foreach (var overlap in Physics.OverlapBox(center, half, respawnPoint.rotation, Physics.AllLayers, QueryTriggerInteraction.Ignore))
        {
            if (overlap.attachedRigidbody != body &&
                !Physics.GetIgnoreLayerCollision(hull.gameObject.layer, overlap.gameObject.layer))
                return false;
        }
        return true;
    }

    internal void SetActivated()
    {
        IsActivated = true;
        if (indicators == null || !activeMaterial)
            return;

        foreach (var renderer in indicators)
        {
            if (renderer)
                renderer.sharedMaterial = activeMaterial;
        }
    }

    private void Awake()
    {
        if (indicators == null || !inactiveMaterial)
            return;

        foreach (var renderer in indicators)
        {
            if (renderer)
                renderer.sharedMaterial = inactiveMaterial;
        }
    }
}
