# Reglas de Trabajo del Proyecto

Estas reglas son obligatorias para cualquier sesión futura de desarrollo o asistencia sobre este proyecto:

1. **Inspección previa obligatoria**: Antes de crear un script nuevo o proponer una mecánica, revisar primero `MAPA_CODIGO.md`, `Assets/Scripts/` y `SampleScene` para extender o modificar lo que ya existe en lugar de duplicar lógica.
2. **Respetar la arquitectura actual**:
   - **Enemigos**: Mantener la herencia basada en `EnemyBase` (`EnemyMelee`, `EnemyRanged`).
   - **Hechizos**: Mantener el sistema modular basado en `HechizoBase`, `GestorHechizos` y el sello alquímico (`SelloUnion` / `SelloAlquimico`).
   - **API de Unity 6+**: Usar `rb.linearVelocity` en lugar del obsoleto `rb.velocity`.
3. **Plan previo antes de cambios múltiples**: Antes de editar múltiples archivos, presentar primero un plan breve de **máximo 4 puntos** indicando qué archivos se tocarán y qué cambiará en cada uno.
4. **Eficiencia y concisión**: Mantener respuestas directas y evitar leer archivos que no sean necesarios para la tarea actual.
5. **Mantenimiento de `MAPA_CODIGO.md`**: Actualizar `MAPA_CODIGO.md` únicamente cuando se cree un script nuevo o se cambie la arquitectura de un sistema.
