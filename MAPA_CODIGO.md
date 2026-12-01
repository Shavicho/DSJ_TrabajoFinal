# Mapa de Código — ProyectoFinal

Índice conciso de todos los scripts en `Assets/Scripts/` y la jerarquía principal de `SampleScene`.

---

## 1. Generación Procedural
- **`Assets/Scripts/GeneradorNivel.cs`** — Genera el nivel procedural (salas + laberinto), construye paredes/suelo, hornea el `NavMeshSurface`, posiciona al jugador, instancia 4 puertas brillantes de progresión por piso y spawnea enemigos escalados y rutas de patrulla.
  - *Refs/Vars clave*: `prefabPared`, `suelo`, `navMeshSurface`, `jugador`, `filas`, `cols`, `tamanoCelda`, `alturaPared`, `prefabsEnemigos`, `cantidadEnemigos`, `maxEnemigosEnEscena`, `pisoActual`, `prefabPuerta`, `MultVidaBaseAcumulado`, `MultDanoBaseAcumulado`, `ProxIncrementoVidaBase`, `ProxIncrementoDanoBase`, `cantidadPatrullas`, `enemigosPorPatrulla`, `salasPorRuta`, `separacionWaypoints`, `margenPared`.
  - *Métodos públicos*: `AvanzarAlSiguientePiso(PortalPuerta puertaElegida)`.
- **`Assets/Scripts/PortalPuerta.cs`** — Puerta brillante emisiva (URP + `Point Light` + `Collider` trigger) con `TipoModificadorPuerta` (`MasVida`, `MasDano`, `MasEnemigos`, `MasVelocidad`) y multiplicadores temporales de piso; abre `PortalConfirmUI` al entrar o hacer clic a menos de `4f` metros.
  - *Refs/Vars clave*: `tipoModificador`, `tituloModificador`, `descripcionModificador`, `multVidaTemp`, `multDanoTemp`, `multCantidadTemp`, `multVelocidadTemp`, `colorBrillo`, `distanciaMaximaClick`.
  - *Métodos públicos*: `Configurar(TipoModificadorPuerta tipo, GeneradorNivel gen)`.
- **`Assets/Scripts/WaypointGizmo.cs`** — Dibuja gizmos verdes (esfera y línea hacia `siguiente`) en la vista Scene para visualizar rutas de patrulla.
  - *Refs/Vars clave*: `siguiente`.
  - *Métodos públicos*: Ninguno.

## 2. Enemigos e IA
- **`Assets/Scripts/EnemyBase.cs`** *(abstracta)* — Base de IA y movimiento para enemigos con máquina de estados (`IDLE`, `WANDER`, `SEEK`, `PATROL`), steering behaviors (`SeekArrive`, `Wander`, `Patrullar`), selección dinámica de objetivo (`objetivoActual`: `MinionHealth` más cercano en `detectionRadius` o `player`) y uso de `rb.linearVelocity`.
  - *Refs/Vars clave*: `player`, `objetivoActual`, `objetivoMinion`, `animator`, `rb`, `playerStats`, `currentState`, `detectionRadius`, `slowRadius`, `loseRadius`, `damageAmount`, `damageRadius`, `damageCooldown`, `waypoints`.
  - *Métodos públicos*: `Inicializar(Transform targetJugador)`, `AsignarRuta(Transform[] puntos, int indiceInicial = 0)`, `AplicarMultiplicadoresCombate(float multDano, float multVelocidad)`.
- **`Assets/Scripts/EnemyMelee.cs`** *(hereda de `EnemyBase`)* — Enemigo cuerpo a cuerpo que inflige daño directo a `MinionHealth` (si `objetivoMinion` está activo) o `PlayerStats` cuando está en `damageRadius` sin detener su persecución.
  - *Refs/Vars clave*: Hereda configuración de `EnemyBase`; dispara trigger `"Atacar"` en `animator`.
  - *Métodos públicos*: Ninguno (sobrescribe `RealizarAtaque`, `DebeDetenerseParaAtacar`).
