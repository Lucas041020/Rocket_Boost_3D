# AGENTS.md — Rocket Boost: Escape Protocol

## Contexto y fuentes
- Proyecto de clase Rocket_Boost_3D. Entrega: lunes 30 de noviembre de 2026. Priorizar una build Windows completa, estable y comprensible.
- Unity 6000.6.3f1, C#, URP, Input System, Cinemachine, DOTween, uGUI/TextMeshPro. Confirmar versiones reales en ProjectSettings/ProjectVersion.txt, Packages/manifest.json y packages-lock.json. No actualizar paquetes ni Editor sin autorización.
- Leer `Docs/GAME_DESIGN.md` antes de implementar una mecánica, `Docs/TASKS.md` para el orden de trabajo y `Docs/ASSET_RESEARCH.md` cuando se necesiten recursos artísticos o sonoros. Si faltan, avisar; no inventar requisitos. La selección de assets no sustituye las licencias originales. Consultar las fuentes oficiales de Unity 6000.6 y las versiones instaladas de paquetes para APIs dudosas.
- El GDD manda sobre las decisiones de diseño; los archivos locales y las comprobaciones reales mandan sobre el estado técnico. Si existe una contradicción que afecte al alcance, comunicarla.

## Forma de trabajar
1. Leer el encargo y comprobar `git status --short`, los scripts y referencias afectados. Identificar cambios locales y preservar el trabajo del usuario.
2. Explicar brevemente el plan y ejecutar únicamente la tarea solicitada. No hacer refactorizaciones globales, migraciones ni introducir dependencias innecesarias. Preferir componentes pequeños y reutilizar los scripts de clase.
3. Mantener nombres de clases y archivos coherentes; preservar campos serializados, GUID y `.meta` cuando se muevan assets. Usar el Editor/AssetDatabase o las operaciones oficiales de Unity para cambios en escenas y prefabs. Evitar editar YAML a mano si existe una alternativa; no crear componentes duplicados ni perder bindings o referencias del Inspector.
4. Usar Unity CLI/Pipeline cuando esté disponible; comprobar los comandos y el Editor seleccionado antes de ejecutarlos. No guardar modificaciones ajenas ni cerrar el Editor sin permiso. No afirmar que una prueba se ha realizado si no se ejecutó.
5. Comprobar compilación, consola y, cuando proceda, Play Mode, pruebas propias y build. Enumerar las verificaciones manuales que aún necesiten intervención del usuario.
6. Resumir en español: cambios, archivos, validaciones reales y resultado, riesgos o bloqueos, pasos manuales pendientes y qué tarea queda lista. Explicar brevemente las decisiones para que el estudiante pueda aprender. Actualizar `Docs/TASKS.md` solo con estados comprobados cuando se solicite.

## Límites
- No commits, pushes, cambios de rama, borrados de datos ni operaciones destructivas sin autorización explícita. No sobrescribir cambios locales. No modificar credenciales ni configuración ajena al encargo.
- Mantener los directorios de terceros (Autarca, Sci-Fi-Assets, Plugins) en su ubicación; no editar sus originales si un prefab variante o material propio resuelve la necesidad. No introducir assets de licencia desconocida. Registrar autor, fuente y licencia de los recursos utilizados en `Docs/ASSETS.md` cuando se incorporen.
- Usar `_Game` para recursos propios nuevos si existe esa estructura; no mover archivos existentes por estética. Cuando sea necesario moverlos, conservar sus `.meta` y comprobar referencias.
- No implementar características fuera del GDD, ni multijugador, stamina, sistemas de guardado complejos ni modelado avanzado.

## Reglas de integración
- Juego 2,5D en plano XY; preservar cámara lateral, controles, fuerzas y efectos de clase hasta validar el vuelo. No sustituir Input System ni Rigidbody por otro sistema sin justificación.
- Salud, combustible, cargador y reserva son recursos distintos. La recarga nunca genera munición gratis. Evitar daño repetido incontrolado y estados que impidan completar un nivel de forma injusta.
- Pooling: reinicializar estado y posición antes de activar cuando corresponda; limpiar temporizadores, velocidades y tweens al desactivar. Evitar recrear tweens de persecución cada frame. Implementar primero un dron funcional.
- Las puertas se abren solo después de destruir todos los enemigos previstos de su oleada, incluidos los aún no generados. El escudo es temporal y tiene señal visual/HUD. No duplicar premios de checkpoint ni permitir puntuación infinita por reintentos.
- Guardar récord, máximo nivel, checkpoint y volúmenes según el GDD; verificar cierre y reapertura de la build. La pausa debe afectar a la jugabilidad pero no bloquear la UI.
- HUD en español con Vida, Combustible y Munición (barra del cargador y valor numérico, reserva solo numérica). Valores iniciales y reglas de puntuación: consultar el GDD, no redefinirlos.

## Primer bloqueo conocido (verificar antes de actuar)
Auditoría del 24/11: `PlayerController` desconectado de `/Player` por GUID antiguo, corrección local de `CollisionManager` aún no consolidada en Git. Compilación local previa válida, Play Mode y build no comprobados. Revisar estado actual; restaurar referencia sin perder bindings, fuerzas, audio ni partículas. No asumir que otros hallazgos de la auditoría sigan vigentes.

## Validación visual
- Para tareas relacionadas con modelos, orientación, escala, iluminación o interfaces, la compilación correcta no constituye una validación suficiente.
- Inspeccionar las referencias visuales proporcionadas por el usuario.
- Comprobar el resultado desde la cámara real de juego.
- Cuando las herramientas disponibles lo permitan, capturar e inspeccionar el resultado visual antes de finalizar.
- Distinguir entre verificaciones técnicas y visuales.
- No modificar parámetros visuales previamente aprobados sin justificación.
