# TASKS.md — Rocket Boost: Escape Protocol

Entrega el jueves 03/12/2026 a las 08:00. El plan de producción original se propuso el miércoles 25/11. El diseño y los criterios del proyecto se recogen en el [GDD](GAME_DESIGN.md).

## Estado inicial
- [x] Auditoría estática de GitHub y auditoría local de solo lectura (24/11).
- [x] GDD v1.0 acordado.
- [x] Investigación de assets recibida (selección propuesta; integración y licencias existentes pendientes).
- [ ] Incorporar documentación al repositorio y verificar el estado local actual.

## Miércoles 25 — P0: recuperar la base jugable
- [ ] Revisar cambios locales, referencias, paquetes y material antes de consolidar una base estable.
- [ ] Restaurar `PlayerController` en `/Player` conservando bindings, fuerzas, partículas y audio; confirmar corrección de `CollisionManager` y ausencia de referencias perdidas del jugador.
- [ ] Compilar y probar despegue, giro, disparo y recarga existentes en Play Mode; documentar fallos reales.
- [ ] Conservar escena original y preparar una primera zona jugable.
- [x] Integrar y verificar en SampleScene vida, curación, daño por obstáculos, derrota con reinicio y victoria por aterrizaje.
**Salida mínima:** nave controlable, sin errores bloqueantes de compilación ni referencias del controlador perdidas. Hacer commit de la base validada con autorización.

## Jueves 26 — P0: vertical slice y sistemas principales
- [x] Integrar y verificar en SampleScene el combustible y la munición con reserva, incluida la restauración al reiniciar.
- [x] Verificar daño de proyectiles y filtrado de impactos, incluidos los proyectiles rápidos.
- [x] Integrar y verificar el dron, el daño por contacto con invulnerabilidad compartida, la oleada de tres drones y su reinicio seguro.
- [x] Verificar giro visual del dron, áreas de combate con aparición aleatoria y reintento, y daño sostenido con invulnerabilidad compartida.
- [x] Integrar en SampleScene los power-ups de vida, combustible y reserva de munición, con nueve instancias. Verificados en Play Mode los límites, la exclusividad, la recogida única, la conservación si el recurso está lleno y el reinicio tras morir. Comprobado el espacio para la nave alrededor de los nueve recogibles durante un ciclo de los obstáculos móviles.
- [x] Integrar el HUD de sector y recursos, con espacio para puntuación, escudo y oleadas. Verificados los eventos de recursos, disparo, recarga y reinicio. Capturas de Game View revisadas a 1920 × 1080 y 1280 × 800.
- [x] Integrar puntuación, récord, checkpoint persistente y máximo nivel. Verificados en Play Mode los cinco valores del GDD, el marcador y el aviso del HUD, la restauración de recursos y oleada, las penalizaciones acumuladas, el desbloqueo y la conservación del récord al iniciar una nueva partida.
- [x] Verificar la persistencia del checkpoint, los recursos, la puntuación, el récord y el máximo nivel en dos procesos independientes de una build de prueba de Windows.
- [ ] Probar recorrido inicial de principio a fin y generar build temprana Windows si es viable.
**Salida mínima:** primer nivel jugable con combate, recursos y victoria/derrota. No pasar a decorado complejo antes de cerrar la mecánica.