- **`Assets/Scripts/EnemyRanged.cs`** *(hereda de `EnemyBase`)* — Enemigo a distancia (mago) que se detiene al entrar en `damageRadius` y dispara `prefabProyectil` hacia `objetivoActual` (`MinionHealth` o `player`).
  - *Refs/Vars clave*: `prefabProyectil`, `puntoDisparo`.
  - *Métodos públicos*: Ninguno (sobrescribe `RealizarAtaque`, `DebeDetenerseParaAtacar`).
- **`Assets/Scripts/EnemyHealth.cs`** — Gestiona la vida del enemigo; al recibir daño fuerza el estado `SEEK` en `EnemyBase` y destruye el GameObject al llegar a 0.
  - *Refs/Vars clave*: `maxHealth`, `guardScript` (`EnemyBase`).
  - *Métodos públicos*: `TakeDamage(float amount)`, `AplicarMultiplicadorVida(float multVida)`.

## 3. Jugador, Cámara y Combate
- **`Assets/Scripts/ClickToMove.cs`** — Mueve al jugador mediante `NavMeshAgent` haciendo raycast al `groundLayer` con clic o manteniendo presionado (ignora clics sobre UI).
  - *Refs/Vars clave*: `mainCamera`, `groundLayer`, `holdMoveInterval`, `agent`.
  - *Métodos públicos*: Ninguno.
- **`Assets/Scripts/CameraRigFollow.cs`** — Sigue suavemente (`Lerp`) la posición X/Z del `target` manteniendo la altura Y del rig.
  - *Refs/Vars clave*: `target`, `smoothSpeed`.
  - *Métodos públicos*: Ninguno.
- **`Assets/Scripts/PlayerStats.cs`** — Administra vida y maná del jugador y actualiza las barras de UI (`healthFillImage`, `manaFillImage`).
  - *Refs/Vars clave*: `maxHealth`, `maxMana`, `healthFillImage`, `manaFillImage`, `CurrentHealth`, `CurrentMana`.
  - *Métodos públicos*: `TakeDamage(float amount)`, `Heal(float amount)`, `TrySpendMana(float amount)`, `RestoreMana(float amount)`, `RestaurarEstado(float vida, float mana)`.
- **`Assets/Scripts/PotionUse.cs`** — Permite consumir pociones de vida (`Alpha1`) y maná (`Alpha2`) si la UI está cerrada (`!GameInputState.IsUIOpen`).
  - *Refs/Vars clave*: `playerStats`, `healthPotionAmount`, `healthPotionCount`, `manaPotionAmount`, `manaPotionCount`, `HealthPotionCount`, `ManaPotionCount`.
  - *Métodos públicos*: `RestaurarPociones(int vida, int mana)`.

## 4. Sistema Modular de Hechizos
- **`Assets/Scripts/hechizos/GestorHechizos.cs`** — Lee las hojas `SelloUnion`, detecta su `tecla` asignada, calcula los modificadores filtrados por tags, valida cooldown efectivo y maná, y ejecuta el `HechizoBase` correspondiente aplicando modificadores (incluyendo `vidaExtra`, `velocidadAtaqueExtra` y `reduccionCooldownExtra`).
  - *Refs/Vars clave*: `playerStats`, `hojas` (`SelloUnion[]`), `Hojas`, `hechizos` (`HechizoBase[]`).
  - *Métodos públicos*: `ObtenerHechizo(AtributosCarta.TipoEfecto efecto)`.
- **`Assets/Scripts/hechizos/HechizoBase.cs`** *(abstracta)* — Clase base para hechizos; provee raycast al suelo (`GetMouseWorldPoint`), rotación del `visualModel`, cálculo de cooldown efectivo (`ObtenerCooldownEfectivo`) y propiedades `Efecto`, `BaseDamage`, `ManaCost`, `Cooldown`.
  - *Refs/Vars clave*: `mainCamera`, `groundLayer`, `visualModel`, `baseDamage`, `manaCost`, `cooldown`, `CooldownMinimoSeguro`.
  - *Métodos públicos*: `Lanzar(float danoExtra, int proyectilesExtra)` *(abstracto)*, `Lanzar(float danoExtra, int proyectilesExtra, float vidaExtra, float velocidadAtaqueExtra)` *(virtual)*, `ObtenerCooldownEfectivo(float reduccionCooldownExtra)`, `Efecto`, `BaseDamage`, `ManaCost`, `Cooldown`.
