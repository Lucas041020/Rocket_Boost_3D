# Auditoría técnica de Rocket Boost: Escape Protocol

**Fecha de entrega** · Jueves 3 de diciembre de 2026 a las 08:00\
**Punto de partida** · `824d1e1` (`HotFixes`)

## Diagnóstico antes de mover los recursos

- `git status --short --untracked-files=all` estaba vacío y `git fsck --connectivity-only --no-dangling` terminó sin diagnósticos. La copia local adicional `Builds/TechnicalAudit-20261203/Recovery-824d1e1.zip` contiene 859 archivos del proyecto, incluidos los `.meta`, y fue verificada archivo a archivo mediante SHA-256. Para comparar o recuperar, extraerla en una carpeta nueva.
- Unity 6000.6.3f1, URP 17.6.0, Cinemachine 6.6.0, Input System 1.20.0, uGUI 2.6.0 y Pipeline 1.0.1. El Editor estaba detenido, con la compilación al día y 0 errores y 0 advertencias en consola. Project Auditor quedó `unavailable` porque el Editor carece de módulos de análisis. El inventario propio se ejecutó vía Pipeline sin instalar paquetes.
- El inventario encontró 373 assets bajo `Assets` y 231 dependencias de las cuatro escenas de campaña. Se registraron también los caminos de carga por `Resources`, Input System y ajustes de renderizado. Se escanearon las escenas de campaña, SampleScene, los prefabs propios y los prefabs usados por la build. No se encontraron scripts ni referencias serializadas rotas en ese alcance. El escaneo señaló una ranura de material vacía en un renderizador del fondo de Industrial Sector y tres ranuras vacías en la nave de SampleScene.
- Los tres jugadores tenían `Rigidbody` con interpolación `Interpolate` y restricciones en el plano XY. Los límites de geometría detectados necesitan una prueba de salida en juego para distinguir contención física de recuperación automática.
- Las cuatro oleadas ya apuntaban a Green Drone (3), Blue Drone (4) y Red Drone (3 + 4). Los créditos del menú solo identificaban el paquete de Autarca y la fuente tipográfica. La autoría del juego y la procedencia de los recursos de clase figuraban como pendientes.
- La lista de build global ya contenía MainMenu y los tres niveles, en orden. El perfil Windows conservaba Development y Script Debugging desactivados. La configuración era `DefaultCompany` / `Rocket_Boost_3D` 0.1.0, modo inicial `FullScreenWindow`, resolución declarada 1024 × 768 y ningún icono personalizado de escritorio asignado. El controlador de pantalla calcula la resolución efectiva en ejecución.

## Inventario y reorganización

El inventario completo está en `Builds/TechnicalAudit-20261203/{before,after}-assets.tsv`. Incluye ruta, GUID, tipo importado, tamaño en bytes, dependencias directas y uso por campaña, SampleScene o raíces de ejecución. El inventario físico y grafo permiten distinguir una malla importada (`GameObject`) de un prefab por su extensión. En todo `Assets` se registraron 48 scripts C#, 67 materiales, 100 texturas, 12 clips de audio, un mixer, 7 escenas y 4 `EnemyData`.

| Ruta bajo `Assets/_Game` | Contenido |
|---|---|
| `Audio/{Music,SFX,Mixers}` | Dos pistas, diez efectos (tres de clase) y un AudioMixer |
| `Scripts/{Core,Player,Enemies,Combat,Obstacles,PowerUps,Progression,Audio,UI}` | Los 33 scripts del juego, incluidos los 12 scripts de `Assets/Scripts` |
| `Prefabs/{Enemies,PowerUps,Environment,UI}` y `VFX` | Tres drones, cinco recogibles, checkpoint, puerta, cinco prefabs de UI y `ShieldRing` |
| `Materials/{Environment,Gameplay,Particles,Palettes}` y `Textures/Palettes` | Superficies, recursos de juego, partículas, cinco paletas de material y seis mapas derivados |
| `Scenes` y `Scenes/Tests` | MainMenu, los tres sectores y SampleScene en la subcarpeta de pruebas |
| `ScriptableObjects`, `Settings` y `Editor` | Cuatro datos de enemigo, perfiles de render y build, Input Actions y herramienta de paletas |
| `Resources/Audio` | `GameAudio.prefab`, cargado por `Resources.Load("Audio/GameAudio")` |

