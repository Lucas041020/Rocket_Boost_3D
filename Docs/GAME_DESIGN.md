# Rocket Boost: Escape Protocol

**Game Design Document (GDD) · v1.0**  
**Proyecto:** Rocket_Boost_3D · **Entrega:** lunes 30 de noviembre de 2026  
**Motor:** Unity 6000.6.3f1 · **Destino:** PC (Windows como primera opción)

Este documento recoge el diseño acordado. Los valores de equilibrio son iniciales y ajustables en el Inspector. Las propuestas técnicas y los detalles todavía no verificados se identifican expresamente. El objetivo es entregar un juego pequeño y completo y aprender a desarrollar con IA, reutilizando el proyecto de clase.

## 1. Concepto e identidad

- Género: aventura, acción, plataformas y supervivencia.
- Perspectiva: 2,5D, con movimiento en el plano XY, modelos y escenarios 3D y cámara lateral.
- Un jugador; tres niveles lineales con espacios abiertos para el combate.
- Duración orientativa: 10–15 minutos (sin contar reintentos).
- Interfaz en español; título y nombres de niveles en inglés.
- Pilares: dominio de la propulsión e inercia; combate y gestión de recursos; progresión y ambientación.
- Prioridad: jugabilidad, claridad y estabilidad antes que fidelidad gráfica.

## 2. Historia y personajes

En un futuro lejano, una expedición científica humana descubre una fuente de energía desconocida en un planeta remoto. Durante su investigación, un sistema de defensa alienígena se activa y destruye gran parte de las instalaciones.

Quino, piloto de reconocimiento y superviviente del ataque, consigue acceder a una pequeña nave de emergencia, la EX-01. Con suministros limitados y rodeado de drones hostiles, deberá atravesar tres sectores del planeta para alcanzar el último punto de evacuación. Su única opción es activar el protocolo de escape.

La EX-01 es el personaje jugable, equipada con propulsores, armamento ligero y protección energética. La historia de Quino se presenta mediante textos breves; no se requiere un modelo humano ni cinemáticas animadas.

## 3. Mecánicas y controles

El jugador despega, controla la inclinación y la inercia de la nave, evita obstáculos, combate drones, recoge recursos, activa checkpoints y aterriza para avanzar. Los modelos son tridimensionales, pero las mecánicas se restringen al plano de juego.

| Acción | Control |
|---|---|
| Propulsión en la dirección de la nave | Espacio |
| Rotación | A / D |
| Disparar | Botón izquierdo del ratón |
| Recargar desde la reserva | R |
| Pausar / reanudar | Esc |

La nave conserva los controles de clase y utiliza el Rigidbody, Input System y la cámara Cinemachine existentes.

### Recursos

| Recurso | Valor inicial | Recogida |
|---|---:|---:|
| Vida | 100 HP | +25 HP |
| Combustible | 100 unidades | +30 unidades |
| Cargador | 10 proyectiles | — |
| Reserva de munición | 30 proyectiles | +20 proyectiles |

- El combustible se consume al propulsarse; no al permanecer inactivo. Debe haber suficientes suministros para completar cada tramo sin quedarse bloqueado de manera injusta.
- La recarga transfiere proyectiles desde la reserva hasta completar el cargador o agotar la reserva. No genera munición gratis.
- Vida y combustible se limitan a su capacidad máxima. Los límites de reserva, consumo y daño se ajustarán durante las pruebas.
- Los recursos se recuperan mediante power-ups colocados en el escenario.
- No se implementa stamina (opcional en el ejercicio).

### Dificultad, victoria y derrota

Supervivencia equilibrada: los choques peligrosos y los ataques reducen la vida; el jugador puede cometer errores y recuperarse. Al llegar a cero, muere y reaparece desde el último checkpoint o el inicio del nivel. Las plataformas seguras no causan daño. Se evitará daño repetido incontrolado por un mismo contacto. Los peligros de muerte instantánea, si se añaden, deben estar claramente señalizados y no son prioritarios.