- **`Assets/Scripts/FireballSkill.cs`** *(hereda de `HechizoBase`)* — Lanza uno o varios proyectiles rectilíneos (`Projectile`) en abanico hacia la posición del cursor.
  - *Refs/Vars clave*: `projectilePrefab`.
  - *Métodos públicos*: `Efecto` (`TipoEfecto.BolaDeFuego`), `Lanzar(float danoExtra, int proyectilesExtra)`.
- **`Assets/Scripts/Projectile.cs`** — Proyectil lineal usado por `FireballSkill` y `EnemyRanged`; detecta colisiones por tag (`Enemy`, `Player`, `Pared`), layer `"Paredes"` o componente `MinionHealth` (para proyectiles enemigos).
  - *Refs/Vars clave*: `damage`, `speed`, `lifeTime`.
  - *Métodos públicos*: `Init(Vector3 dir, float dmg, bool isEnemy = false)`.
- **`Assets/Scripts/PiroclastoSkill.cs`** *(hereda de `HechizoBase`)* — Lanza uno o varios fragmentos parabólicos (`PiroclastoProyectil`) hacia el cursor validando alcance máximo, NavMesh y paredes.
  - *Refs/Vars clave*: `prefabProyectil`, `radioDano`, `alcanceMaximo`, `tiempoVuelo`, `tiempoVueloMin`, `alturaLanzamiento`, `dispersionFragmentos`, `capaParedes`.
  - *Métodos públicos*: `Efecto` (`TipoEfecto.Piroclasto`), `Lanzar(float danoExtra, int proyectilesExtra)`.
- **`Assets/Scripts/hechizos/PiroclastoProyectil.cs`** — Controla la trayectoria balística (`Gravedad = 9.81f`), el indicador de impacto en el suelo y el daño en área al explotar.
  - *Refs/Vars clave*: `Gravedad`, `anillo`, `relleno`.
  - *Métodos públicos*: `Init(Vector3 posInicial, Vector3 velInicial, float alturaDelSuelo, float danoImpacto, float radioImpacto)`.
- **`Assets/Scripts/hechizos/InvocarZombieSkill.cs`** *(hereda de `HechizoBase`)* — Invoca 1 zombie por pulsación cerca del jugador (validando que no haya pared) hasta un límite de `Mathf.Clamp(5 + proyectilesExtra, 1, 10)` (reciclando al zombi más antiguo vía `Die()` al alcanzar el límite), aplicando bonos de daño, vida y velocidad de ataque.
  - *Refs/Vars clave*: `zombiePrefab`, `flockManager`, `capaParedes`, `vidaBase`, `cooldownAtaqueBase`, `cooldownAtaqueMinimo`, `distanciaSpawn`, `radioValidacionSpawn`, `limiteBase`, `limiteMaximoAbsoluto`.
  - *Métodos públicos*: `Efecto` (`TipoEfecto.InvocarZombie`), `Lanzar(float, int)`, `Lanzar(float, int, float, float)`.
- **`Assets/Scripts/hechizos/MinionFlockManager.cs`** — Administra la lista dinámica de `ZombieFlockUnit` vivos, limpia referencias destruidas, permite obtener el zombi más antiguo y expone radios y pesos de Flocking en el Inspector.
  - *Refs/Vars clave*: `cohesionDistance`, `avoidanceDistance`, `alignmentDistance`, `obstacleDistance`, `cohesionWeight`, `avoidanceWeight`, `alignmentWeight`, `obstacleWeight`, `followTargetWeight`, `obstacleLayer`, `ZombiesVivos`, `CantidadVivos`.
  - *Métodos públicos*: `RegistrarZombie(ZombieFlockUnit zombie)`, `DesregistrarZombie(ZombieFlockUnit zombie)`, `ObtenerZombieMasAntiguo()`.