`AssetDatabase.MoveAsset` movió 116 archivos en 91 operaciones, cinco de ellas sobre carpetas enteras. El listado exacto por archivo, destino, GUID y verificación de `.meta` está en `Builds/TechnicalAudit-20261203/moved-files.tsv`. El control con el inventario inicial encontró los 373 GUID y conservó todos los `.meta` originales. Se conservaron los límites `Editor` y `Resources` y no se introdujeron `asmdef`. La herramienta de paletas ahora guarda el `.mat` en `Materials/Palettes` y sus texturas en `Textures/Palettes`; mantiene el vínculo por GUID. Las rutas de `GameScenes` y la configuración de guardado permanecieron vigentes. Los directorios heredados que quedaron vacíos conservan sus `.meta` para una limpieza autorizada posterior.

La comparación SHA-256 detectó cambios de contenido en los dos scripts del editor de paletas, `MainMenu.unity` e `IndustrialSector.unity`. Research Outpost, Extraction Point y SampleScene conservaron su contenido byte por byte. La única arista nueva en el grafo directo fue la asignación del material ya presente en los recursos de Industrial Sector. Se conservaron los proveedores, los imports, la iluminación, los skyboxes, la geometría, los efectos y las demás asignaciones. Los assets de URP declarados en `ProjectSettings/GraphicsSettings.asset` y `QualitySettings.asset`, y el perfil Windows, se conservaron aunque algunos no aparezcan como referencia directa de una escena.

### Correcciones

- Industrial Sector · `Fighter_04_Detail_2_Red`, en `BackGround_Near`, tenía vacía la segunda ranura en el original. El segundo submesh contiene 12 triángulos. La instancia de escena reutiliza `Colour_Palette_Sci Fi.mat`, ya asignado a la primera ranura, mediante un override local. El FBX y el material del proveedor se conservaron.
- MainMenu · se añadieron los créditos verificables de Skybox Sampler, Kenney, yd y MintoDog. Se conserva el aviso sobre los recursos de clase y sigue pendiente el nombre de autoría del videojuego.

## Candidatos a limpieza

El cálculo corresponde al tamaño de los archivos fuente, excluidos los `.meta`. Ninguna fila supone autorización de borrado. Los scripts que aparecen en el grafo sin consumidores pueden estar enlazados por código compilado. Los materiales artísticos sin uso actual pueden seguir sirviendo en el Editor y requieren revisión del autor.

| Ruta bajo `Assets` | Bytes | Motivo y condición |
|---|---:|---|
| `_Game/Materials/Environment/Extraction_Armor.mat`, `Extraction_Guide.mat`, `Extraction_Hazard.mat`, `Industrial_Guide.mat`, `Industrial_Hazard.mat`, `Industrial_Machinery.mat`, `Industrial_Structure.mat`, `Outpost_Hazard.mat`, `Outpost_Rock.mat` | 35.657 | No tienen consumidores detectados en el grafo de escenas, materiales, prefabs ni `Resources`. Confirmar que no se guardan como paletas de trabajo. |
| `_Game/Materials/Particles/M_AmbientEnergy.mat` | 4.615 | Sin consumidor directo ni indirecto detectado. El efecto de polvo usa un material distinto. |
| `_Game/ScriptableObjects/GrayDron.asset` | 563 | Sin consumidor detectado. El objeto `GrayDronePool` de las escenas no necesita este dato para instanciar su prefab de arte. |
| `_Game/Textures/Palettes/Colour_Palette_Sci Fi - Fuse_Red_BaseMap.png` y `… - Spike_BaseMap.png` | 7.993 | Único grupo con contenido y ajustes de importación idénticos. Ambas están referenciadas. Solo se recuperaría el tamaño de una tras migrar las referencias y validar los materiales que las usan. |
| `Resources/PerformanceTestRunInfo.json` y `Resources/PerformanceTestRunSettings.json` | 3.202 | Archivos de ejecución de Unity Performance Testing, identificados por su código en `Runtime/Utils.cs`; por su ubicación pueden entrar en la build. Revisar la regeneración durante tests antes de retirarlos de Git. |
| `Readme.asset` y `TutorialInfo/` | 46.830 | Documentación, imágenes y scripts de bienvenida de la plantilla del Editor. Evaluar como conjunto. |