Aterrizar en la meta de un nivel permite avanzar. Aterrizar al final del nivel 3 muestra la victoria y concluye la partida.

## 4. Combate y funcionalidades adicionales

### Enemigos y obstáculos

Reutilizar los modelos de drones, `EnemyData`, `EnemySpawner`, `FlyingEnemy` y `ObjectPool` existentes; completar sus comportamientos, colisiones, daño y reinicio de estado. Las oleadas se activan según el avance del jugador en X. Priorizar una variante funcional antes de añadir variantes visuales o de estadísticas. El ataque puede resolverse con daño por contacto controlado; los proyectiles enemigos no son imprescindibles (propuesta de simplificación).

Todos los drones activos de un área de combate persiguen a la nave en XY cuando el centro de su collider está dentro del área, a cualquier distancia. Si la nave sale, cada dron vuelve orientado hacia su punto de aparición y recupera su orientación inicial al llegar. La persecución se reanuda cuando la nave entra al menos 0,25 unidades hacia el interior. Salir o volver a entrar conserva la vida del dron y el progreso de la oleada. Los rangos de detección y persecución del Inspector se aplican a las configuraciones de drones sin área de combate.

El rectángulo de aparición define los lados y el techo del área de combate. Cuando hay un suelo asignado, el área de combate baja hasta ese suelo y permite perseguir a la nave apoyada en él. El collider del dron permanece confinado y conserva su margen respecto al suelo. Al seleccionar el generador en Unity, los Gizmos muestran el área de aparición en cian y el área de combate en amarillo. El dron conserva 30 HP, 15 puntos de daño por contacto y 2 unidades por segundo de velocidad.

Reutilizar obstáculos móviles, giratorios y escalables. La dificultad se incrementa mediante su combinación y colocación, sin necesidad de crear muchos tipos nuevos.

### Funcionalidad adicional 1: escudo temporal

Un power-up concede protección contra el daño durante unos segundos. Mostrar claramente cuándo está activo y cuándo termina, mediante un efecto visual sencillo y una indicación en el HUD. Duración y comportamiento de recogidas repetidas pendientes de ajuste; evitar complejidad innecesaria.

### Funcionalidad adicional 2: puertas de seguridad

En los niveles 2 y 3, al menos una zona de combate relativamente abierta contiene una oleada de drones. La puerta que bloquea el avance se abre cuando todos los enemigos previstos de esa oleada han sido destruidos. Mostrar el número de enemigos pendientes y señalizar la apertura con color, movimiento y sonido. No abrir la puerta durante intervalos entre spawns ni impedir al jugador terminar el combate por falta inevitable de recursos. No se requiere un jefe final.

## 5. Niveles

Cada nivel dispone de plataforma inicial, tramo de obstáculos, recursos, un checkpoint intermedio y una meta. Los niveles se construyen primero en greybox y después se decoran. Reutilizar prefabs y modelos; variar distribución, iluminación y materiales.

| Nivel | Ambientación | Dificultad / duración orientativa | Contenido |
|---|---|---|---|
| 1 — Research Outpost | Instalación científica abandonada, exterior rocoso | Baja / 3 min | Tutorial de controles, dos obstáculos móviles, suministros, checkpoint, tres drones opcionales y aterrizaje |
| 2 — Industrial Sector | Complejo industrial, maquinaria y pasillos | Media / 4 min | Obstáculos móviles, giratorios y escalables, zona de suministros, checkpoint, cuatro drones, una puerta y aterrizaje |
| 3 — Extraction Point | Fortaleza alienígena y plataforma de evacuación | Alta / 5 min | Obstáculos combinados, tres drones y primera puerta, suministros y checkpoint, cuatro drones y segunda puerta, y evacuación |

Las metas están en X = 145, 158 y 179 respectivamente. Los recorridos discurren en XY dentro de un corredor de unos 16 m de altura, con más espacio libre alrededor de las arenas. Las oleadas arrancan al cruzar su umbral en X y los drones aparecen separados de la geometría. Las puertas obligatorias cubren la altura de paso hasta que se completa su propia oleada. El checkpoint de Extraction Point guarda la primera oleada completada y su puerta abierta, antes de la segunda arena.