## Viernes 27 — P0: progresión y niveles
- [x] Crear MainMenu con récord, historia, créditos, confirmaciones, selección de nivel y Continuar. Verificados en Play Mode el regreso desde pausa, la restauración de checkpoint y la distinción entre bloqueo y escenario pendiente.
- [x] Verificar el submenú de nivel y sus confirmaciones con un guardado aislado. Comprobados la primera ejecución, la cancelación, la restauración del checkpoint y sus entidades, el reinicio con puntuación de entrada desde el menú y la pausa, y la sustitución de un guardado al iniciar otro nivel simulado con SampleScene. Verificados el récord, los desbloqueos y los volúmenes entre sesiones. Capturas revisadas en [Recordings/Seleccion-de-nivel](../Recordings/Seleccion-de-nivel).
- [x] Integrar el prefab de pausa con Esc, navegación, opciones y reinicio. Verificados la detención de física, entrada, obstáculos, proyectiles, oleadas y escudo, y el reinicio con recursos iniciales y puntuación de entrada al nivel.
- [x] Verificar en Play Mode el avance entre las tres escenas definitivas, los 500 puntos por nivel, la puntuación acumulada, los recursos iniciales de cada sector y el cierre de la partida al ganar.
- [x] Revisar las capturas de menú principal, selección, pausa, opciones y victoria a 1920 × 1080 y 1280 × 800.
- [x] Generar y verificar el arranque de la build Windows de prueba con MainMenu como primera escena. La build registró cero errores y cuatro advertencias ya presentes en la build anterior.
- [x] Integrar en SampleScene el escudo de cinco segundos, sus dos recogibles y el HUD. Comprobados en Play Mode el bloqueo de daño, el reinicio de duración, el tiempo de juego, los 25 puntos y la limpieza al morir, aterrizar en meta y restaurar un checkpoint.
- [x] Vincular la puerta a la oleada de tres drones en SampleScene. Comprobados el contador de apariciones pendientes, el bloqueo físico hasta la apertura, el paso de la nave y la restauración de oleadas, puertas y recogibles sin repetir puntos ni eventos. La oleada se completó con nueve proyectiles reales del cargador inicial.
- [x] Construir Research Outpost, Industrial Sector y Extraction Point con los prefabs y sistemas existentes. Cada escena tiene un checkpoint y una meta. El combate del primer sector es opcional y las puertas obligatorias de los otros dos están vinculadas a oleadas distintas.
- [x] Completar la campaña desde MainMenu en Play Mode con entradas de vuelo y aterrizajes físicos. Comprobados el recorrido sin combatir en Research Outpost, el reinicio desde pausa, la reaparición desde un checkpoint y la selección directa de un nivel desbloqueado. La primera pasada asistió los combates.
- [x] Continuar desde el checkpoint de Extraction Point con la primera oleada y su puerta completadas y la segunda pendiente. En una prueba focalizada desde posiciones de tiro controladas, destruir los cuatro drones finales con doce impactos de proyectiles y verificar el bloqueo, la apertura, el paso con propulsión, el aterrizaje y el regreso al menú. Victoria, puntuación y récord de 3.800 en el perfil aislado.
- [x] Revisar las capturas a 1920 × 1080 desde la cámara de juego de las salidas, los obstáculos, los checkpoints, las arenas, las puertas, las metas y la victoria. [Capturas de campaña](../Recordings/Campaign)
- [x] Generar y arrancar la build Windows de campaña en un perfil aislado. Verificados MainMenu como primera escena, los tres sectores en orden y la exclusión de SampleScene. El informe de `Builds/CampaignQA/build-report.txt` registra cero errores y tres advertencias preexistentes de shaders. El recorrido completo y la persistencia entre procesos Windows quedan para la prueba manual.
**Salida mínima:** tres niveles completables. Si hay retraso, acortar recorridos y reducir número de enemigos, no eliminar requisitos.

## Sábado 28 — P0: audio, arte, cierre funcional
- [x] Crear el prefab base de power-up y sus variantes propias de vida, combustible y munición con primitivas y materiales URP. Verificadas sus siluetas y colores desde la cámara de juego.
- [x] Crear la baliza original con primitivas y materiales URP. Verificados desde la cámara sus estados inactivo y activo y comprobada la reaparición en la plataforma.
- [x] Crear el prefab original de la puerta con primitivas, dos paneles y señalización roja y verde. Autoría registrada en `Docs/ASSETS.md`. Capturas del recogible, el escudo activo con HUD y ambos estados de la puerta revisadas desde la cámara de juego en [Recordings/Escudo-Puerta](../Recordings/Escudo-Puerta).
- [x] Integrar los siete efectos y las dos pistas de música seleccionadas y registrar sus fuentes y licencias en `Docs/ASSETS.md`. Verificados en Play Mode los eventos de disparo, daño, recogida, checkpoint, escudo, puerta, interfaz, propulsión, explosión y aterrizaje.
- [ ] Mejorar la estética del HUD manteniendo su distribución aprobada.
- [ ] Incorporar los iconos definitivos.
- [x] Identificar y corregir el magenta de la nave. Tres ranuras vacías en dos renderizadores se rellenaron con materiales URP propios en las tres escenas de campaña. La sonda Windows reprodujo el magenta de SampleScene y confirmó la corrección en Research Outpost. [Antes](../Recordings/Campaign/Windows-Muestra.png) · [después](../Recordings/Campaign/Windows-Campana.png)
- [x] Integrar las opciones compartidas de volumen con porcentajes, valores predeterminados y persistencia comprobada entre sesiones de Play Mode.
- [x] Integrar la pantalla completa sin bordes en las opciones compartidas. La build temporal de Windows arrancó a 1920 × 1080, cambió a ventana de 1280 × 720, mantuvo la elección al reabrirse y volvió a pantalla completa desde la pausa y con **Restaurar valores**. En Play Mode se revisaron las opciones y el HUD a 1920 × 1080 y 1366 × 768. [Capturas de los ajustes](../Recordings/Ajustes-Pantalla)
- [x] Ajustar los drones de campaña a 12 unidades de detección y 16 de persecución. En Play Mode se verificaron la detección, el retorno, la orientación, el daño por contacto y la contención del collider en las cuatro arenas. También se comprobó que el pool reutiliza el dron con los límites de la segunda oleada de Extraction Point.
- [x] Separar el área de aparición del área de combate y distinguirlas con Gizmos. En las cuatro arenas se verificaron el contacto con la nave apoyada, el retorno al salir por un lado o por arriba, la orientación al volver, el margen de reentrada y la conservación de la vida del dron y los contadores de la oleada.
- [x] Activar la persecución de todos los drones de la arena desde cualquier distancia dentro del área de combate. En Play Mode, todos los drones de las cuatro oleadas retomaron la persecución desde la esquina opuesta, a 25 unidades o más. Se verificaron el retorno, el margen de 0,25 unidades, el contacto en el suelo, la conservación de la vida y del progreso de oleada, y los rangos de respaldo al reutilizar un dron sin área.
- [x] Diferenciar los drones por sector con Green Drone, Blue Drone y Red Drone. Reproducido en Play Mode el fallo al asignar el prefab artístico rojo sin `FlyingEnemy`. Verificados con Unity CLI los 14 drones (3 + 4 + 3 + 4), las capturas desde la cámara de juego de las cuatro arenas, la persecución, el retorno, el margen de reentrada, el contacto en el suelo, los impactos de proyectil y los 100 puntos por baja. Las tres puertas se abrieron tras completar sus respectivas oleadas. La segunda arena de Extraction Point reutilizó tres instancias del pool y volvió a generar drones rojos al restaurar el checkpoint, con la primera puerta abierta.
- [x] Conectar el AudioMixer a las opciones del menú y de pausa. Verificados Master, Music y SFX por separado, el silencio a 0 % en la salida de audio, los valores 100/70/85 % tras restaurar y la aplicación de la preferencia al reiniciar Play Mode. Una fuente mantiene la pista de partida entre sectores y durante la pausa, mientras se detienen los efectos de juego.
- [ ] Iluminación y postprocesado por sector; revisar materiales y legibilidad. Completar audio secundario si hay margen.
- [x] Añadir sonido y destello rojo al daño efectivo y un parpadeo suave durante los 0,75 s de invulnerabilidad. Verificados el bloqueo por escudo, la protección entre impactos y la limpieza al expirar, morir, ganar y restaurar la posición del checkpoint. [Capturas desde la cámara de juego](../Recordings/Audio-y-Dano)
- [ ] Ajustar controles, dificultad, suministro de recursos; probar la build completa.
**Salida mínima:** todos los requisitos funcionales del profesor. Congelar nuevas funcionalidades al terminar el día.

