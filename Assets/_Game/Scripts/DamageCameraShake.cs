using Unity.Cinemachine;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(CinemachineCamera))]
public sealed class DamageCameraShake : CinemachineExtension
{
    [SerializeField, Min(0f)] private float amplitude = 1f;
    [SerializeField, Min(0.01f)] private float duration = 0.20f;

    private const float Frequency = 12f;
    private float startedAt = float.NegativeInfinity;

    internal void Play() => startedAt = Time.time;

    internal void Clear() => startedAt = float.NegativeInfinity;

    protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam,
        CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
        if (stage != CinemachineCore.Stage.Finalize || deltaTime < 0f)
            return;

        float elapsed = Time.time - startedAt;
        if (elapsed >= duration)
            return;

        float falloff = 1f - elapsed / duration;
        float phase = elapsed * (2f * Mathf.PI * Frequency);
        var offset = new Vector3(Mathf.Sin(phase), 0.6f * Mathf.Sin(phase + 0.9f), 0f);
        state.PositionCorrection += state.RawOrientation * (offset * (amplitude * falloff * falloff));
    }
}