| Sector | Vida | Combustible | Munición | Escudo |
|---|---:|---:|---:|---:|
| Research Outpost | 2 | 3 | 2 | 0 |
| Industrial Sector | 3 | 4 | 3 | 1 |
| Extraction Point | 3 | 5 | 3 | 2 |

La build de campaña comienza en MainMenu y registra las tres escenas del sector en ese orden. SampleScene queda disponible en el Editor como referencia de pruebas.

Paletas de referencia (no obligan a crear materiales nuevos para todos los elementos):

- Research Outpost: `#C9894B`, `#825B41`, `#E5CDA3`, `#384B50`, `#65C5C8`.
- Industrial Sector: `#202B35`, `#465A69`, `#287A9E`, `#59D9E8`, `#E5B544`.
- Extraction Point: `#211D32`, `#47345C`, `#8149A2`, `#D34E58`, `#EACBDD`.

## 6. Puntuación y persistencia

Se conservan los valores originales aprobados, sin reducción ni límite artificial de cifras.

| Acción | Puntos |
|---|---:|
| Destruir un dron | +100 |
| Recoger un power-up | +25 |
| Activar un checkpoint por primera vez | +100 |
| Completar un nivel | +500 |
| Morir | −100 (mínimo total: 0) |

La puntuación se acumula entre niveles. Guardar la máxima puntuación de manera persistente. Evitar la obtención ilimitada de puntos por reintentos; una solución inicial consiste en restaurar la puntuación del checkpoint y aplicar la penalización acumulada de los reintentos desde ese checkpoint, sin volver a puntuar su activación. La regla exacta de restauración se validará con pruebas.

### Checkpoints y progreso

Guardar nivel, identificador estable del checkpoint (asociado a su posición de reaparición), vida, combustible, cargador, reserva y puntuación. Al morir, restaurar los recursos y el progreso del checkpoint, aplicar la penalización y reiniciar de forma coherente los desafíos posteriores. El checkpoint también permite continuar después de cerrar el juego. Si no hay checkpoint, reaparecer al inicio del nivel.

- Hay una sola partida activa. Iniciar una partida o reiniciar un nivel conserva el récord, el máximo nivel desbloqueado y las preferencias de volumen y pantalla.
- **Nueva partida** muestra la historia de Quino y la EX-01 antes del nivel 1, que comienza con cero puntos y los recursos iniciales. Si hay un guardado válido, solicita confirmación antes de sustituirlo. Cancelar o volver desde la historia conserva el guardado.
- **Continuar** desde el menú principal carga el último guardado válido si su escenario está disponible.
- **Selección de nivel** abre un submenú para cada nivel desbloqueado y disponible. Si el guardado corresponde a ese nivel, **Continuar** lo restaura directamente y **Reiniciar nivel** pide confirmar la pérdida del progreso del nivel. Reiniciar vuelve directamente al inicio con la puntuación de entrada y los recursos iniciales, y restablece checkpoints, enemigos, oleadas, puertas y recogibles.
- En el submenú de un nivel sin guardado propio, **Continuar** queda deshabilitado y se ofrece **Iniciar nivel**. El nivel empieza con cero puntos y los recursos iniciales. Si hay un guardado de otro nivel, el aviso identifica cuál se sustituirá. Si se inicia el nivel 1 sin un guardado válido, se muestra la historia.

Propuesta técnica: `PlayerPrefs` para valores simples y un estado pequeño de checkpoint; sin necesidad de sistema de guardado complejo. Comprobar cierre y reapertura de la build.

## 7. Dirección artística

Low Poly Sci-Fi: geometría sencilla, siluetas claras, elementos modulares, colores sólidos, emisiones moderadas, partículas poco intrusivas. EX-01 en amarillo o naranja; enemigos con variantes cromáticas. Diferenciar los sectores principalmente mediante luz, materiales, paleta y composición.