**Estimación total · 98.860 bytes de fuentes (96,54 KiB).** Los recursos propios suman 48.828 bytes, contando una copia de la textura duplicada. El ahorro efectivo en la build puede ser menor. Paquetes de terceros, recursos de SampleScene, ajustes URP activos y sonidos cargados por `Resources` se excluyen de la lista de borrado. `.gitignore` ya cubre Library, Temp, Logs, UserSettings, Builds y Recordings. `git ls-files -ci --exclude-standard` no devolvió archivos ignorados que siguieran versionados.

## Validación posterior y requisitos académicos

| Requisito del GDD | Comprobación realizada |
|---|---|
| Nave y recursos | Entradas de Input System para propulsión, giro, disparo, recarga y pausa. Se recogieron salud, combustible y munición por colisión con sus triggers y se comprobaron el HUD y los 25 puntos por recogida. La recarga transfirió munición de la reserva. |
| Oleadas, escudo y puertas | Las cuatro arenas generaron 3 verdes, 4 azules y 3 + 4 rojos. Se comprobó la persecución y el giro, el reinicio a 30 HP, la devolución al pool y la reutilización de tres instancias entre las dos oleadas rojas. Las tres puertas se abrieron tras sus oleadas y liberaron sus colliders. La prueba de puntuación aplicó 10 HP por impacto a través de `TakeProjectileDamage` y comprobó 100 puntos por baja. El escudo se recogió físicamente, bloqueó un impacto y expiró. |
| Progreso, derrota y victoria | Se verificaron la selección inicial bloqueada, el avance de los niveles tras aterrizajes físicos y la victoria final con 3.000 puntos. La muerte en Extraction Point recargó el checkpoint, aplicó −100 puntos y restauró la primera puerta abierta y la segunda pendiente. **Continuar** desde el menú volvió al mismo checkpoint. |
| Menús, presentación y sonido | Se verificaron historia, pausa, reanudación, créditos y las preferencias de ventana/pantalla completa. Los tres deslizadores del AudioMixer aplicaron silencio y ganancia a los parámetros correspondientes. Se comprobó la reproducción de música de menú. Se inspeccionaron las capturas de las cuatro arenas a 1920 × 1080 y los créditos sin desbordamiento de texto. |
| Niveles, obstáculos, luces y recursos propios | Las escenas conservan los obstáculos, las cámaras laterales, los efectos y la decoración manual. El grafo incluye los prefabs propios de recogibles, checkpoint y puerta. No se dispone de una rúbrica adicional que confirme cuántas evidencias de autoría exige el profesor. |
| Build PC y entrega externa | Codex comprobó el arranque de la candidata Release fuera del Editor. La validación manual comunicada por el usuario y el estado de publicación se detallan en el cierre. |

La campaña en Play Mode se probó con reposicionamiento asistido para llegar a arenas, recogibles y metas, además de entradas simuladas de teclado y ratón y aterrizajes por colisión. Se respaldaron y restauraron las claves de prueba de `PlayerPrefs`. Se compararon su existencia y valores y el Editor volvió a Edit Mode. Los inventarios, el informe de build y las capturas están en `Builds/TechnicalAudit-20261203`.

### Colisiones, límites y rendimiento