## Domingo 29 — P0: entrega y evidencias
- [x] Probar la campaña completa en Windows Release fuera del Editor. El usuario comunicó que llegó a la victoria. Su confirmación no desglosa pruebas de guardado y reapertura de esta build.
- [x] Cerrar los P0 de auditoría según confirmación del usuario. El cierre registra su confirmación y mantiene el registro de licencias de los recursos.
- [x] Preparar el [README](../README.md) con los controles, requisitos y guía de juego.
- [ ] Completar el nombre de autoría y el acceso del profesor al repositorio. Publicar la build en Itch.io.
- [ ] Grabar gameplay y clips de funcionalidades; preparar Canva (historia, controles, tres niveles, power-ups, oleadas, escudo/puerta, guardado, pausa, mixer y créditos).
**Salida mínima:** build descargable, README, enlaces y presentación listos.

## Jueves 3 de diciembre — Auditoría y entrega
- [x] Verificar un punto de recuperación y reorganizar los recursos y scripts del proyecto en `_Game`. Comparados los 373 GUID y los `.meta` antes y después. Se conserva SampleScene en `Scenes/Tests`.
- [x] Auditar escenas, prefabs, materiales y dependencias. Corregida una ranura vacía en Industrial Sector e incorporados créditos de las fuentes verificadas. Puestas a prueba las cuatro oleadas, puertas, checkpoint, selección, recursos, pausa, opciones y victoria en Play Mode con posiciones asistidas. [Auditoría técnica](TECHNICAL_AUDIT.md)
- [x] Generar una candidata Windows Release con las cuatro escenas de campaña. Arranque del ejecutable verificado a 1920 × 1080 sin bordes, con 0 errores y 4 advertencias de build. Ubicación local `Builds/ReleaseCandidate-20261203`.
- [x] Probar el comportamiento fuera del mapa. La caída continúa sin recuperación automática en los tres niveles cuando se coloca la nave por debajo y fuera del suelo.
- [x] Registrar la validación manual comunicada por el usuario y el cierre de P0. Se aceptan los pendientes P1 y P2 del [informe técnico](TECHNICAL_AUDIT.md).
- [x] Empaquetar la Release validada en `Builds/RocketBoost_EscapeProtocol_Windows.zip`. Verificados los 212 archivos contra la carpeta de la build, el CRC y las cuatro escenas.
- [ ] Comprobar enlaces GitHub, Itch.io y Canva, permisos de acceso y descarga en otro entorno si es posible. Entregar con margen.

## Criterio de cierre de una tarea
Implementación integrada, compilación verificada, prueba funcional pertinente, pasos manuales pendientes explícitos y cambios revisados por el usuario. Registrar fallos y no afirmar que una build o prueba funciona sin haberla ejecutado. Capturar clips cortos de cada funcionalidad conforme se completa.