- **`Assets/Scripts/hechizos/ZombieFlockUnit.cs`** — Implementa Flocking en el plano XZ (Cohesión, Separación, Alineamiento y evitación de `Paredes` con abanico de 5 raycasts `-35°..+35°`) usando `rb.linearVelocity`; incluye correa de retorno al jugador (`maxPlayerLeashDistance`/`returnToPlayerDistance`) y ataque cuerpo a cuerpo sobre el `EnemyHealth` más cercano con línea de visión (`Physics.Linecast` contra `obstacleLayer`).
  - *Refs/Vars clave*: `maxSpeed`, `maxForce`, `playerFollowStopRadius`, `maxPlayerLeashDistance`, `returnToPlayerDistance`, `enemyDetectionRadius`, `attackRange`, `attackDamage`, `attackCooldown`, `minAttackCooldown`, `Velocity`.
  - *Métodos públicos*: `Configurar(Transform playerTransform, MinionFlockManager flockManager, float damage, float cooldown)`.
- **`Assets/Scripts/hechizos/MinionHealth.cs`** — Gestiona la vida (`maxHealth`, `currentHealth`) del zombie invocado y notifica a `MinionFlockManager` al morir (`Die()`).
  - *Refs/Vars clave*: `maxHealth`, `MaxHealth`, `CurrentHealth`, `IsDead`.
  - *Métodos públicos*: `Configurar(float vidaMaxima, MinionFlockManager flockManager)`, `TakeDamage(float amount)`, `Die()`.

## 5. Cartas y Sello Alquímico
- **`Assets/Scripts/AtributosCarta.cs`** — Define los datos de una carta UI: `nombreCarta`, `descripcion`, `TipoDeCarta` (`HechizoBase`, `Modificador`), `TipoEfecto` (`BolaDeFuego`, `Rayo`, `Multiproyectil`, `DanoAumentado`, `Piroclasto`, `InvocarZombie`), `TagCarta` (`General`, `Fuego`, `Proyectil`, `Invocacion`, `Area`), tags de compatibilidad y bonos.
  - *Refs/Vars clave*: `nombreCarta`, `descripcion`, `tipo`, `efecto`, `tagsPropios`, `tagsRequeridos`, `dañoExtra`, `proyectilesExtra`, `vidaExtra`, `velocidadAtaqueExtra`, `reduccionCooldownExtra`.
  - *Métodos públicos*: Ninguno.
- **`Assets/Scripts/SelloUnion.cs`** — Representa una hoja del sello alquímico (`tecla`, `desbloqueada`, `todosLosSlots`), identifica el hechizo base y suma los modificadores equipados filtrándolos por compatibilidad de tags (`tagsRequeridos` vs `tagsPropios`).
  - *Refs/Vars clave*: `tecla`, `desbloqueada`, `todosLosSlots`.
  - *Métodos públicos*: `ObtenerHechizoBase()`, `CalcularModificadores(out float dañoExtraTotal, out int proyectilesExtraTotal)`, `CalcularModificadores(out float dañoExtraTotal, out int proyectilesExtraTotal, out float vidaExtraTotal, out float velocidadAtaqueExtraTotal)`, `CalcularModificadores(out float dañoExtraTotal, out int proyectilesExtraTotal, out float vidaExtraTotal, out float velocidadAtaqueExtraTotal, out float reduccionCooldownExtraTotal)`.
- **`Assets/Scripts/SelloTabsUI.cs`** — Controla las 4 pestañas (`Sello I [Q]`..`Sello IV [R]`) dentro de `Hoja_Principal`, alternando qué `Sello_X` está visible y resaltando la pestaña activa.
  - *Refs/Vars clave*: `sellos` (`SelloUnion[]`), `botonesTab` (`Button[]`), `colorTabActivo`, `colorTabInactivo`.
  - *Métodos públicos*: `SeleccionarSello(int indice)`.