- Los tres `Rigidbody` del jugador usan interpolación. Research Outpost usa `ContinuousDynamic` e Industrial Sector y Extraction Point usan `Discrete`. Los aterrizajes y los bloqueadores probados funcionaron con sus ajustes actuales. La sonda vertical encontró un collider por encima en los 60 puntos muestreados del plano de juego, 19, 20 y 21 por sector.
- **Recuperación fuera del mapa ausente.** En los tres sectores se colocó la nave fuera del ancho y por debajo del suelo, con gravedad. Siguió cayendo hasta Y ≈ −50, −43 y −39, respectivamente, después de 3,2 s de prueba, con 100 HP y la partida todavía activa. La prueba confirma qué ocurre tras quedar fuera. El muestreo no demuestra que haya una ruta accesible desde todos los puntos del recorrido. Queda disponible el reinicio manual por el menú de pausa.
- PC usa `PC_RPAsset` con sombras principales de 2048 y distancia 50. Los tres escenarios usan una luz direccional de tiempo real con sombras suaves y el volumen compartido con Tonemapping, Bloom, Vignette y Depth of Field. El inventario contabilizó 287/281/183 renderizadores activos, 278/276/178 con emisión de sombras, unas 187.000/91.000/175.000 caras trianguladas en mallas activas y 6/5/5 sistemas de partículas para Research, Industrial y Extraction, respectivamente. Son totales de escena y el frustum y el batching reducen el trabajo por imagen.
- Las muestras del Editor a 1920 × 1080 indicaron 83,82 / 81,16 / 155,66 MiB de memoria de texturas de Unity. El contador de draw calls devolvió cero en el Editor no enfocado, por lo que la muestra sirve para comparar la memoria y no para certificar FPS o tiempo de GPU. Los archivos `sharedassets1.assets.resS` y `sharedassets3.assets.resS` son los mayores contenedores de escenas de la candidata, con 42.160.256 y 83.233.568 bytes. Extraction Point merece la primera pasada de perfilado en el equipo de destino. Se mantuvo la calidad visual.

## Candidata Windows

- Ejecutable · `Builds/ReleaseCandidate-20261203/Rocket_Boost_3D.exe`. Unity CLI generó `StandaloneWindows64` en 75,66 s. El `BuildReport` confirma `Development` y `AllowDebugging` desactivados y cuatro archivos de escena. El orden validado es MainMenu, ResearchOutpost, IndustrialSector y ExtractionPoint. SampleScene queda en el Editor.
- Unity informó **253.225.045 bytes** y la carpeta de la candidata preparada ocupa **253.000.913 bytes (241,28 MiB)**. La carpeta de símbolos `BackUpThisFolder_ButDontShipItWithYourGame` se conservó fuera de la candidata, en `Builds/TechnicalAudit-20261203`. `ThirdPartyNotices` acompaña al ejecutable con los avisos locales de tipografía, DOTween y Skybox Sampler.
- El ejecutable abrió una ventana sin bordes de 1920 × 1080 en una pantalla de la misma resolución, inicializó Direct3D 11 y cerró con código 0. Las claves de guardado y opciones del usuario conservaron sus valores. Se comprobaron nombre interno `Rocket_Boost_3D`, compañía `DefaultCompany`, versión configurada 0.1.0 y ausencia de un icono de escritorio personalizado. El sistema no entregó una captura fiable de los píxeles del ejecutable. Las capturas visuales de los niveles y los créditos son de la cámara de juego en el Editor.
- Los archivos `windows-build-report.txt` y `windows-smoke.log` contienen el informe y el arranque en `Builds/TechnicalAudit-20261203`. La build registró **0 errores y 4 advertencias**. El mensaje de Panini Projection se emitió como log de ejecución. El código de URP 17.6 registra y omite ese pase de forma independiente cuando falta su shader y el perfil de campaña carece de Panini Projection.