Reutilizar primero `Sci-Fi-Assets`, `Autarca/AlienShipsPack`, materiales y partículas del proyecto. No importar nuevos paquetes grandes sin necesidad. No depender de Blender ni aprender modelado avanzado para esta entrega. Los assets externos deben ser compatibles con URP, sencillos de integrar y tener licencia verificable.

### Identidad visual

| Elemento | Color | Símbolo sugerido |
|---|---|---|
| Vida | `#E05252` | Cruz |
| Combustible | `#E5B544` | Depósito |
| Munición | `#5098DB` | Proyectil / mira |
| Escudo | `#A478E0` | Escudo |
| Checkpoint | `#50C8C8` | Bandera / baliza |
| Meta | `#58B878` | Confirmación |

No depender solo del color: añadir formas y símbolos reconocibles.

### Assets propios (alcance mínimo propuesto)

Para demostrar autoría, construir en Unity dos o tres recursos originales sencillos: por ejemplo, un prefab de power-up compuesto con primitivas, una baliza de checkpoint y/o una puerta modular con materiales propios. Reutilizar esas piezas en los tres niveles. No contar un modelo descargado sin cambios como asset propio. Confirmar si el profesor exige un formato o número específico de recursos originales. Registrar capturas de su creación y autoría.

### Postprocesado e iluminación

Conservar el Global Volume, Bloom, Vignette y Tonemapping de la escena actual cuando funcionen. Ajustar intensidades por nivel y verificar referencias URP pendientes. La iluminación debe permitir distinguir obstáculos, recursos y enemigos. Evitar efectos costosos o que dificulten el control.

## 8. Dirección sonora

Música espacial ambiental para menú y música electrónica atmosférica para partida (una pista común para los tres niveles). Se pueden reutilizar sonidos para acciones relacionadas si son distinguibles.

- Existentes: propulsión, explosión y aterrizaje exitoso.
- Buscar: disparo, daño, recogida, checkpoint, escudo, apertura de puerta, UI y música.
- Priorizar disparo, recogida, puerta y una pista musical si hay poco tiempo.
- AudioMixer: Master como grupo padre; Music (música de fondo) y SFX (efectos e interfaz) como hijos. Tres controles independientes y persistentes.
- Registrar autor, fuente y licencia de todos los recursos externos en `Docs/ASSETS.md` y en créditos cuando corresponda.

## 9. Interfaz y experiencia de usuario

Estética futurista minimalista, legible, en español. Colores de HUD coherentes con los recursos. Propuesta de implementación: uGUI, Canvas y TextMeshPro.

### Menú principal

Título, Nueva partida, Continuar, Selección de nivel, Opciones, Créditos, Salir y récord visible. La historia se presenta como texto. El selector distingue el bloqueo por progresión de un escenario pendiente. El submenú muestra el nombre del nivel, Continuar, Reiniciar nivel o Iniciar nivel, y Volver al selector.

### HUD de partida

Mostrar sector y puntuación. Tres filas alineadas con etiquetas, barras y valores numéricos:

```text
SECTOR 02 — INDUSTRIAL                         PTS 1250
Vida           [████████████░░░░]  75/100
Combustible    [██████████░░░░░░]  60/100
Munición       [████████░░]         8/10    Reserva: 24
```

La barra de munición representa únicamente los proyectiles restantes en el cargador, no la reserva; puede ser ligeramente más corta que las otras. La reserva se muestra exclusivamente como número, a la derecha del valor del cargador. Usar colores y símbolos coherentes, sin bloquear el campo de visión. Añadir indicador de escudo activo, aviso de checkpoint y objetivo de la oleada cuando corresponda.

### Pausa y opciones

Esc abre y cierra la pausa. Reanudar, Opciones, Reiniciar nivel y Volver al menú. Pausar el juego y la actividad de enemigos/obstáculos; asegurar que la UI sigue respondiendo. Restaurar el tiempo de juego al cambiar de escena.