- **`Assets/Scripts/CartaArrastrable.cs`** — Gestiona el drag & drop de cartas (`IBeginDragHandler`, `IDragHandler`, `IEndDragHandler`), cambia su sprite/tamaño entre inventario y sello, y muestra/oculta `CartaTooltipUI` mediante `IPointerEnterHandler`/`IPointerExitHandler`.
  - *Refs/Vars clave*: `imagenRectangular`, `imagenCircular`, `padreOriginal`.
  - *Métodos públicos*: `OnPointerEnter`, `OnPointerExit`, `OnBeginDrag`, `OnDrag`, `OnEndDrag`, `CambiarApariencia(bool enSello, Vector2 tamañoSlot)`.
- **`Assets/Scripts/CartaTooltipUI.cs`** — Panel oscuro flotante en `Canvas` que muestra vista ampliada de `imagenRectangular`, título, tipo, tags, descripción y estadísticas formateadas al pasar el cursor sobre una carta.
  - *Refs/Vars clave*: `Instance` *(estática)*.
  - *Métodos públicos*: `ObtenerOInstanciar(Transform canvasTransform = null)`, `Mostrar(AtributosCarta atributos, Sprite spriteCarta, CartaArrastrable origen, Vector2 screenPos)`, `Ocultar(CartaArrastrable origen = null)`.
- **`Assets/Scripts/SlotCarta.cs`** — Receptor (`IDropHandler`) para slots de sello (`esSlotDeSello = true`, máx. 1 carta) o de inventario (`esSlotDeSello = false`).
  - *Refs/Vars clave*: `esSlotDeSello`.
  - *Métodos públicos*: `OnDrop(PointerEventData eventData)`.

## 6. UI, Estado de Entrada y Pruebas
- **`Assets/Scripts/BarraHabilidadesHUD.cs`** — Lee las 4 hojas (`Sello_1`..`Sello_4`) de `GestorHechizos` y actualiza los 4 huecos de habilidades en `HUD_Group` (`iconoCarta` con `imagenRectangular` y `textoTecla` `Q`/`W`/`E`/`R`, ocultando el icono si la hoja está vacía).
  - *Refs/Vars clave*: `gestorHechizos`, `huecos` (`HuecoHabilidadUI[]`).
  - *Métodos públicos*: `ActualizarBarra()`.
- **`Assets/Scripts/GameInputState.cs`** *(static)* — Bandera global `IsUIOpen` consultada por `GestorHechizos` y `PotionUse` para bloquear acciones cuando la UI está abierta.
  - *Refs/Vars clave*: `IsUIOpen`.
  - *Métodos públicos*: Ninguno.
- **`Assets/Scripts/InventoryToggle.cs`** — Alterna `inventoryPanel` y `hudGroup` al presionar `KeyCode.I` (ignora la entrada si `PauseMenuController.IsPaused` está activo) y sincroniza `GameInputState.IsUIOpen`.
  - *Refs/Vars clave*: `inventoryPanel`, `hudGroup`.
  - *Métodos públicos*: Ninguno.
- **`Assets/Scripts/MainMenuController.cs`** — Controla el menú inicial (`MainMenu`): inicia nueva partida o carga partida guardada (`SaveSystem.CargarAlIniciar`) en `SampleScene`, habilita `loadGameButton` si `SaveSystem.ExisteGuardado()` y gestiona la salida (`Application.Quit`).
  - *Refs/Vars clave*: `gameSceneName`, `loadGameButton`.
  - *Métodos públicos*: `NuevaPartida()`, `CargarPartida()`, `Salir()`.
- **`Assets/Scripts/PauseMenuController.cs`** — Controla el menú de pausa (`SampleScene`) con `KeyCode.Escape`, pausa `Time.timeScale` (`0f`/`1f`), actualiza `GameInputState.IsUIOpen`, guarda/carga partida con `SaveSystem` (habilitando `loadGameButton` si existe guardado) y permite volver a `MainMenu`.
  - *Refs/Vars clave*: `IsPaused` *(estática)*, `pauseMenuPanel`, `inventoryPanel`, `loadGameButton`, `mainMenuSceneName`, `gameSceneName`.
  - *Métodos públicos*: `Pausar()`, `Reanudar()`, `GuardarPartida()`, `CargarPartida()`, `VolverAlMenu()`.
