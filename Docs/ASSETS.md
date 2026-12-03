# Registro de recursos externos

## Alien Ships Pack

- Publicado por Autarca.
- Los tres drones reutilizan la malla `Meshes/AlienFighter.fbx` de la versión 1.0 del paquete. `Assets/_Game/Prefabs/GreenDrone.prefab` deriva de `AlienFighterGreen.prefab`, utiliza su material verde y aporta la IA, la vida y el collider de contacto.
- `BlueDrone.prefab` y `RedDrone.prefab` son variantes de `GreenDrone.prefab`. Usan materiales propios en `Assets/_Game/Materials/` con las texturas originales de `AlienFighterWhite.mat` (tinte azul) y `AlienFighter.mat` (tinte rojo), respectivamente. Las variantes comparten la escala, el pivote visual y el collider del dron verde.
- Fuente y licencia en la [ficha de Alien Ships Pack](https://assetstore.unity.com/packages/3d/vehicles/space/alien-ships-pack-131137) y [EULA estándar de Unity Asset Store](https://unity.com/legal/as-terms).

## Modelos de clase reutilizados en la campaña

- Las escenas reutilizan la EX-01, módulos de aterrizaje y roca del directorio local `Assets/Sci-Fi-Assets`. La procedencia exacta, la autoría y el permiso de redistribución de estos archivos siguen pendientes de confirmar con la documentación original del material de clase.
- `EX01_Amber.mat` y `EX01_Viewport.mat` son materiales URP propios en `Assets/_Game/Materials/Campaign`. Las tres escenas los asignan a los huecos de material de `Fighter_02_Thruster` y `Fighter_04_Detail_1_Blue`, respectivamente. Los modelos originales conservan su configuración.

## HUD de recursos y recogibles

- El HUD utiliza Liberation Sans SDF, incluido en los recursos esenciales de TextMeshPro del paquete uGUI 2.6.0. La fuente conserva los avisos de Google y Red Hat bajo la [SIL Open Font License 1.1](../Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt).
- El prefab base, sus cuatro variantes y los indicadores provisionales del HUD son recursos propios construidos en Unity con primitivas 3D y formas de uGUI.
- La baliza de checkpoint es un recurso propio construido con primitivas y materiales URP. Su plataforma, mástil y bandera están en `Assets/_Game/Prefabs/Checkpoint.prefab`.
- `PickupShield.prefab`, `ShieldRing.prefab` y `SecurityDoor.prefab` son recursos originales de Rocket Boost: Escape Protocol. Se crearon con primitivas incorporadas de Unity y materiales URP propios, en `Assets/_Game/Prefabs` y `Assets/_Game/Materials`.

## Música y efectos

Los nueve OGG nuevos del juego están en `Assets/_Game/Audio` bajo [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/).

| Uso | Archivos | Autor y fuente |
|---|---|---|
| Disparo, daño, escudo y puerta | `laserSmall_000.ogg`, `impactMetal_000.ogg`, `forceField_000.ogg`, `doorOpen_000.ogg` | Kenney, [Sci-fi Sounds](https://kenney.nl/assets/sci-fi-sounds) |
| Recogida, checkpoint e interfaz | `glass_001.ogg`, `confirmation_001.ogg`, `click_001.ogg` | Kenney, [Interface Sounds](https://kenney.nl/assets/interface-sounds) |
| Música de menú | `ObservingTheStar.ogg` | yd, [Another space background track](https://opengameart.org/content/another-space-background-track) |
| Música común de partida | `space_dungeon_bpm100.ogg` | MintoDog, [Space Dungeon](https://opengameart.org/content/space-dungeon) |

La propulsión, la explosión de la nave y el aterrizaje siguen usando los tres OGG de clase existentes en `Assets/Audio`. Su autoría y licencia requieren la documentación original del proyecto de clase antes de redistribuirlos.