Opciones: tres sliders de volumen (general, música, efectos), valores visibles y botón de restablecimiento. Valores de referencia: 100 %, 70 %, 85 % respectivamente (ajustables).

En Windows el modo predeterminado es pantalla completa sin bordes a la resolución del monitor. La casilla compartida **Pantalla completa** cambia el modo al momento desde el menú principal o la pausa y guarda la elección en `PlayerPrefs` con la clave `RocketBoost.Display.Fullscreen`. El modo ventana abre una ventana redimensionable de hasta 1280 × 720 y la ajusta al espacio de trabajo disponible. **Restaurar valores** recupera la pantalla completa y los tres volúmenes predeterminados. Se desactivó el atajo Alt+Enter de Unity para que la casilla y la preferencia guardada reflejen el mismo modo.

Créditos: autoría, fuentes y licencias. Victoria final: confirmación de escape, puntuación y opción de volver al menú.

## 10. Alcance y entrega

Incluido: tres niveles, movimiento, combate y oleadas, obstáculos móviles, vida/combustible/munición, power-ups, escudo, puertas, puntuación y récord, checkpoints y máximo nivel persistentes, menú, pausa, ajustes de audio, créditos, assets originales sencillos, iluminación y posprocesado.

Excluido: stamina, multijugador, jefes complejos, mundo abierto, cinemáticas animadas, modelado avanzado, inventario complejo, árbol de habilidades, clasificación online. WebGL es opcional si sobra tiempo.

Entregables: repositorio GitHub con README y acceso para el profesor, build funcional publicada en Itch.io, presentación Canva con gameplay y vídeos breves de funcionalidades. Verificar licencias de assets antes de compartir archivos fuente.

## 11. Punto de partida técnico (auditoría previa)

La auditoría local del 24 de noviembre confirmó Unity CLI 1.0.1 conectada al Editor, Pipeline 1.0.1, URP 17.6.0, Input System 1.20.1, Cinemachine 6.6.0 y DOTween. La compilación local existente era válida, pero no se ejecutó una recompilación limpia, Play Mode ni build. `main` tenía una referencia C# antigua a `PlayerMovement`, corregida en local; la escena mantenía el GUID antiguo del controlador. Había cinco archivos modificados localmente. Confirmar el estado actual antes de editar.

Prioridades: recuperar `PlayerController` y sus bindings/efectos; validar vuelo; completar salud, daño, aterrizaje, muerte y reinicio; integrar un dron y una oleada funcional; construir el primer nivel completo antes de duplicar sistemas. Preservar `.meta`, referencias y cambios del usuario; no actualizar paquetes por iniciativa propia. La auditoría también detectó riesgos de pooling y tweens, y referencias gráficas sin verificar.

Este apartado es contexto, no sustituye un informe técnico actualizado ni un `AGENTS.md`.

## 12. Criterios mínimos de aceptación

- El juego compila y se ejecuta en una build de PC sin errores bloqueantes.
- Se pueden completar los tres niveles desde el menú hasta la victoria final.
- Los controles permiten despegar, girar, disparar, recargar y aterrizar.
- Los tres recursos y sus power-ups funcionan; el HUD refleja sus valores.
- Las oleadas aparecen, los enemigos pueden destruirse y las puertas se abren al completar la oleada; el escudo funciona.
- La muerte restaura un checkpoint válido; continuar, récord y máximo nivel sobreviven al cierre del juego.
- Pausa, créditos y los tres volúmenes funcionan.
- Hay obstáculos móviles, iluminación, posprocesado y una muestra verificable de assets propios.
- GitHub, README, Itch.io y Canva están listos y accesibles antes de la entrega.

## 13. Decisiones abiertas de implementación

Ajustar tras probar: bindings exactos, fuerzas de vuelo, consumo de combustible, daño, duración del escudo, capacidad de reserva, número de enemigos, comportamiento de reintentos y balance. La selección definitiva de assets y audio está pendiente de investigación. El mínimo exacto de assets originales depende del criterio del profesor. Estas decisiones no requieren ampliar el alcance aprobado.