- **`Assets/Scripts/PortalConfirmUI.cs`** — Construye y gestiona en el `Canvas` el modal oscuro de confirmación para avanzar de piso (título, escalado permanente, modificador temporal y botones **Entrar**/**Cancelar** bloqueando con `GameInputState.IsUIOpen`) y el indicador HUD `"Piso X"` en la esquina superior izquierda dentro de `HUD_Group`.
  - *Refs/Vars clave*: `Instance` *(estática)*, `panelModal`, `textoTitulo`, `textoEscaladoPermanente`, `textoModificadorTemporal`, `botonEntrar`, `botonCancelar`, `textoHudPiso`.
  - *Métodos públicos*: `ObtenerOInstanciar()`, `Mostrar(PortalPuerta puerta, GeneradorNivel generador)`, `Cerrar()`, `ActualizarTextoPiso(int piso)`.
- **`Assets/Scripts/SaveSystem.cs`** *(static + `SaveData`)* — Sistema de guardado y carga en JSON (`Application.persistentDataPath + "/savegame.json"`) mediante `JsonUtility` para semilla del mapa, posición del jugador, vida, maná y pociones.
  - *Refs/Vars clave*: `CargarAlIniciar` *(estática)*; `SaveData` (`seedMapa`, `posX`, `posY`, `posZ`, `vidaActual`, `manaActual`, `pocionesVida`, `pocionesMana`).
  - *Métodos públicos*: `Guardar(SaveData data)`, `Cargar()`, `ExisteGuardado()`.
- **`Assets/Scripts/Prueba.cs`** — Script de prueba en loop que reduce periódicamente `healthFillImage` y `manaFillImage` hasta 0 y los reinicia.
  - *Refs/Vars clave*: `healthFillImage`, `manaFillImage`, `maxHealth`, `maxMana`, `decreaseAmount`, `decreaseInterval`.
  - *Métodos públicos*: Ninguno.

---

## Jerarquía Principal de `SampleScene` (`Assets/Scenes/SampleScene.unity`)
17 objetos raíz:
- **Entorno y nivel**: `Directional Light`, `Global Volume`, `Terreno` *(activo)*, `Piso`, `Terreno` `[inactivo]` (contiene `Piso`, `pared`, `Campo`).
- **Jugador y cámara**: `Personaje` `(Tag: Player)` (hijos: `Personaje`, `Spot Light` `[inactivo]`, `Point Light`), `CameraRig` (hijo: `Main Camera`).
- **UI**: `Canvas` (componente `PauseMenuController`; contenedores: `TestBarsDecay` `[inactivo]`, `Inventario` → `Hoja_Principal` (`SelloTabsUI`) → `Tabs_Sellos` + `Sello_1`..`Sello_4` + `Malla_Inventario_Cartas`, `InventoryPanel` `[inactivo]`, `HUD_Group` (`BarraHabilidadesHUD`, contiene `HUD_bar` → `Habilidades_HUD` → `Hueco_Habilidad_1`..`Hueco_Habilidad_4`), `InventoryManager`, `PauseMenuPanel` `[inactivo]`), `EventSystem`.
- **Audio y pruebas**: `ataque`, `MusicaFondo`.
- **Prefabs/plantillas de escena (inactivos)**: `Mele`, `Enemigo mele`, `Mago`, `Enemigo Mago` `(Tag: Enemy)`, `bola de fuego`, `fireball`.

## Jerarquía Principal de `MainMenu` (`Assets/Scenes/MainMenu.unity`)
- **Cámara e iluminación**: `Main Camera`, `Directional Light`.
- **UI**: `Canvas` (`Scale With Screen Size` 1920x1080, componente `MainMenuController`; hijos: `BackgroundImage` con `imagen_espejo` y `AspectRatioFitter` en `EnvelopeParent`, `LeftMenuPanel` con `TitleText`, `NuevaPartidaButton`, `CargarPartidaButton` deshabilitado y `SalirButton`), `EventSystem` (`InputSystemUIInputModule`).
