# Registro de recursos externos

## Alien Ships Pack

- Publicado por Autarca.
- Los tres drones reutilizan la malla `Meshes/AlienFighter.fbx` de la versión 1.0 del paquete. `Assets/_Game/Prefabs/Enemies/GreenDrone.prefab` deriva de `AlienFighterGreen.prefab`, utiliza su material verde y aporta la IA, la vida y el collider de contacto.
- `BlueDrone.prefab` y `RedDrone.prefab` son variantes de `GreenDrone.prefab`. Usan materiales propios en `Assets/_Game/Materials/Gameplay` con las texturas originales de `AlienFighterWhite.mat` (tinte azul) y `AlienFighter.mat` (tinte rojo), respectivamente. Extraction Point también utiliza modelos y materiales AlienFighter y AlienDestroyer en su decoración.
- Fuente y licencia en la [ficha de Alien Ships Pack](https://assetstore.unity.com/packages/3d/vehicles/space/alien-ships-pack-131137) y [EULA estándar de Unity Asset Store](https://unity.com/legal/as-terms).

## Skybox Sampler

- The_KnightShift, `Assets/TheKnightShift/SkyboxSampler`. La campaña referencia `StylizedSky_02_GoldenHour.mat`, `StylizedSky_08_Thunderstorm.mat` y `Space_01_TealMagentaNebula.mat` con sus seis caras por material. El aviso del paquete local identifica la EULA de Unity Asset Store. [Licencia local](../Assets/TheKnightShift/SkyboxSampler/LICENSE.txt) · [EULA](https://unity.com/legal/as-terms)
- Para Autarca y Skybox Sampler, distinguir la distribución de los recursos incorporados al juego de la entrega de los originales en el repositorio. Antes de compartir los archivos fuente, revisar el permiso aplicable o preparar instrucciones de obtención para el destinatario. [FAQ de Unity Asset Store](https://assetstore.unity.com/browse/eula-faq)

## Modelos de clase reutilizados en la campaña

- Las escenas reutilizan la EX-01, módulos de aterrizaje y roca del directorio local `Assets/Sci-Fi-Assets`. La procedencia exacta, la autoría y el permiso de redistribución de estos archivos siguen pendientes de confirmar con la documentación original del material de clase.
- `EX01_Amber.mat` y `EX01_Viewport.mat` son materiales URP propios en `Assets/_Game/Materials/Gameplay`. Las tres escenas los asignan a los huecos de material de `Fighter_02_Thruster` y `Fighter_04_Detail_1_Blue`, respectivamente. Industrial Sector completa la ranura del segundo submesh de `Fighter_04_Detail_2_Red` en su instancia de fondo con `Colour_Palette_Sci Fi.mat`, el material de la primera ranura.
- Las cinco variantes en `Assets/_Game/Materials/Palettes` y sus texturas en `Assets/_Game/Textures/Palettes` se generaron a partir de las paletas de los modelos de clase. Su distribución requiere verificar el permiso de los recursos de origen. Las superficies de nivel se agrupan en `Assets/_Game/Materials/Environment` y los materiales de partículas en `Assets/_Game/Materials/Particles`.

## HUD de recursos y recogibles

- El HUD utiliza Liberation Sans SDF, incluido en los recursos esenciales de TextMeshPro del paquete uGUI 2.6.0. La fuente conserva los avisos de Google y Red Hat bajo la [SIL Open Font License 1.1](../Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt).
- El prefab base, sus cuatro variantes y los indicadores provisionales del HUD son recursos propios construidos en Unity con primitivas 3D y formas de uGUI.
- La baliza de checkpoint es un recurso propio construido con primitivas y materiales URP. Su plataforma, mástil y bandera están en `Assets/_Game/Prefabs/Environment/Checkpoint.prefab`.
- `Prefabs/PowerUps/PickupShield.prefab`, `VFX/ShieldRing.prefab` y `Prefabs/Environment/SecurityDoor.prefab`, bajo `Assets/_Game`, son recursos originales de Rocket Boost: Escape Protocol. Se crearon con primitivas incorporadas de Unity y materiales URP propios. Los iconos de Tabler figuran como propuesta en la investigación de assets y la campaña utiliza formas propias.

## Música y efectos

Las dos pistas y los siete efectos nuevos están en `Assets/_Game/Audio/Music` y `Assets/_Game/Audio/SFX`, respectivamente, bajo [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/).

| Uso | Archivos | Autor y fuente |
|---|---|---|
| Disparo, daño, escudo y puerta | `laserSmall_000.ogg`, `impactMetal_000.ogg`, `forceField_000.ogg`, `doorOpen_000.ogg` | Kenney, [Sci-fi Sounds](https://kenney.nl/assets/sci-fi-sounds) |
| Recogida, checkpoint e interfaz | `glass_001.ogg`, `confirmation_001.ogg`, `click_001.ogg` | Kenney, [Interface Sounds](https://kenney.nl/assets/interface-sounds) |
| Música de menú | `ObservingTheStar.ogg` | yd, [Another space background track](https://opengameart.org/content/another-space-background-track) |
| Música común de partida | `space_dungeon_bpm100.ogg` | MintoDog, [Space Dungeon](https://opengameart.org/content/space-dungeon) |

La propulsión, la explosión de la nave y el aterrizaje usan los OGG de clase `SFX - Main engine thrust.ogg`, `SFX - Death Explosion.ogg` y `SFX - Success.ogg` en `Assets/_Game/Audio/SFX`. Su autoría y licencia requieren la documentación original del proyecto de clase antes de redistribuirlos.

## Dependencias de ejecución

- DOTween (Daniele Giardini / Demigiant) se usa para la animación de recogibles y sus archivos permanecen en `Assets/Plugins/Demigiant/DOTween`. El proveedor identifica la versión estándar con su licencia artística y pide conservar el aviso de copyright y el `readme.txt` original cuando se redistribuya el complemento. [Aviso del paquete](../Assets/Plugins/Demigiant/DOTween/readme.txt) · [Licencias de DOTween](https://dotween.demigiant.com/license.php)

