# Rocket Boost: Escape Protocol

**Windows x64 · v0.1.0 · Un jugador**

Rocket Boost: Escape Protocol es un juego de acción, plataformas y supervivencia en 2,5D. Pilota una nave de emergencia con propulsión e inercia, esquiva obstáculos y administra tus suministros para atravesar tres sectores y llegar a la plataforma de evacuación.

- **Descarga en Itch.io** · [Enlace a la página.](https://luckframes.itch.io/rocket-boost-escape-protocol)
- **Presentación en Canva** · [Enlace a la página.](https://github.com/Lucas041020/Rocket_Boost_3D)

## Historia

Una expedición científica descubre una fuente de energía en un planeta remoto. Al investigarla, activa las defensas alienígenas que destruyen buena parte de sus instalaciones. Quino, un piloto de reconocimiento que sobrevive al ataque, toma el control de la **EX-01**, una nave de emergencia equipada con propulsores, un arma ligera y protección energética. Su objetivo es alcanzar el último punto de evacuación y activar el protocolo de escape.

## Cómo se juega

Inclina la nave y propúlsate en la dirección hacia la que apunta. Usa el impulso para superar obstáculos móviles, giratorios y escalables. Los impactos reducen la vida y el combustible se consume al usar el propulsor. Los recogibles restauran vida, combustible o munición de reserva. La recarga transfiere munición de la reserva al cargador.

| Acción | Control |
|---|---|
| Propulsar la nave | `Espacio` |
| Girar la nave | `A` / `D` |
| Disparar | Botón izquierdo del ratón |
| Recargar desde la reserva | `R` |
| Pausar o reanudar | `Esc` |

### Campaña

| Sector | Recorrido |
|---|---|
| **Research Outpost** | Instalación científica abandonada entre rocas. Introduce el vuelo, los suministros y los checkpoints. Puedes evitar el combate con sus tres drones verdes y aterrizar para avanzar. |
| **Industrial Sector** | Complejo de maquinaria y pasillos con obstáculos móviles. Destruye los cuatro drones azules para abrir la puerta de seguridad y llegar a la meta. |
| **Extraction Point** | Fortaleza alienígena y último punto de evacuación. Supera dos oleadas de tres y cuatro drones rojos y sus dos puertas. El checkpoint intermedio conserva la primera oleada completada. Aterriza en la plataforma final para escapar. |

### Escudo y puertas de seguridad

- **Escudo temporal.** Al recogerlo, la nave queda protegida durante cinco segundos. Un efecto alrededor de la nave y el HUD indican que está activo.
- **Puertas de seguridad.** Cada puerta permanece cerrada hasta destruir todos los drones de su oleada, incluidos los que todavía no han aparecido. El HUD indica cuántos faltan.

### Puntuación y guardado

| Acción | Puntos |
|---|---:|
| Destruir un dron | +100 |
| Recoger un potenciador | +25 |
| Activar un checkpoint por primera vez | +100 |
| Completar un nivel | +500 |
| Morir | −100, con un mínimo total de 0 |

La puntuación se acumula entre sectores. Si mueres, recuperas los recursos y el estado del último checkpoint, con la penalización aplicada a su puntuación. Si todavía no hay un checkpoint registrado, reapareces al inicio del nivel. **Continuar** restaura la partida activa tras cerrar el juego. El récord, el máximo nivel desbloqueado, los tres volúmenes y el modo de pantalla se guardan por separado.

### Recursos propios

Los recogibles de vida, combustible, munición y escudo, la baliza de checkpoint y las puertas de seguridad se construyeron en Unity con primitivas y materiales propios. La interfaz incluye un HUD de recursos y un contador de oleada diseñados para el proyecto.

## Jugar en Windows

1. Descarga `RocketBoost_EscapeProtocol_Windows.zip` de la página de Itch.io cuando esté publicada.
2. Extrae el ZIP completo en una carpeta. Conserva `Rocket_Boost_3D_Data`, las carpetas de ejecución y las DLL junto al ejecutable.
3. Abre `Rocket_Boost_3D.exe` y elige **Nueva partida**. En **Opciones** puedes ajustar los volúmenes general, de música y de efectos y cambiar entre pantalla completa y ventana.

## Abrir el proyecto en Unity

1. Instala **Unity 6000.6.3f1** en Unity Hub. Si necesitas generar una build de Windows, comprueba que la instalación tenga el módulo de compilación correspondiente.
2. En **Projects → Add → Add project from disk**, selecciona la raíz que contiene `Assets`, `Packages` y `ProjectSettings`. Abre el proyecto con la versión indicada y espera a que se importen los recursos. [Guía de Unity Hub](https://docs.unity.com/en-us/hub/project-manage)
3. Abre [`MainMenu.unity`](Assets/_Game/Scenes/MainMenu.unity) y pulsa **Play** para empezar desde el menú. [`SampleScene.unity`](Assets/_Game/Scenes/Tests/SampleScene.unity) es la escena de pruebas del Editor.

### Tecnologías

| Tecnología | Versión o uso |
|---|---|
| Unity y C# | Unity 6000.6.3f1. Física 3D con `Rigidbody` en el plano XY. |
| Universal Render Pipeline | 17.6.0 |
| Input System | 1.20.0 |
| Cinemachine | 6.6.0 |
| uGUI y TextMeshPro | uGUI 2.6.0, que incluye TextMeshPro |
| DOTween | 1.3.045, incluido como complemento local |
| Unity Pipeline | 1.0.1, utilizado en la validación del Editor |
| Audio y persistencia | AudioMixer para la mezcla. `PlayerPrefs` para el guardado local. |

### Estructura

| Ruta | Contenido |
|---|---|
| `Assets/_Game/Scenes/` | Menú principal, campaña y escena de pruebas en `Tests/` |
| `Assets/_Game/Scripts/` | Lógica de juego, dividida en núcleo, jugador, enemigos, combate, obstáculos, recogibles, progresión, audio e interfaz |
| `Assets/_Game/Prefabs/` y `VFX/` | Drones, recogibles, baliza, puertas, prefabs de interfaz y efecto de escudo |
| `Assets/_Game/Materials/` y `Textures/` | Materiales de campaña, partículas y paletas |
| `Assets/_Game/Audio/` y `Resources/` | Música, efectos, mezclador y prefab de audio cargado en ejecución |
| `Assets/_Game/ScriptableObjects/`, `Settings/` y `Editor/` | Datos de enemigos, perfiles, Input Actions y editor de paletas |
| `Packages/`, `ProjectSettings/` y `Docs/` | Dependencias, configuración de Unity y documentación |

## Autoría y créditos

Proyecto académico. El nombre con el que se acredita la autoría del videojuego está pendiente de completar por su autor.

Alien Ships Pack es de **Autarca** y Skybox Sampler es de **The_KnightShift**. Los efectos de audio incorporados son de **Kenney**. Las pistas *Observing the Star* y *Space Dungeon* son de **yd** y **MintoDog**, respectivamente. La interfaz usa Liberation Sans y el proyecto incluye DOTween, de **Daniele Giardini / Demigiant**. Las fuentes, licencias y recursos de clase se detallan en [Docs/ASSETS.md](Docs/ASSETS.md).

## Limitaciones conocidas

- Si la nave queda por debajo y fuera del suelo del escenario, no hay recuperación automática. Abre la pausa con `Esc` para reiniciar el nivel.
- La entrega está preparada y validada para Windows de 64 bits. Los demás pendientes aceptados se documentan en la [auditoría técnica](Docs/TECHNICAL_AUDIT.md).

Consulta el [documento de diseño](Docs/GAME_DESIGN.md) y el [registro de tareas](Docs/TASKS.md) para más detalles.
