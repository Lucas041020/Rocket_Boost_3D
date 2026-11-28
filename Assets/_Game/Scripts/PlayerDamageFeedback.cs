using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(CollisionManager), typeof(LevelFlow))]
public sealed class PlayerDamageFeedback : MonoBehaviour
{
    private const float FlashDuration = 0.13f;
    private const float FlashStrength = 0.92f;
    private const float PulseStrength = 0.68f;
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorProperty = Shader.PropertyToID("_Color");
    private static readonly Color HitColor = new(1f, 0.08f, 0.045f);

    [SerializeField] private DamageCameraShake cameraShake;

    private readonly List<Surface> surfaces = new();
    private CollisionManager damage;
    private LevelFlow flow;
    private float startedAt;
    private float duration;
    private bool active;

    private void Awake()
    {
        damage = GetComponent<CollisionManager>();
        flow = GetComponent<LevelFlow>();

        foreach (var renderer in GetComponentsInChildren<MeshRenderer>())
        {
            var materials = renderer.sharedMaterials;
            for (int slot = 0; slot < materials.Length; slot++)
            {
                var material = materials[slot];
                if (!material)
                    continue;

                int property;
                if (material.HasProperty(BaseColor))
                    property = BaseColor;
                else if (material.HasProperty(ColorProperty))
                    property = ColorProperty;
                else
                    continue;

                surfaces.Add(new Surface(renderer, slot, property, material.GetColor(property)));
            }
        }
    }

    private void OnEnable()
    {
        damage.DamageReceived += ShowHit;
        flow.StateChanged += OnLevelFinished;
        flow.PositionRestored += Clear;
    }

    private void OnDisable()
    {
        damage.DamageReceived -= ShowHit;
        flow.StateChanged -= OnLevelFinished;
        flow.PositionRestored -= Clear;
        Clear();
    }

    private void ShowHit(float protectionDuration)
    {
        Clear();
        if (cameraShake)
            cameraShake.Play();
        if (flow.CurrentState != LevelFlow.State.Active)
            return;

        foreach (var surface in surfaces)
            surface.Capture();
        startedAt = Time.time;
        duration = protectionDuration;
        active = true;
        Tint(FlashStrength);
    }

    private void Update()
    {
        if (!active)
            return;

        float elapsed = Time.time - startedAt;
        if (elapsed >= duration)
        {
            Clear();
            return;
        }

        if (elapsed < FlashDuration)
        {
            Tint(Mathf.Lerp(FlashStrength, PulseStrength, elapsed / FlashDuration));
            return;
        }

        float progress = (elapsed - FlashDuration) / (duration - FlashDuration);
        float pulse = 0.5f + 0.5f * Mathf.Cos(progress * (5f * Mathf.PI));
        Tint(PulseStrength * pulse * Mathf.Lerp(1f, 0.75f, progress));
    }

    private void Tint(float strength)
    {
        foreach (var surface in surfaces)
            surface.Tint(strength);
    }

    private void OnLevelFinished(LevelFlow.State state) => Clear();

    private void Clear()
    {
        if (cameraShake)
            cameraShake.Clear();
        if (!active)
            return;

        foreach (var surface in surfaces)
            surface.Restore();
        active = false;
    }

    private sealed class Surface
    {
        private readonly MeshRenderer renderer;
        private readonly int slot;
        private readonly int property;
        private readonly Color materialColor;
        private readonly MaterialPropertyBlock original = new();
        private readonly MaterialPropertyBlock tinted = new();
        private Color color;

        internal Surface(MeshRenderer renderer, int slot, int property, Color materialColor)
        {
            this.renderer = renderer;
            this.slot = slot;
            this.property = property;
            this.materialColor = materialColor;
        }

        internal void Capture()
        {
            renderer.GetPropertyBlock(original, slot);
            if (original.isEmpty)
                renderer.GetPropertyBlock(tinted);
            else
                renderer.GetPropertyBlock(tinted, slot);
            color = tinted.HasColor(property) ? tinted.GetColor(property) : materialColor;
        }

        internal void Tint(float strength)
        {
            var target = new Color(HitColor.r, HitColor.g, HitColor.b, color.a);
            tinted.SetColor(property, Color.Lerp(color, target, strength));
            renderer.SetPropertyBlock(tinted, slot);
        }

        internal void Restore()
        {
            if (renderer)
                renderer.SetPropertyBlock(original.isEmpty ? null : original, slot);
        }
    }
}
