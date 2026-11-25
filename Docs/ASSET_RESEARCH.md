# Rocket Boost: Escape Protocol · Selección de assets

**Entrega** · Lunes 30 de noviembre de 2026  
**Plataforma y motor** · Windows, Unity 6000.6.3f1 y URP  
**Fuentes consultadas el 25 de noviembre de 2026** · `GAME_DESIGN.md` v1.0, especialmente §§ 4–5 y 7–12, inventario facilitado y fichas enlazadas.

## Resumen ejecutivo

Reutilizar las naves, los módulos de escenario y los efectos de clase. Las incorporaciones propuestas se limitan a **seis iconos PNG, siete clips OGG y dos pistas musicales**. Crear en Unity **tres prefabs propios** —un power-up modular, una baliza y una puerta— y resolver el proyectil y el escudo activo con geometría simple. La primera pasada debe cubrir el HUD, las señales visuales de los interactivos, los sonidos de disparo, recogida y puerta, y una pista común para los tres niveles.

Tuve acceso al GDD y al inventario facilitado. El repositorio del juego, las escenas y los archivos de los recursos existentes no estaban disponibles. Las fichas públicas respaldan los formatos y licencias indicados. La escucha comparativa, la inspección de los archivos y las pruebas en Unity y Windows quedan pendientes de la integración. Esta investigación se hizo sin descargar ni instalar assets y sin editar el proyecto.

## Recursos existentes reutilizables

