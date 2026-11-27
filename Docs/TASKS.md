# TASKS.md — Rocket Boost: Escape Protocol

Entrega: lunes 30/11/2026. Plan de producción propuesto el miércoles 25/11, por la tarde. Ajustar a horas disponibles. No marcar una funcionalidad como terminada únicamente porque exista código. GDD: `Docs/GAME_DESIGN.md`.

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
- [x] Verificar el avance, los 500 puntos por nivel, la puntuación acumulada y el cierre de partida al ganar. Las transiciones 2 y 3 se probaron temporalmente con SampleScene y quedan pendientes los escenarios definitivos.
- [x] Revisar las capturas de menú principal, selección, pausa, opciones y victoria a 1920 × 1080 y 1280 × 800.
- [x] Generar y verificar el arranque de la build Windows de prueba con MainMenu como primera escena. La build registró cero errores y cuatro advertencias ya presentes en la build anterior.
- [x] Integrar en SampleScene el escudo de cinco segundos, sus dos recogibles y el HUD. Comprobados en Play Mode el bloqueo de daño, el reinicio de duración, el tiempo de juego, los 25 puntos y la limpieza al morir, aterrizar en meta y restaurar un checkpoint.
- [x] Vincular la puerta a la oleada de tres drones en SampleScene. Comprobados el contador de apariciones pendientes, el bloqueo físico hasta la apertura, el paso de la nave y la restauración de oleadas, puertas y recogibles sin repetir puntos ni eventos. La oleada se completó con nueve proyectiles reales del cargador inicial.
- [ ] Construir los niveles 2 y 3 reutilizando prefabs, obstáculos y sistemas; un checkpoint y meta por nivel, victoria final.
- [ ] Validar la transición entre las tres escenas y persistencia básica en build.
**Salida mínima:** tres niveles completables. Si hay retraso, acortar recorridos y reducir número de enemigos, no eliminar requisitos.

## Sábado 28 — P0: audio, arte, cierre funcional
- [x] Crear el prefab base de power-up y sus variantes propias de vida, combustible y munición con primitivas y materiales URP. Verificadas sus siluetas y colores desde la cámara de juego.
- [x] Crear la baliza original con primitivas y materiales URP. Verificados desde la cámara sus estados inactivo y activo y comprobada la reaparición en la plataforma.
- [x] Crear el prefab original de la puerta con primitivas, dos paneles y señalización roja y verde. Autoría registrada en `Docs/ASSETS.md`. Capturas del recogible, el escudo activo con HUD y ambos estados de la puerta revisadas desde la cámara de juego en [Recordings/Escudo-Puerta](../Recordings/Escudo-Puerta).
- [ ] Integrar recursos esenciales, iconos y música/FX seleccionados; registrar licencias y archivos realmente usados en `Docs/ASSETS.md`.
- [ ] Mejorar la estética del HUD manteniendo su distribución aprobada.
- [ ] Incorporar los iconos definitivos.
- [ ] Investigar la aparición magenta de la nave en las capturas automatizadas.
- [x] Integrar las opciones compartidas de volumen con porcentajes, valores predeterminados y persistencia comprobada entre sesiones de Play Mode.
- [ ] Conectar el AudioMixer y enrutar música y efectos a Master, Music y SFX.
- [ ] Iluminación y postprocesado por sector; revisar materiales y legibilidad. Completar audio secundario si hay margen.
- [ ] Añadir feedback visual y sonoro al recibir daño y un parpadeo suave durante los 0,75 s de invulnerabilidad.
- [ ] Ajustar controles, dificultad, suministro de recursos; probar la build completa.
**Salida mínima:** todos los requisitos funcionales del profesor. Congelar nuevas funcionalidades al terminar el día.

## Domingo 29 — P0: entrega y evidencias
- [ ] Probar build Windows fuera del Editor, desde menú hasta victoria; repetir muerte, continuar y cierre/reapertura para récord, máximo nivel, checkpoint y volumen.
- [ ] Corregir solo errores relevantes; revisar licencias de assets de clase y permiso de distribución de fuentes.
- [ ] Completar README, controles, autoría, requisitos y acceso del profesor al repositorio; publicar build en Itch.io.
- [ ] Grabar gameplay y clips de funcionalidades; preparar Canva (historia, controles, tres niveles, power-ups, oleadas, escudo/puerta, guardado, pausa, mixer y créditos).
**Salida mínima:** build descargable, README, enlaces y presentación listos.

## Lunes 30 — Entrega
- [ ] Comprobar enlaces GitHub, Itch.io y Canva, permisos de acceso y descarga en otro entorno si es posible. Entregar con margen.

## Criterio de cierre de una tarea
Implementación integrada, compilación verificada, prueba funcional pertinente, pasos manuales pendientes explícitos y cambios revisados por el usuario. Registrar fallos y no afirmar que una build o prueba funciona sin haberla ejecutado. Capturar clips cortos de cada funcionalidad conforme se completa.
