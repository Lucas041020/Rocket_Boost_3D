using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace RocketBoost.Editor
{
    public sealed class PaletteEditorWindow : EditorWindow
    {
        private const string EditorFolder = "Assets/_Game/Editor";
        private const string MaterialFolder = "Assets/_Game/Materials";
        private const string TextureFolder = "Assets/_Game/Textures";
        private const string MaterialOutput = MaterialFolder + "/Palettes";
        private const string TextureOutput = TextureFolder + "/Palettes";
        private const string UndoLabel = "Aplicar material de paleta";

        private static readonly (string name, string[] colors)[] LevelPresets =
        {
            ("Research Outpost", new[] { "C9894B", "825B41", "E5CDA3", "384B50", "65C5C8" }),
            ("Industrial Sector", new[] { "202B35", "465A69", "287A9E", "59D9E8", "E5B544" }),
            ("Extraction Point", new[] { "211D32", "47345C", "8149A2", "D34E58", "EACBDD" })
        };

        private sealed class Slot
        {
            public MeshRenderer Renderer;
            public int Index;
            public Material Material;
            public Texture2D Texture;
        }

        private List<Slot> slots = new();
        private Slot active;
        private PaletteTexture palette;
        private PaletteTexture.Region region;
        private Material previewMaterial;
        private AnimationModeDriver previewDriver;
        private Material generated;

        private HelpBox status;
        private VisualElement controls, editControls, emissionControls, canvas, outline;
        private Image image;
        private DropdownField slotField;
        private Label textureName, regionLabel;
        private Toggle pick, emissive;
        private ColorField original, replacement, emissionColor;
        private TextField hex, assetName;
        private FloatField intensity;
        private Button undo, cancel, save, locate;

        [MenuItem("Tools/Rocket Boost/Palette Editor")]
        private static void Open()
        {
            var window = GetWindow<PaletteEditorWindow>();
            window.titleContent = new GUIContent("Palette Editor");
            window.minSize = new Vector2(365, 400);
        }

        public void CreateGUI()
        {
            var layout = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(EditorFolder + "/PaletteEditorWindow.uxml");
            rootVisualElement.Clear();
            if (layout == null)
            {
                rootVisualElement.Add(new HelpBox("Unity no pudo cargar PaletteEditorWindow.uxml.", HelpBoxMessageType.Error));
                return;
            }
            layout.CloneTree(rootVisualElement);

            status = rootVisualElement.Q<HelpBox>("status");
            controls = rootVisualElement.Q("palette-controls");
            editControls = rootVisualElement.Q("edit-controls");
            emissionControls = rootVisualElement.Q("emission-controls");
            canvas = rootVisualElement.Q("palette");
            outline = rootVisualElement.Q("outline");
            image = rootVisualElement.Q<Image>("image");
            slotField = rootVisualElement.Q<DropdownField>("slot");
            textureName = rootVisualElement.Q<Label>("texture-name");
            regionLabel = rootVisualElement.Q<Label>("region");
            pick = rootVisualElement.Q<Toggle>("pick");
            emissive = rootVisualElement.Q<Toggle>("emissive");
            original = rootVisualElement.Q<ColorField>("original");
            replacement = rootVisualElement.Q<ColorField>("replacement");
            emissionColor = rootVisualElement.Q<ColorField>("emission-color");
            hex = rootVisualElement.Q<TextField>("hex");
            assetName = rootVisualElement.Q<TextField>("asset-name");
            intensity = rootVisualElement.Q<FloatField>("intensity");
            undo = rootVisualElement.Q<Button>("undo");
            cancel = rootVisualElement.Q<Button>("cancel");
            save = rootVisualElement.Q<Button>("save");
            locate = rootVisualElement.Q<Button>("locate");

            original.showAlpha = replacement.showAlpha = emissionColor.showAlpha = false;
            original.SetEnabled(false);
            canvas.RegisterCallback<PointerDownEvent>(PickFromTexture);
            slotField.RegisterValueChangedCallback(_ =>
            {
                if (slotField.index >= 0)
                    ChooseSlot(slots[slotField.index]);
            });
            pick.RegisterValueChangedCallback(_ => SceneView.RepaintAll());
            replacement.RegisterValueChangedCallback(_ => EditRegion());
            hex.RegisterValueChangedCallback(change =>
            {
                string text = change.newValue.Trim().TrimStart('#');
                if (text.Length == 6 && ColorUtility.TryParseHtmlString("#" + text, out Color color))
                {
                    replacement.SetValueWithoutNotify(color);
                    EditRegion();
                }
                else
                {
                    hex.SetValueWithoutNotify(Hex(replacement.value));
                    SetStatus("Escribe seis dígitos hexadecimales, por ejemplo #C9894B.", HelpBoxMessageType.Warning);
                }
            });
            emissive.RegisterValueChangedCallback(_ => EditRegion());
            emissionColor.RegisterValueChangedCallback(_ => EditRegion());
            intensity.RegisterValueChangedCallback(_ => EditRegion());
            undo.clicked += UndoEdit;
            cancel.clicked += CancelEdits;
            save.clicked += SaveAndApply;
            locate.clicked += () => EditorGUIUtility.PingObject(generated);
            AddPresets(rootVisualElement.Q("presets"));
            RefreshSelection();
        }

        private void OnEnable()
        {
            SceneView.duringSceneGui += DuringSceneGui;
            EditorSceneManager.sceneSaving += OnSceneSaving;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            AssemblyReloadEvents.beforeAssemblyReload += StopPreview;
            EditorApplication.quitting += StopPreview;
            Undo.undoRedoPerformed += OnUndoRedo;
        }

        private void OnDisable()
        {
            SceneView.duringSceneGui -= DuringSceneGui;
            EditorSceneManager.sceneSaving -= OnSceneSaving;
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            AssemblyReloadEvents.beforeAssemblyReload -= StopPreview;
            EditorApplication.quitting -= StopPreview;
            Undo.undoRedoPerformed -= OnUndoRedo;
            ReleasePalette();
        }

        private void OnSelectionChange() => RefreshSelection();
        private void OnUndoRedo()
        {
            StopPreview();
            RefreshSelection();
            UpdatePreview();
        }

        private void OnSceneSaving(Scene scene, string path)
        {
            if (previewMaterial != null && active?.Renderer != null && active.Renderer.gameObject.scene == scene)
            {
                StopPreview();
                SetStatus("Vista previa detenida al guardar la escena. Puedes seguir editando o confirmar la copia.");
            }
        }

        private void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode)
                StopPreview();
            if (state == PlayModeStateChange.EnteredEditMode || state == PlayModeStateChange.EnteredPlayMode)
                RefreshSelection();
        }

        private void RefreshSelection()
        {
            if (status == null)
                return;

            slots = new List<Slot>();
            if (!EditorApplication.isPlayingOrWillChangePlaymode)
            {
                foreach (MeshRenderer renderer in SelectedRenderers())
                {
                    Material[] materials = renderer.sharedMaterials;
                    for (int i = 0; i < materials.Length; i++)
                    {
                        Material source = materials[i];
                        if (source != null && source == previewMaterial && active != null)
                            source = active.Material;
                        if (source == null || source.shader == null || source.shader.name != "Universal Render Pipeline/Lit" ||
                            !source.HasProperty("_BaseMap") || source.GetTexture("_BaseMap") is not Texture2D texture ||
                            !PaletteTexture.Supports(texture))
                            continue;

                        slots.Add(new Slot { Renderer = renderer, Index = i, Material = source, Texture = texture });
                    }
                }
            }

            Slot retained = slots.Find(s => active != null && s.Renderer == active.Renderer && s.Index == active.Index &&
                s.Material == active.Material && s.Texture == active.Texture);
            slotField.choices = slots.Select((s, i) =>
                $"{i + 1}. {s.Renderer.name} / {s.Index + 1} · {s.Material.name}").ToList();
            if (retained == null)
                LoadSlot(slots.FirstOrDefault());
            else
                active = retained;
            UpdateControls();
        }

        private static IEnumerable<MeshRenderer> SelectedRenderers()
        {
            return Selection.gameObjects
                .Where(go => go.scene.IsValid() && PrefabStageUtility.GetPrefabStage(go) == null)
                .OrderByDescending(go => go == Selection.activeGameObject)
                .SelectMany(go => go.GetComponentsInChildren<MeshRenderer>(true))
                .Where(renderer => renderer.TryGetComponent(out MeshFilter mesh) && mesh.sharedMesh != null)
                .Distinct();
        }

        private void ChooseSlot(Slot slot)
        {
            if (slot != active)
            {
                if (active != null && slot.Material == active.Material && slot.Texture == active.Texture)
                {
                    StopPreview();
                    active = slot;
                    UpdatePreview();
                }
                else if (palette?.HasEdits != true || EditorUtility.DisplayDialog("Cambiar paleta",
                    "Se descartarán los cambios pendientes de la paleta actual.", "Cambiar", "Seguir editando"))
                {
                    LoadSlot(slot);
                }
            }
            UpdateControls();
        }

        private void LoadSlot(Slot slot)
        {
            ReleasePalette();
            active = slot;
            if (slot == null)
            {
                SetStatus(EditorApplication.isPlayingOrWillChangePlaymode
                    ? "La herramienta se usa en modo Edición."
                    : "Selecciona un objeto de la escena con Mesh Renderer y una Base Map PNG en URP/Lit.");
                return;
            }

            try
            {
                palette = new PaletteTexture(slot.Texture);
                assetName.SetValueWithoutNotify(slot.Material.name + " - Paleta");
                SetStatus("Haz clic en una muestra de la textura o activa la selección de superficies en Scene.");
            }
            catch (Exception exception)
            {
                SetStatus(exception.Message, HelpBoxMessageType.Error);
            }
        }

        private void ReleasePalette()
        {
            StopPreview();
            palette?.Dispose();
            palette = null;
            region = null;
            active = null;
            pick?.SetValueWithoutNotify(false);
        }

        private void UpdateControls()
        {
            controls.style.display = palette != null ? DisplayStyle.Flex : DisplayStyle.None;
            locate.style.display = generated != null ? DisplayStyle.Flex : DisplayStyle.None;
            if (palette == null)
            {
                image.image = null;
                return;
            }

            int slotIndex = slots.IndexOf(active);
            if (slotIndex >= 0)
                slotField.SetValueWithoutNotify(slotField.choices[slotIndex]);
            textureName.text = $"{active.Texture.name} · {palette.Width} × {palette.Height}";
            textureName.tooltip = AssetDatabase.GetAssetPath(active.Texture);
            image.image = palette.BaseMap;
            float scale = 272f / Mathf.Max(palette.Width, palette.Height);
            canvas.style.width = palette.Width * scale;
            canvas.style.height = palette.Height * scale;

            editControls.SetEnabled(region != null);
            outline.style.display = region != null ? DisplayStyle.Flex : DisplayStyle.None;
            regionLabel.text = region == null ? "Elige una región." : $"{Hex(region.Original)} · {region.Pixels.Count} píxeles";
            if (region != null)
            {
                RectInt bounds = region.Bounds;
                outline.style.left = bounds.xMin * scale;
                outline.style.top = (palette.Height - bounds.yMax) * scale;
                outline.style.width = bounds.width * scale;
                outline.style.height = bounds.height * scale;
                PaletteTexture.Edit edit = palette.GetEdit(region);
                original.SetValueWithoutNotify(region.Original);
                replacement.SetValueWithoutNotify(edit.Color);
                hex.SetValueWithoutNotify(Hex(edit.Color));
                emissive.SetValueWithoutNotify(edit.Emissive);
                emissionColor.SetValueWithoutNotify(edit.Emission);
                intensity.SetValueWithoutNotify(edit.Intensity);
                emissionColor.SetEnabled(edit.Emissive);
                intensity.SetEnabled(edit.Emissive);
            }
            bool canEmit = !active.Material.IsKeywordEnabled("_EMISSION");
            emissionControls.style.display = canEmit ? DisplayStyle.Flex : DisplayStyle.None;
            undo.SetEnabled(palette.CanUndo);
            cancel.SetEnabled(palette.CanUndo);
            save.SetEnabled(palette.HasEdits && active.Renderer != null);
            int count = slots.Count(s => s.Material == active.Material);
            save.text = $"Crear y aplicar material ({count} {(count == 1 ? "ranura" : "ranuras")})";
        }

        private void AddPresets(VisualElement parent)
        {
            foreach (var (name, colors) in LevelPresets)
            {
                var row = new VisualElement();
                row.AddToClassList("button-row");
                var label = new Label(name);
                label.AddToClassList("preset-label");
                row.Add(label);
                foreach (string value in colors)
                {
                    ColorUtility.TryParseHtmlString("#" + value, out Color color);
                    var button = new Button(() =>
                    {
                        replacement.SetValueWithoutNotify(color);
                        EditRegion();
                    }) { tooltip = "#" + value };
                    button.AddToClassList("preset");
                    button.style.backgroundColor = color;
                    row.Add(button);
                }
                parent.Add(row);
            }
        }

        private void PickFromTexture(PointerDownEvent evt)
        {
            if (evt.button != 0 || palette == null)
                return;
            int x = Mathf.FloorToInt(evt.localPosition.x / canvas.layout.width * palette.Width);
            int y = palette.Height - 1 - Mathf.FloorToInt(evt.localPosition.y / canvas.layout.height * palette.Height);
            region = palette.AtPixel(x, y);
            UpdateControls();
        }

        private void DuringSceneGui(SceneView sceneView)
        {
            if (pick?.value != true || palette == null || EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            Event evt = Event.current;
            if (evt.type == EventType.KeyDown && evt.keyCode == KeyCode.Escape)
            {
                pick.value = false;
                evt.Use();
            }
            else if (evt.type == EventType.Layout && !evt.alt)
            {
                HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));
            }
            else if (evt.type == EventType.MouseDown && evt.button == 0 && !evt.alt)
            {
                GameObject hit = HandleUtility.PickGameObject(evt.mousePosition, false);
                if (hit != null && hit.TryGetComponent(out MeshRenderer renderer) &&
                    PaletteSurface.TryPick(renderer, HandleUtility.GUIPointToWorldRay(evt.mousePosition), out int index, out Vector2 uv))
                {
                    Slot slot = slots.Find(s => s.Renderer == renderer && s.Index == index);
                    if (slot != null)
                    {
                        ChooseSlot(slot);
                        if (active == slot && palette != null)
                        {
                            Vector2 sampled = Vector2.Scale(uv, slot.Material.GetTextureScale("_BaseMap")) +
                                slot.Material.GetTextureOffset("_BaseMap");
                            region = palette.AtUV(sampled);
                            UpdateControls();
                            SetStatus($"UV0 {uv.x:F3}, {uv.y:F3} · {renderer.name}");
                        }
                        evt.Use();
                        return;
                    }
                }

                SetStatus("Haz clic en una superficie visible de los objetos seleccionados con una paleta compatible.");
                evt.Use();
            }
        }

        private void EditRegion()
        {
            if (region == null)
                return;

            Color32 color = replacement.value;
            color.a = region.Original.a;
            float value = float.IsNaN(intensity.value) ? 1f : Mathf.Clamp(intensity.value, 0f, 128f);
            palette.SetEdit(region, new PaletteTexture.Edit(color, emissive.value, emissionColor.value, value));
            UpdateControls();
            UpdatePreview();
        }

        private void UndoEdit()
        {
            region = palette.Undo() ?? region;
            UpdateControls();
            UpdatePreview();
        }

        private void CancelEdits()
        {
            StopPreview();
            palette.Reset();
            UpdateControls();
            SetStatus("Vista previa cancelada.");
        }

        private void UpdatePreview()
        {
            if (palette?.HasEdits != true || active?.Renderer == null || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                StopPreview();
                return;
            }

            if (AnimationMode.InAnimationMode() && (previewDriver == null || !AnimationMode.InAnimationMode(previewDriver)))
            {
                SetStatus("Detén la vista previa de Animation para ver la paleta en escena.", HelpBoxMessageType.Warning);
                return;
            }

            try
            {
                if (previewMaterial == null)
                    StartPreview();

                previewMaterial.CopyPropertiesFromMaterial(active.Material);
                palette.Preview(previewMaterial);
                UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
                SetStatus("Vista previa activa en el modelo. Confirma para crear la copia.");
            }
            catch (Exception exception)
            {
                StopPreview();
                SetStatus(exception.Message, HelpBoxMessageType.Error);
            }
        }

        private void StartPreview()
        {
            MeshRenderer renderer = active.Renderer;
            Material[] materials = renderer.sharedMaterials;
            if (active.Index >= materials.Length || materials[active.Index] != active.Material)
                throw new InvalidOperationException("La ranura de material cambió. Vuelve a seleccionar el modelo.");

            var path = $"m_Materials.Array.data[{active.Index}]";
            using var serialized = new SerializedObject(renderer);
            SerializedProperty slot = serialized.FindProperty(path);
            var binding = EditorCurveBinding.PPtrCurve("", typeof(MeshRenderer), path);
            previewMaterial = new Material(active.Material) { hideFlags = HideFlags.HideAndDontSave };
            previewDriver = CreateInstance<AnimationModeDriver>();
            previewDriver.hideFlags = HideFlags.HideAndDontSave;
            AnimationMode.StartAnimationMode(previewDriver);
            AnimationMode.BeginSampling();
            try
            {
                // Register the original reference so Unity can restore the scene and prefab override.
                AnimationMode.AddPropertyModification(binding, new PropertyModification
                {
                    target = renderer,
                    propertyPath = path,
                    objectReference = active.Material
                }, slot.prefabOverride);
                materials[active.Index] = previewMaterial;
                renderer.sharedMaterials = materials;
            }
            finally
            {
                AnimationMode.EndSampling();
            }
        }

        private void StopPreview()
        {
            if (previewMaterial == null)
                return;

            if (previewDriver != null && AnimationMode.InAnimationMode(previewDriver))
                AnimationMode.StopAnimationMode(previewDriver);

            if (active?.Renderer != null)
            {
                Material[] materials = active.Renderer.sharedMaterials;
                if (active.Index < materials.Length && materials[active.Index] == previewMaterial)
                {
                    materials[active.Index] = active.Material;
                    active.Renderer.sharedMaterials = materials;
                }
            }

            DestroyImmediate(previewMaterial);
            DestroyImmediate(previewDriver);
            previewMaterial = null;
            previewDriver = null;
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        }

        private void SaveAndApply()
        {
            string name = assetName.value.Trim().TrimEnd('.');
            if (name.Length == 0 || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                SetStatus("Escribe un nombre válido para el material.", HelpBoxMessageType.Warning);
                return;
            }

            StopPreview();
            Material source = active.Material;
            var targets = SelectedRenderers().Where(r => r.sharedMaterials.Contains(source)).ToArray();
            if (targets.Length == 0 || !targets.Contains(active.Renderer) ||
                active.Index >= active.Renderer.sharedMaterials.Length ||
                active.Renderer.sharedMaterials[active.Index] != source)
            {
                RefreshSelection();
                SetStatus("La selección o el material cambió. Vuelve a elegir la ranura.", HelpBoxMessageType.Warning);
                return;
            }

            try
            {
                if (!AssetDatabase.IsValidFolder(MaterialOutput))
                    AssetDatabase.CreateFolder(MaterialFolder, "Palettes");
                if (!AssetDatabase.IsValidFolder(TextureFolder))
                    AssetDatabase.CreateFolder("Assets/_Game", "Textures");
                if (!AssetDatabase.IsValidFolder(TextureOutput))
                    AssetDatabase.CreateFolder(TextureFolder, "Palettes");
                generated = palette.Save(source, MaterialOutput, TextureOutput, name);
                ApplyMaterial(targets, source, generated);
                RefreshSelection();
                SetStatus($"Material creado y aplicado en {targets.Length} Mesh Renderer. Puedes reutilizarlo desde Project.");
            }
            catch (Exception exception)
            {
                SetStatus(exception.Message, HelpBoxMessageType.Error);
            }
        }

        private static void ApplyMaterial(MeshRenderer[] targets, Material source, Material material)
        {
            Undo.RecordObjects(targets, UndoLabel);
            foreach (MeshRenderer renderer in targets)
            {
                Material[] materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    if (materials[i] == source)
                        materials[i] = material;
                }
                renderer.sharedMaterials = materials;
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            }
        }

        private void SetStatus(string text, HelpBoxMessageType type = HelpBoxMessageType.Info)
        {
            if (status == null)
                return;
            status.text = text;
            status.messageType = type;
        }

        private static string Hex(Color color) => "#" + ColorUtility.ToHtmlStringRGB(color);
    }
}