```text
Pre-baked collision is disabled on 1 mesh(es) referenced by Mesh Collider components in this build. In future versions of Unity, the build process will no longer automatically pre-bake collision for these meshes; enable pre-baked collision in the Mesh import settings. Use Project Auditor (Window > Analysis > Project Auditor > Game Objects) to find and fix similar issues across the project. Affected meshes:
 - 'AlienDestroyer' (triangle collision is disabled)
Shader 'Hidden/Core/DebugOccluder': All SubShaders were stripped because their RenderPipeline tags do not match any active render pipeline asset configured for this build target. This shader will not render. Configure the matching RenderPipelineAsset in QualitySettings/GraphicsSettings, or remove this shader from the build.
Shader 'Hidden/Core/DebugOcclusionTest': All SubShaders were stripped because their RenderPipeline tags do not match any active render pipeline asset configured for this build target. This shader will not render. Configure the matching RenderPipelineAsset in QualitySettings/GraphicsSettings, or remove this shader from the build.
Shader warning in 'TextMeshPro/Mobile/Distance Field': #pragma enable_d3d11_debug_symbols has been deprecated, instead please use #pragma enable_debug_symbols at line 84
Shader 'Hidden/Universal Render Pipeline/PaniniProjection' is not supported or has been stripped from the build (in 'PaniniProjectionPostProcessPass'). PostProcessing render passes will not execute.
```

## Cierre de la entrega

- **Validación manual del usuario.** El usuario comunicó que completó la campaña hasta la victoria con la build Windows Release de `Builds/ReleaseCandidate-20261203`. Confirmó el cierre de los P0 de aceptación y distribución y aceptó entregar con los P1 y P2 documentados. Su comunicación cubre el recorrido de campaña y el cierre de P0. El registro de créditos y licencias conserva las fuentes y avisos que pudieron documentarse. [Registro de recursos](ASSETS.md)
- **Verificación de Codex.** En la auditoría previa se hicieron las pruebas asistidas de Play Mode y la prueba de arranque Windows descritas arriba. En este cierre se reutilizó esa Release. Se comprobó el SHA-256 del ejecutable contra el de la auditoría y se verificó el ZIP mediante CRC y comparación SHA-256 de cada miembro con su archivo de origen.
- **Artefacto de entrega.** `Builds/RocketBoost_EscapeProtocol_Windows.zip` contiene 212 archivos con el ejecutable, sus datos, las dependencias de ejecución y los avisos de terceros. Ocupa 84.378.661 bytes (80,47 MiB). Su SHA-256 es `23235138d0a3f6efdedd010e85d12034b157f7875941c15c42f4e9c7813ff73d`.
- **Repositorio.** Los 116 destinos del inventario de movimientos conservan sus `.meta` y GUID. El índice aún no contiene los movimientos ni la documentación de cierre. La comprobación del árbol candidato no detectó assets sin `.meta`, metadatos huérfanos, archivos grandes ni credenciales por los patrones revisados. Los dos JSON de Unity Performance Testing y sus `.meta` ya aparecían retirados en el árbol recibido para el cierre. Los archivos de build, recuperación y pruebas quedan en `Builds`, excluido por `.gitignore`.

## Pendientes aceptados

| Prioridad | Pendiente |
|---|---|
| P1 | Evaluar recuperación de la nave si logra quedar fuera del escenario. Repetir la verificación de colisión cerca de los extremos y durante trayectorias rápidas en Industrial Sector y Extraction Point. Verificar los MeshCollider de AlienDestroyer en Extraction Point al probar la build. |
| P1 · Entrega académica | Completar el nombre de autoría y los enlaces de Itch.io y Canva del [README](../README.md). Publicar el ZIP y confirmar el acceso del profesor al repositorio y las evidencias que correspondan. |
| P2 | Icono de escritorio y símbolos definitivos del HUD, tres materiales vacíos de la nave en SampleScene, limpieza de candidatos autorizados y perfilado de FPS/tiempo de GPU en Windows. Los mensajes de stripping y la directiva de TMP se pueden revisar con una futura actualización autorizada. |