| Recurso | Aplicación | Comprobación en el proyecto |
|---|---|---|
| `Sci-Fi-Assets` | Conservar la nave actual si ya está enlazada al controlador y usar la silueta existente para la EX-01 en amarillo o naranja. Reutilizar edificios, rocas, cajas y módulos para fondos, superficies de aterrizaje, marcos y obstáculos. | Identificar paquete, autor, formato, versión y licencia a partir de su documentación original. El nombre de carpeta es insuficiente para identificar el proveedor o autorizar la redistribución. |
| Drones y `Autarca/AlienShipsPack` | Conservar primero el dron funcional del proyecto. Usar una variante cromática o una nave alienígena existente solo si mejora su lectura lateral. | La ficha de Autarca identifica la v1.0, Unity original 2017.3.0 y la EULA estándar. Formato de los archivos locales y compatibilidad con URP actual pendientes. Si aparece un material incompatible, reasignar un material URP existente al prefab usado y probarlo antes de replicarlo. [Ficha de Alien Ships Pack](https://assetstore.unity.com/packages/3d/vehicles/space/alien-ships-pack-131137) |
| Obstáculos y superficies seguras | Reutilizar los obstáculos móviles, giratorios y escalables y los módulos de las plataformas de inicio y meta. La meta comparte base y se distingue con una señal verde y un símbolo de confirmación. | Revisar lectura desde la cámara, colliders y distinción entre zona segura y peligro. |
| Partículas y sonidos de clase | Propulsión de la EX-01, explosión en muerte y destrucción de drones, y confirmación de aterrizaje. Reutilizar el estallido de explosión a menor escala en los drones. | Revisar referencias, escala, volumen y procedencia de cada archivo antes de incluirlo en la entrega. |
| Materiales y Global Volume de URP | Conservar los materiales válidos, Bloom, Vignette y Tonemapping. Diferenciar sectores con iluminación, composición y acentos de la paleta del GDD. | Revisar materiales y referencias del Volume en las tres escenas y leer el HUD con el posprocesado activo. |

En *Research Outpost*, combinar rocas ocres y módulos de laboratorio con acentos cian apagados. En *Industrial Sector*, repetir vigas, cajas y paneles de acero azulado y reservar el amarillo luminoso para franjas de peligro. En *Extraction Point*, recombinar las mismas piezas, oscurecer la base y usar luz violeta y rosa, dejando el verde de la meta visible. Resolver la historia de Quino y la victoria con texto en la interfaz.

## Assets gráficos seleccionados

**Tabler Icons**, de **Paweł Kuna y colaboradores**. Elegir la versión de contorno de cada símbolo y obtener seis PNG individuales con transparencia. La distribución PNG oficial documenta imágenes de 240 × 240 px. Las fichas individuales enlazadas ofrecen la opción PNG. **MIT**, gratis para uso y redistribución bajo sus términos. Conservar el copyright y el texto de la licencia con las copias distribuidas, incluidos el proyecto compartido y la build. El GDD pide registrar también la fuente en `Docs/ASSETS.md`. [Documentación PNG de Tabler](https://docs.tabler.io/icons/static-files/png) · [Formato del paquete PNG](https://github.com/tabler/tabler-icons/blob/main/packages/icons-png/README.md) · [Licencia MIT](https://github.com/tabler/tabler-icons/blob/main/LICENSE)

| Uso | Color del GDD | PNG de contorno |
|---|---|---|
| Vida | `#E05252` | [Plus](https://tablericons.com/icon/plus) |
| Combustible | `#E5B544` | [Gas Station](https://tablericons.com/icon/gas-station) |
| Munición | `#5098DB` | [Crosshair](https://tablericons.com/icon/crosshair) |
| Escudo | `#A478E0` | [Shield](https://tablericons.com/icon/shield) |
| Checkpoint | `#50C8C8` | [Flag](https://tablericons.com/icon/flag/) |
| Meta | `#58B878` | [Circle Check](https://tablericons.com/icon/circle-check) |

Importar cada PNG como `Sprite (2D and UI)` y usarlo en un `Image` de uGUI. Mantener el mismo grosor de trazo, fondo y tamaño visual. Si el PNG tiene trazo negro, aplicar el color del recurso a la placa o la barra y mantener la silueta oscura sobre un fondo claro. Reutilizar el sprite del HUD en recogibles o señalización con un Canvas en espacio de mundo orientado hacia la cámara lateral. La importación PNG está documentada para Unity 6.6 y no requiere shaders del proveedor. [Importación de sprites en Unity 6.6](https://docs.unity.com/en-us/engine/6000.6/manual/unity2d/sprite/import-images-sprites)

Para el HUD, usar paneles, imágenes de relleno y la tipografía legible disponible con TextMeshPro. Mantener sector y puntuación arriba y tres filas alineadas, con barra y número para vida, combustible y cargador. La barra de munición puede ser más corta y mide los proyectiles del cargador. Mostrar `Reserva: N` a la derecha del valor del cargador. Añadir un indicador de escudo activo, aviso de checkpoint y contador de drones pendientes cuando corresponda. El menú, la pausa, las opciones, los créditos y la victoria pueden compartir paneles y botones. [Documentación de TextMeshPro](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/TextMeshPro/index.html)

## Efectos de sonido seleccionados

Dos colecciones de **Kenney**, ambas **CC0 1.0 Universal**, gratuitas y sin atribución obligatoria. Importar únicamente los siete `.ogg` listados. Los nombres concretos se cotejaron con inventarios públicos y la selección por evento queda pendiente de una escucha con la propulsión y la música. [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) · [Ayuda de licencias de Kenney](https://kenney.nl/support) · [Inventario de Sci-fi Sounds](https://github.com/novincode/atomcut-library/blob/main/packs/kenney-sci-fi-sounds/pack.json) · [Referencias de archivos de Interface Sounds](https://github.com/Rensuto/InnerDatum/blob/master/THIRD_PARTY.md#kenney-derived-files-with-provenance) · [Inventario de clics](https://github.com/Martinikaws/rivals-skins/blob/main/tools/sounds/prepare_kenney.py)

| Prioridad | Evento | Archivo principal | Uso |
|---|---|---|---|
| P0 | Disparo | `laserSmall_000.ogg` · Sci-fi Sounds | Láser corto por proyectil emitido. |
| P0 | Recogida | `glass_001.ogg` · Interface Sounds | Un tintineo para vida, combustible y munición. La forma y el HUD identifican qué se recuperó. |
| P0 | Apertura de puerta | `doorOpen_000.ogg` · Sci-fi Sounds | Reproducir una vez al iniciar el movimiento de apertura tras completar la oleada. |
| P1 | Daño | `impactMetal_000.ogg` · Sci-fi Sounds | Impacto metálico cuando el jugador pierde vida. Respetar el intervalo entre daños. |
| P1 | Checkpoint | `confirmation_001.ogg` · Interface Sounds | Confirmación al registrar por primera vez la baliza. Debe distinguirse del tintineo de recogida y del aterrizaje. |
| P1 | Activación de escudo | `forceField_000.ogg` · Sci-fi Sounds | Señal única al aplicar la protección. El aviso visual indica el final. |
| P1 | Interfaz | `click_001.ogg` · Interface Sounds | Un solo clic para botones y selección confirmada. |

- **Sci-fi Sounds** · Kenney · OGG en ZIP · [Ficha oficial](https://kenney.nl/assets/sci-fi-sounds) · [ZIP oficial](https://kenney.nl/media/pages/assets/sci-fi-sounds/6b296f9ecf-1677589334/kenney_sci-fi-sounds.zip)
- **Interface Sounds** · Kenney · OGG en ZIP · [Ficha oficial](https://kenney.nl/assets/interface-sounds) · [ZIP oficial](https://kenney.nl/media/pages/assets/interface-sounds/fa43c1dd4d-1677589452/kenney_interface-sounds.zip) · [Ficha del autor en OpenGameArt con formato](https://opengameart.org/content/interface-sounds)

## Música seleccionada

| Prioridad | Uso | Pista y autor | Formato y licencia | Motivo y enlace |
|---|---|---|---|---|
| P0 | Partida, común a los tres niveles | **Space Dungeon**, MintoDog | `space_dungeon_bpm100.ogg` (6 MB en la ficha). También disponible en MP3. CC0 1.0, crédito opcional. | Tema de sintetizador de ambiente espacial. El autor lo publica como apto para bucle. Usarlo como fondo a un nivel que deje oír el motor, los impactos y la puerta. [Ficha y archivo OGG](https://opengameart.org/content/space-dungeon) |
| P1 | Menú principal | **Another space background track**, yd | OGG dentro de `ObservingTheStar.zip` (786 KB en la ficha), junto al proyecto fuente. CC0 1.0, crédito opcional. | Ambiente espacial tranquilo para el menú. Extraer solo el OGG. Si se llega con una sola pista, reutilizar *Space Dungeon* en el menú a menor volumen. [Ficha y archivo ZIP](https://opengameart.org/content/another-space-background-track) |

En Unity 6.6, Ogg Vorbis se importa como `AudioClip`. Confirmar inicio y empalme de cada bucle con `Loop` en Play Mode. Mantener una única fuente musical activa al pasar del menú a la partida o al cambiar de nivel para evitar duplicaciones y reinicios en cada sector. [Formatos de audio de Unity 6.6](https://docs.unity.com/en-us/engine/6000.6/manual/audio/files/compatibility) · [Audio Mixer de Unity 6.6](https://docs.unity.com/en-us/engine/6000.6/manual/audio/mixer/overview)

## Assets propios que debemos crear en Unity

Construir los tres recursos en el Editor con primitivas, `Transform`, materiales y prefabs. Agrupar la geometría bajo un objeto raíz y guardar cada conjunto como `.prefab` y sus materiales como `.mat`. Para la señalización, usar color base sólido y emisión moderada de `URP/Lit`. Capturar la jerarquía y el Inspector durante la creación como prueba de autoría y confirmar el mínimo que exige el profesor. [Primitivas de Unity 6.6](https://docs.unity.com/en-us/engine/6000.6/manual/working-with-gameobjects/gameobject-fundamentals) · [Material Lit en URP](https://docs.unity.com/en-us/engine/6000.6/manual/materials-and-shaders/built-in/shaders-in-universalrp/reference/lit-shader)

| Prefab propio | Cómo construirlo | Comprobación visual y funcional |
|---|---|---|
| **Power-up modular** | Cuerpo de cubo o cilindro, dos piezas pequeñas de sujeción y un núcleo visible hacia cámara. Crear cuatro variantes del mismo prefab. Cruz de dos bloques para vida, cilindro con tapa para combustible, tres barras para munición y placa romboidal para escudo. Usar los colores del GDD y un `BoxCollider` con `Is Trigger` en la raíz. | Distinguir los cuatro tipos por silueta e icono desde la vista de juego. Validar que cada recogida actualiza el recurso correspondiente o activa el escudo. |
| **Baliza de checkpoint** | Base baja, mástil y cabezal emisivo cian. Colocar un `Transform` para reaparición, separado del volumen de activación. Usar dos estados de material y un símbolo de bandera. | Al activarse, iluminar el cabezal, mostrar el aviso y reproducir la confirmación. Tras reaparecer o cargar partida, restaurar su estado visual sin repetir el premio. |
| **Puerta de seguridad** | Dos paneles de cubos y un marco reutilizable, con indicadores de estado. Animar la traslación por `Animation` o con DOTween si la integración existente es válida. Asociar el bloqueo físico a la apertura efectiva. Usar el mismo prefab en los niveles 2 y 3. | Cerrada debe leerse como una barrera. Al acabar la oleada, mostrar el cambio de señal, desplazar los paneles y reproducir el sonido una vez. Probar el contador durante pausas entre spawns. |

**Señales auxiliares.** Representar el proyectil con una cápsula corta y un material emisivo y reutilizar el pooling existente si procede. Para el escudo activo, añadir un aro discontinuo de pequeños segmentos emisivos en el plano XY como hijo visual de la EX-01, sin collider. Encenderlo con el indicador del HUD y apagar ambos al expirar o restaurar la nave. El proyectil, el aro y la señal verde de aterrizaje pueden resolverse con primitivas y materiales compartidos.

## Prioridades e integración

1. **P0 · Validar el primer nivel desde la cámara de juego.** Recuperar EX-01, un dron, obstáculos y aterrizaje con los prefabs existentes. Construir el power-up y la baliza, y leer sus siluetas con la iluminación del nivel. Dejar operativos el HUD y sus valores desde el primer paso jugable.
2. **P0 · Cerrar las señales necesarias para jugar.** Añadir el proyectil, el escudo visible, la meta y la puerta con su contador en niveles 2 y 3. Incorporar disparo, recogida, apertura y *Space Dungeon*. Confirmar que la puerta solo abre al destruir todos los drones previstos y que el escudo se reconoce también con Bloom activo.
3. **P1 · Completar el audio y ajustar la mezcla.** Añadir daño, checkpoint, escudo, clic de interfaz y pista de menú. Enviar música a `Music` y efectos e interfaz a `SFX`, ambos bajo `Master`. Usar efectos breves como eventos de una sola reproducción y fuentes 2D para música y HUD. Probar esfuerzo de mezcla con propulsión, disparo y música a la vez, los tres sliders, y la persistencia al cerrar y abrir la build. [Audio Mixer](https://docs.unity.com/en-us/engine/6000.6/manual/audio/mixer/overview) · [Ajustes del importador de AudioClip](https://docs.unity.com/en-us/engine/6000.6/manual/audio/reference/class-audio-clip)
4. **Antes de publicar GitHub e Itch.io.** Anotar en `Docs/ASSETS.md` el archivo utilizado, autor, URL, licencia, avisos y cambios. Incluir la licencia MIT de Tabler con los iconos distribuidos. Para Autarca, distinguir la build con el asset incorporado del repositorio con archivos fuente. La EULA estándar no concede redistribución libre de los archivos sueltos. Verificar si la licencia permite compartir esos archivos con el profesor o documentar su obtención desde la ficha original. Para `Sci-Fi-Assets` y los demás recursos existentes sin licencia verificada, resolver el permiso aplicable antes de redistribuirlos. Probar la build de Windows desde el menú hasta la victoria, incluido un reinicio desde checkpoint. [EULA de Unity Asset Store](https://unity.com/legal/as-terms) · [Preguntas de Unity sobre redistribución](https://assetstore.unity.com/browse/eula-faq)
