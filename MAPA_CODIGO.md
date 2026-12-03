# Mapa de Código — ProyectoFinal

Índice conciso de todos los scripts en `Assets/Scripts/` y la jerarquía principal de `SampleScene`.

---

## 1. Generación Procedural
- **`Assets/Scripts/GeneradorNivel.cs`** — Genera el nivel procedural (salas + laberinto) o la arena en cruz sobre 4 fosos de lava cada 5 pisos (`pisoActual % 5 == 0`), construye paredes/suelo, hornea el `NavMeshSurface`, posiciona al jugador, instancia 4 puertas brillantes de progresión por piso (retrasadas hasta derrotar al Jefe en pisos de jefe) y spawnea enemigos escalados y rutas de patrulla.
  - *Refs/Vars clave*: `prefabPared`, `suelo`, `navMeshSurface`, `jugador`, `filas`, `cols`, `tamanoCelda`, `alturaPared`, `prefabsEnemigos`, `cantidadEnemigos`, `maxEnemigosEnEscena`, `pisoActual`, `prefabPuerta`, `prefabJefe`, `tamanoArenaJefe`, `anchoBrazoCruz`, `MultVidaBaseAcumulado`, `MultDanoBaseAcumulado`, `ProxIncrementoVidaBase`, `ProxIncrementoDanoBase`, `cantidadPatrullas`, `enemigosPorPatrulla`, `salasPorRuta`, `separacionWaypoints`, `margenPared`.
  - *Métodos públicos*: `EsPisoJefe()`, `AvanzarAlSiguientePiso(PortalPuerta puertaElegida)`, `RegistrarEnemigo(GameObject enemigo)`, `AlDerrotarJefe()`.
- **`Assets/Scripts/PortalPuerta.cs`** — Puerta brillante emisiva (URP + `Point Light` + `Collider` trigger) con `TipoModificadorPuerta` (`MasVida`, `MasDano`, `MasEnemigos`, `MasVelocidad`) y multiplicadores temporales de piso; abre `PortalConfirmUI` al entrar o hacer clic a menos de `4f` metros.
  - *Refs/Vars clave*: `tipoModificador`, `tituloModificador`, `descripcionModificador`, `multVidaTemp`, `multDanoTemp`, `multCantidadTemp`, `multVelocidadTemp`, `colorBrillo`, `distanciaMaximaClick`.
  - *Métodos públicos*: `Configurar(TipoModificadorPuerta tipo, GeneradorNivel gen)`.
- **`Assets/Scripts/WaypointGizmo.cs`** — Dibuja gizmos verdes (esfera y línea hacia `siguiente`) en la vista Scene para visualizar rutas de patrulla.
  - *Refs/Vars clave*: `siguiente`.
  - *Métodos públicos*: Ninguno.
- **`Assets/Scripts/ZonaLava.cs`** — Zona trigger en los 4 fosos de lava de la arena del Jefe que inflige daño continuo directo (`danoPorSegundo * Time.deltaTime` vía `PlayerStats.TakeDamageDirecto`) al jugador mientras permanezca dentro.
  - *Refs/Vars clave*: `danoPorSegundo`.
  - *Métodos públicos*: Ninguno.
- **`Assets/Scripts/ZonaFuegoTemporal.cs`** — Área de fuego temporal en el suelo (usada por los Pilares de Fuego del Jefe) que configura un `SphereCollider` trigger, reproduce en loop los `ParticleSystem` hijos, aplica daño continuo directo (`danoPorSegundo * Time.deltaTime`) a `PlayerStats` y `MinionHealth` en `OnTriggerStay` y se autodestruye tras `duracion`.
  - *Refs/Vars clave*: `danoPorSegundo`, `radio`, `duracion`.
  - *Métodos públicos*: Ninguno.

## 2. Enemigos e IA
- **`Assets/Scripts/EnemyBase.cs`** *(abstracta)* — Base de IA y movimiento para enemigos con máquina de estados (`IDLE`, `WANDER`, `SEEK`, `PATROL`), steering behaviors (`SeekArrive`, `Wander`, `Patrullar`), detección y ataques con línea de visión (`TieneLineaDeVision`, `obstacleLayer`, `tiempoPerderVistaTrasMuro`), selección dinámica de objetivo (`objetivoActual`: `MinionHealth` más cercano en `detectionRadius` o `player`), auto-detección de `Animator` (`GetComponentInChildren<Animator>()`) con actualización de `"Velocidad"` y uso de `rb.linearVelocity`.
  - *Refs/Vars clave*: `player`, `objetivoActual`, `objetivoMinion`, `obstacleLayer`, `tiempoPerderVistaTrasMuro`, `animator`, `rb`, `playerStats`, `currentState`, `detectionRadius`, `slowRadius`, `loseRadius`, `damageAmount`, `damageRadius`, `damageCooldown`, `waypoints`.
  - *Métodos públicos*: `Inicializar(Transform targetJugador)`, `AsignarRuta(Transform[] puntos, int indiceInicial = 0)`, `AplicarMultiplicadoresCombate(float multDano, float multVelocidad)`, `NotificarDanoRecibido()`.
- **`Assets/Scripts/EnemyMelee.cs`** *(hereda de `EnemyBase`)* — Enemigo cuerpo a cuerpo usado por `Enemigo mele.prefab`, `Enemigo_Wolf.prefab` (`WolfAnimator.controller`, veloz) y `Enemigo_Kraith.prefab` (`KraithAnimator.controller`, tanque pesado); inflige daño directo a `MinionHealth` (si `objetivoMinion` está activo) o `PlayerStats` cuando está en `damageRadius` sin detener su persecución.
  - *Refs/Vars clave*: Hereda configuración de `EnemyBase`; dispara trigger `"Atacar"` en `animator`.
  - *Métodos públicos*: Ninguno (sobrescribe `RealizarAtaque`, `DebeDetenerseParaAtacar`).
- **`Assets/Scripts/EnemyRanged.cs`** *(hereda de `EnemyBase`)* — Enemigo a distancia (mago) que se detiene al entrar en `damageRadius` y dispara `prefabProyectil` hacia `objetivoActual` (`MinionHealth` o `player`).
  - *Refs/Vars clave*: `prefabProyectil`, `puntoDisparo`.
  - *Métodos públicos*: Ninguno (sobrescribe `RealizarAtaque`, `DebeDetenerseParaAtacar`).
- **`Assets/Scripts/BossController.cs`** *(hereda de `EnemyBase`)* — Controlador del Jefe de arena (`JefeArena.prefab`) cada 5 pisos; escala vida/daño con `pisoActual`, muestra `BossHealthBarUI` y ejecuta 3 ataques cíclicos configurables (`habilitarNovaFuego`, `habilitarPilaresFuego`, `habilitarInvocarEsbirros` y cooldowns individuales): Nova 360° de 14 bolas de fuego, 3 Pilares de Fuego en el suelo (`BaseFire001` + `ZonaFuegoTemporal`) e Invocar 3 esbirros (máx. 6 vivos simultáneamente).
  - *Refs/Vars clave*: `nombreJefe`, `vidaBaseJefe`, `danoBaseJefe`, `habilitarNovaFuego`, `habilitarPilaresFuego`, `habilitarInvocarEsbirros`, `retrasoPrimerAtaque`, `cooldownNovaFuego`, `cooldownPilaresFuego`, `cooldownInvocarEsbirros`, `prefabBolaDeFuego`, `cantidadProyectilesNova`, `prefabPilarFuego`, `cantidadPilaresFuego`, `prefabsEsbirros`, `esbirrosPorInvocacion`, `maxEsbirrosVivos`, `puntoDisparo`.
  - *Métodos públicos*: `ConfigurarParaPiso(int piso, float multVida, float multDano, float multVelocidad, List<GameObject> prefabsNivel)`.
- **`Assets/Scripts/EnemyHealth.cs`** — Gestiona la vida del enemigo y del Jefe (`esJefe`); al recibir daño fuerza el estado `SEEK` en `EnemyBase` y actualiza `BossHealthBarUI` si es Jefe; al morir (`Die()`), desactiva movimiento/colliders, dispara `"Morir"` en `Animator` y destruye con retardo (`1.2f`), ocultando la barra, soltando botín garantizado (2 Cartas + 2 Gemas Grado II/III desde `tablaLootGlobal` o `tablaLoot` local como respaldo) y llamando a `GeneradorNivel.AlDerrotarJefe()` si es Jefe, o tirando `probabilidadDrop` y `probabilidadDropGema` (`0.25f`) en enemigos normales. Carga automáticamente `Resources.Load<TablaLootGlobalSO>("TablaLootGlobal")` en `Awake()` si `tablaLootGlobal` es nulo.
  - *Refs/Vars clave*: `maxHealth`, `esJefe`, `EsJefe`, `MaxHealth`, `CurrentHealth`, `probabilidadDrop`, `probabilidadDropGema`, `tablaLootGlobal` (`TablaLootGlobalSO`), `tablaLoot` (`List<EntradaLoot>`), `guardScript` (`EnemyBase`).
  - *Métodos públicos*: `EstablecerVidaMaxima(float nuevaVidaMax)`, `DesactivarLoot()`, `TakeDamage(float amount)`, `AplicarMultiplicadorVida(float multVida)`.

## 3. Jugador, Cámara y Combate
- **`Assets/Scripts/ClickToMove.cs`** — Mueve al jugador mediante `NavMeshAgent` haciendo raycast al `groundLayer` con clic o manteniendo presionado (ignora clics sobre UI), detiene brevemente el desplazamiento al castear (`DetenerPorCasteo`) y actualiza el parámetro `"Velocidad"` en el `Animator` hijo.
  - *Refs/Vars clave*: `mainCamera`, `groundLayer`, `holdMoveInterval`, `duracionBloqueoCasteo`, `agent`, `animator`.
  - *Métodos públicos*: `MoverA(Vector3 destino)`, `DetenerPorCasteo(float duracion = -1f)`.
- **`Assets/Scripts/CameraRigFollow.cs`** — Sigue suavemente (`Lerp`) la posición X/Z del `target` manteniendo la altura Y del rig.
  - *Refs/Vars clave*: `target`, `smoothSpeed`.
  - *Métodos públicos*: Ninguno.
- **`Assets/Scripts/PlayerStats.cs`** — Administra vida, maná, regeneración por segundo y mitigación por armadura del jugador (integrado con `AmuletoManager`), actualiza las barras y textos numéricos de UI (`healthFillImage`, `manaFillImage`, `healthText`, `manaText` con formato `current / Max`) y al llegar a `<= 0` de vida dispara el trigger `"Morir"` en el `Animator` hijo, espera `1.2f` s reales (`WaitForSecondsRealtime`) y muestra `GameOverUI`.
  - *Refs/Vars clave*: `maxHealth`, `maxMana`, `healthFillImage`, `manaFillImage`, `healthText`, `manaText`, `animator`, `CurrentHealth`, `CurrentMana`, `MaxHealth`, `MaxMana`.
  - *Métodos públicos*: `RecalcularStatsAmuleto()`, `TakeDamage(float amount)`, `TakeDamageDirecto(float amount)`, `Heal(float amount)`, `TrySpendMana(float amount)`, `RestoreMana(float amount)`, `RestaurarEstado(float vida, float mana)`.
- **`Assets/Scripts/AmuletoManager.cs`** — Lee los 6 engarces (`SlotGema[]`) del Amuleto Arcano en `Personaje`, suma todos los afijos equipados (incluyendo área, vida/velocidad de ataque de invocaciones y robo de vida con hechizos), notifica cambios (`OnAmuletoActualizado`), calcula bonos de daño elemental/invocación/global por tags (`CalcularBonoDanoPorTags`) y resuelve golpes críticos (`CalcularMultiplicadorCritico`).
  - *Refs/Vars clave*: `Instance` *(estática)*, `engarcesAmuleto`, `OnAmuletoActualizado`, `ArmaduraTotal`, `ProbabilidadCritico`, `MultiplicadorCritico`, `VelocidadMovimiento`, `ReduccionCosteMana`, `ReduccionCooldown`, `PorcentajeAreaTotal`, `PorcentajeVidaInvocacionesTotal`, `VelocidadAtaqueInvocacionesTotal`, `RoboVidaHechizosTotal`.
  - *Métodos públicos*: `RegistrarEngarces(SlotGema[] slots)`, `RecalcularStats()`, `CalcularBonoDanoPorTags(List<AtributosCarta.TagCarta> tagsPropios)`, `CalcularMultiplicadorCritico(out bool esCritico)`.
- **`Assets/Scripts/PotionUse.cs`** — Permite usar pociones de vida (`Alpha1`) y maná (`Alpha2`) con usos infinitos y cooldowns independientes (`cooldownVida`, `cooldownMana`, `8f` por defecto) si la UI está cerrada (`!GameInputState.IsUIOpen`) y la vida/maná no está al máximo; actualiza los overlays de enfriamiento (`overlayCooldownVida`, `overlayCooldownMana` con `fillAmount` de `1f` a `0f`) y textos opcionales (`textoTeclaVida`/`textoTeclaMana`, `textoCooldownVida`/`textoCooldownMana`).
  - *Refs/Vars clave*: `playerStats`, `healthPotionAmount`, `cooldownVida`, `overlayCooldownVida`, `textoTeclaVida`, `textoCooldownVida`, `manaPotionAmount`, `cooldownMana`, `overlayCooldownMana`, `textoTeclaMana`, `textoCooldownMana`, `HealthPotionCount`, `ManaPotionCount`.
  - *Métodos públicos*: `RestaurarPociones(int vida, int mana)` *(compatibilidad con `SaveSystem`)*.

## 4. Sistema Modular de Hechizos
- **`Assets/Scripts/hechizos/GestorHechizos.cs`** — Lee las hojas `SelloUnion`, detecta su `tecla` asignada (`GetKeyDown` para instantáneos y `GetKey`/`GetKeyUp` para hechizos con `EsCanalizado`), calcula los modificadores filtrados por tags (incluyendo `porcentajeAreaTotal`), valida cooldown efectivo y maná (continuo al canalizar), ejecuta el `HechizoBase` correspondiente y cancela canalizaciones al soltar tecla, abrir UI, morir o quedarse sin maná.
  - *Refs/Vars clave*: `playerStats`, `hojas` (`SelloUnion[]`), `Hojas`, `hechizos` (`HechizoBase[]`), `animator`.
  - *Métodos públicos*: `ObtenerHechizo(AtributosCarta.TipoEfecto efecto)`.
- **`Assets/Scripts/hechizos/HechizoBase.cs`** *(abstracta)* — Clase base para hechizos; provee raycast al suelo (`GetMouseWorldPoint`), rotación del `visualModel`, cálculo de cooldown efectivo (`ObtenerCooldownEfectivo`), soporte de canalización (`EsCanalizado`, `CancelarCanalizacion`, `ObtenerCosteManaCanalizacionPorSegundo`) y propiedades `Efecto`, `BaseDamage`, `ManaCost`, `Cooldown`.
  - *Refs/Vars clave*: `mainCamera`, `groundLayer`, `visualModel`, `baseDamage`, `manaCost`, `cooldown`, `CooldownMinimoSeguro`.
  - *Métodos públicos*: `Lanzar(float porcentajeDanoTotal, int proyectilesExtra)` *(abstracto)*, `Lanzar(float, int, float, float)` *(virtual)*, `Lanzar(float, int, float, float, float)` *(virtual con área)*, `CancelarCanalizacion()`, `ObtenerCosteManaCanalizacionPorSegundo()`, `ObtenerCooldownEfectivo(float reduccionCooldownExtra, float reduccionCooldownPorcentaje = 0f)`, `AplicarRoboVidaHechizo(float danoInfligido, PlayerStats stats = null)` *(estático)*, `Efecto`, `BaseDamage`, `ManaCost`, `Cooldown`, `EsCanalizado`.
- **`Assets/Scripts/FireballSkill.cs`** *(hereda de `HechizoBase`)* — Lanza uno o varios proyectiles rectilíneos (`Projectile`) en abanico hacia la posición del cursor.
  - *Refs/Vars clave*: `projectilePrefab`.
  - *Métodos públicos*: `Efecto` (`TipoEfecto.BolaDeFuego`), `Lanzar(float danoExtra, int proyectilesExtra)`.
- **`Assets/Scripts/Projectile.cs`** — Proyectil lineal usado por `FireballSkill` y `EnemyRanged`; detecta colisiones por tag (`Enemy`, `Player`, `Pared`), layer `"Paredes"` o componente `MinionHealth` (para proyectiles enemigos).
  - *Refs/Vars clave*: `damage`, `speed`, `lifeTime`.
  - *Métodos públicos*: `Init(Vector3 dir, float dmg, bool isEnemy = false)`.
- **`Assets/Scripts/PiroclastoSkill.cs`** *(hereda de `HechizoBase`)* — Lanza uno o varios fragmentos parabólicos (`PiroclastoProyectil`) hacia el cursor validando alcance máximo, NavMesh y paredes.
  - *Refs/Vars clave*: `prefabProyectil`, `radioDano`, `alcanceMaximo`, `tiempoVuelo`, `tiempoVueloMin`, `alturaLanzamiento`, `dispersionFragmentos`, `capaParedes`.
  - *Métodos públicos*: `Efecto` (`TipoEfecto.Piroclasto`), `Lanzar(float danoExtra, int proyectilesExtra)`.
- **`Assets/Scripts/hechizos/PiroclastoProyectil.cs`** — Controla la trayectoria balística (`Gravedad = 9.81f`), el indicador de impacto en el suelo y el daño en área al explotar (soportando modo jugador contra enemigos o modo enemigo `esEnemigo = true` contra `PlayerStats` y `MinionHealth`).
  - *Refs/Vars clave*: `Gravedad`, `anillo`, `relleno`.
  - *Métodos públicos*: `Init(Vector3 posInicial, Vector3 velInicial, float alturaDelSuelo, float danoImpacto, float radioImpacto, bool critico = false, bool esEnemigo = false)`.
- **`Assets/Scripts/hechizos/InvocarZombieSkill.cs`** *(hereda de `HechizoBase`)* — Invoca 1 zombie por pulsación cerca del jugador (validando que no haya pared) hasta un límite de `Mathf.Clamp(5 + proyectilesExtra, 1, 10)` (reciclando al zombi más antiguo vía `Die()` al alcanzar el límite), aplicando bonos porcentuales de daño y vida, y velocidad de ataque.
  - *Refs/Vars clave*: `zombiePrefab`, `flockManager`, `capaParedes`, `vidaBase`, `VidaBase`, `cooldownAtaqueBase`, `cooldownAtaqueMinimo`, `distanciaSpawn`, `radioValidacionSpawn`, `limiteBase`, `limiteMaximoAbsoluto`.
  - *Métodos públicos*: `Efecto` (`TipoEfecto.InvocarZombie`), `Lanzar(float, int)`, `Lanzar(float, int, float, float)`.
- **`Assets/Scripts/hechizos/HieloCanalizadoSkill.cs`** *(hereda de `HechizoBase`)* — Hechizo canalizado de Hielo en área (`TipoEfecto.TormentaHielo`, `EsCanalizado = true`) que instancia `IceEffect2` en loop sobre el suelo (`groundLayer`, alcance máx. `12f`), escala tamaño visual y `radioDano` (`2.8f`, mín. `0.4f`) con `porcentajeAreaTotal`, orienta al jugador, detiene `ClickToMove` y aplica daño periódico cada `0.25f` s a `EnemyHealth` dentro del radio.
  - *Refs/Vars clave*: `iceEffectPrefab`, `radioDano`, `alcanceMaximo`, `intervaloTick`, `manaPorSegundo`.
  - *Métodos públicos*: `Efecto` (`TipoEfecto.TormentaHielo`), `EsCanalizado`, `ObtenerCosteManaCanalizacionPorSegundo()`, `Lanzar(float, int)`, `Lanzar(float, int, float, float, float)`, `CancelarCanalizacion()`.
- **`Assets/Scripts/hechizos/MinionFlockManager.cs`** — Administra la lista dinámica de `ZombieFlockUnit` vivos, limpia referencias destruidas, permite obtener el zombi más antiguo y expone radios y pesos de Flocking en el Inspector.
  - *Refs/Vars clave*: `cohesionDistance`, `avoidanceDistance`, `alignmentDistance`, `obstacleDistance`, `cohesionWeight`, `avoidanceWeight`, `alignmentWeight`, `obstacleWeight`, `followTargetWeight`, `obstacleLayer`, `ZombiesVivos`, `CantidadVivos`.
  - *Métodos públicos*: `RegistrarZombie(ZombieFlockUnit zombie)`, `DesregistrarZombie(ZombieFlockUnit zombie)`, `ObtenerZombieMasAntiguo()`.
- **`Assets/Scripts/hechizos/ZombieFlockUnit.cs`** — Implementa Flocking en el plano XZ (Cohesión, Separación, Alineamiento y evitación de `Paredes` con abanico de 5 raycasts `-35°..+35°`) usando `rb.linearVelocity`; sincroniza dinámicamente `maxSpeed` con `NavMeshAgent.speed` del jugador (`+ 0.8f` al regresar), auto-obtiene `Animator` hijo (actualiza `"Velocidad"` y dispara `"Atacar"`), aplica `tinteAliado` verdoso/cian sobre instancias de material de los renderers hijos, incluye correa de retorno al jugador (`maxPlayerLeashDistance`/`returnToPlayerDistance`) y ataque cuerpo a cuerpo sobre el `EnemyHealth` más cercano con línea de visión (`Physics.Linecast` contra `obstacleLayer`).
  - *Refs/Vars clave*: `maxSpeed`, `maxForce`, `playerFollowStopRadius`, `maxPlayerLeashDistance`, `returnToPlayerDistance`, `enemyDetectionRadius`, `attackRange`, `attackDamage`, `attackCooldown`, `minAttackCooldown`, `tinteAliado`, `Velocity`.
  - *Métodos públicos*: `Configurar(Transform playerTransform, MinionFlockManager flockManager, float damage, float cooldown)`.
- **`Assets/Scripts/hechizos/MinionHealth.cs`** — Gestiona la vida (`maxHealth`, `currentHealth`) del zombie invocado; al morir (`Die()`), desregistra al instante de `MinionFlockManager`, desactiva `ZombieFlockUnit` y colliders, dispara `"Morir"` en `Animator` hijo y destruye el objeto con retardo (`1.1f`).
  - *Refs/Vars clave*: `maxHealth`, `MaxHealth`, `CurrentHealth`, `IsDead`.
  - *Métodos públicos*: `Configurar(float vidaMaxima, MinionFlockManager flockManager)`, `TakeDamage(float amount)`, `Die()`.

## 5. Cartas y Sello Alquímico
- **`Assets/Scripts/AtributosCarta.cs`** — Define identidad, nivel (`idCarta`, `nivelCarta`), datos UI (`nombreCarta`, `descripcion`, `TipoDeCarta`, `TipoEfecto`, `TagCarta`), etiqueta visual `"Nv.X"` (`TextMeshProUGUI`) y bonos porcentuales escalados por nivel (`porcentajeDanoExtra`, `porcentajeVidaExtra`, `proyectilesExtra`, `velocidadAtaqueExtra`, `reduccionCooldownExtra`, `porcentajeAreaExtra`).
  - *Refs/Vars clave*: `idCarta`, `nivelCarta`, `nombreCarta`, `descripcion`, `tipo`, `efecto`, `tagsPropios`, `tagsRequeridos`, `porcentajeDanoExtra`, `proyectilesExtra`, `porcentajeVidaExtra`, `velocidadAtaqueExtra`, `reduccionCooldownExtra`, `porcentajeAreaExtra`.
  - *Métodos públicos*: `AsegurarIdCarta()`, `SubirNivel(int niveles = 1)`, `ObtenerPorcentajeDanoEfectivo()`, `ObtenerPorcentajeVidaEfectivo()`, `ObtenerPorcentajeAreaEfectivo()`, `ActualizarEtiquetaNivel()`.
- **`Assets/Scripts/SelloUnion.cs`** — Representa una hoja del sello alquímico (`tecla`, `desbloqueada`, `todosLosSlots`), identifica el hechizo base y suma su bono porcentual por nivel más los modificadores equipados filtrados por compatibilidad de tags (`tagsRequeridos` vs `tagsPropios`), incluyendo `porcentajeAreaTotal`.
  - *Refs/Vars clave*: `tecla`, `desbloqueada`, `todosLosSlots`.
  - *Métodos públicos*: `ObtenerHechizoBase()`, `CalcularModificadores(...)` *(sobrecargas hasta `porcentajeDanoTotal`, `proyectilesExtraTotal`, `porcentajeVidaTotal`, `velocidadAtaqueExtraTotal`, `reduccionCooldownExtraTotal`, `porcentajeAreaTotal`)*.
- **`Assets/Scripts/SelloTabsUI.cs`** — Controla las 4 pestañas (`Sello I [Q]`..`Sello IV [R]`) dentro de `Hoja_Principal`, alternando qué `Sello_X` está visible y resaltando la pestaña activa.
  - *Refs/Vars clave*: `sellos` (`SelloUnion[]`), `botonesTab` (`Button[]`), `colorTabActivo`, `colorTabInactivo`.
  - *Métodos públicos*: `SeleccionarSello(int indice)`, `SeleccionarSelloActual()`.
- **`Assets/Scripts/CartaArrastrable.cs`** — Gestiona el drag & drop de cartas (`IBeginDragHandler`, `IDragHandler`, `IEndDragHandler`), cambia su sprite/tamaño entre inventario y sello, y muestra/oculta `CartaTooltipUI` mediante `IPointerEnterHandler`/`IPointerExitHandler`.
  - *Refs/Vars clave*: `imagenRectangular`, `imagenCircular`, `padreOriginal`.
  - *Métodos públicos*: `OnPointerEnter`, `OnPointerExit`, `OnBeginDrag`, `OnDrag`, `OnEndDrag`, `CambiarApariencia(bool enSello, Vector2 tamañoSlot)`.
- **`Assets/Scripts/CartaTooltipUI.cs`** — Panel oscuro flotante en `Canvas` que muestra vista ampliada de `imagenRectangular`, título, tipo, tags, descripción y estadísticas formateadas al pasar el cursor sobre una carta.
  - *Refs/Vars clave*: `Instance` *(estática)*.
  - *Métodos públicos*: `ObtenerOInstanciar(Transform canvasTransform = null)`, `Mostrar(AtributosCarta atributos, Sprite spriteCarta, CartaArrastrable origen, Vector2 screenPos)`, `Ocultar(CartaArrastrable origen = null)`.
- **`Assets/Scripts/SlotCarta.cs`** — Receptor (`IDropHandler`) para slots de sello (`esSlotDeSello = true`, máx. 1 carta) o de inventario (`esSlotDeSello = false`).
  - *Refs/Vars clave*: `esSlotDeSello`.
  - *Métodos públicos*: `OnDrop(PointerEventData eventData)`.
- **`Assets/Scripts/InventarioCartasManager.cs`** — Administra la colección paginada de `Malla_Inventario_Cartas` en bloques de `20` slots, estiliza los slots vacíos, gestiona la navegación `<` / `>` (`"1 / 1"`), fusiona cartas repetidas (buscando `idCarta` en inventario y en `Sello_1..Sello_4` para subirles nivel con aviso en HUD/consola) e instancia cartas nuevas creando páginas adicionales si se llenan.
  - *Refs/Vars clave*: `CartasPorPagina` (`14`), `contenedorMalla`, `prefabCartaUI`, `spriteMarcoSlot`, `botonAnterior`, `botonSiguiente`, `textoIndicadorPagina`, `PaginaActual`, `TotalPaginas`.
  - *Métodos públicos*: `PaginaAnterior()`, `PaginaSiguiente()`, `MostrarPagina(int indicePagina)`, `AgregarCarta(AtributosCarta datosCarta)`.
- **`Assets/Scripts/LootDrop.cs`** — Objeto de botín en el mundo (núcleo emisivo URP + rayo vertical semitransparente + `SphereCollider` trigger) que almacena datos/sprites de una carta o una gema (`esGema`, `datosGema`), se registra en `LootLabelsUI` y al entrar el jugador o llamarse `Recoger()` entrega el ítem a `InventarioCartasManager` o `InventarioGemasManager`.
  - *Refs/Vars clave*: `idCarta`, `nombreMostrar`, `tipoCarta`, `efecto`, `colorRareza`, `esGema`, `datosGema`, `porcentajeDanoBase`, `porcentajeVidaBase`, `proyectilesExtra`, `velocidadAtaqueExtra`, `reduccionCooldownExtra`, `tagsPropios`, `tagsRequeridos`, `imagenRectangular`, `imagenCircular`, `descripcion`.
  - *Métodos públicos*: `Configurar(...)`, `ConfigurarGema(DatosGema datos)`, `FormatearNombrePlacaGema(DatosGema datos)`, `ObtenerTextoPlaca()`, `ObtenerColorPlaca()`, `Recoger()`.
- **`Assets/Scripts/TablaLootGlobalSO.cs`** *(incluye `EntradaLoot`)* — `ScriptableObject` maestro (`Loot/Tabla Loot Global`, instanciado en `Assets/Resources/TablaLootGlobal.asset`) que centraliza la lista `cartasDroppables` (`List<EntradaLoot>`) compartida por todos los enemigos y jefes.
  - *Refs/Vars clave*: `cartasDroppables` (`List<EntradaLoot>`).
  - *Métodos públicos*: Ninguno.
- **`Assets/Scripts/GemaItem.cs`** — Modelo serializable (`ColorGema` con 5 gemas incluyendo `Amatista`, `GradoGema`, `TipoAfijoGema`, `AfijoGema`, `DatosGema`) con generación aleatoria sin repetir escalada por piso (`1f + (pisoActual - 1) * 0.15f`) y componente UI arrastrable que carga los 5 sprites reales desde `Resources/Gemas/*_cutout` (con círculo procedural solo como fallback), badge de grado (`I`/`II`/`III`) y tooltip en `CartaTooltipUI`.
  - *Refs/Vars clave*: `Datos`, `padreOriginal`.
  - *Métodos públicos*: `Configurar(DatosGema nuevosDatos)`, `RefrescarVisual()`, `AjustarTamano(Vector2 tamanoSlot)`, `AjustarTamanoASlot(RectTransform slotRect)`, `ObtenerSpriteReal(ColorGema color)`, `ObtenerSpriteCircularPlaceholder()`.
- **`Assets/Scripts/SlotGema.cs`** — Receptor (`IDropHandler`) para engarces circulares del amuleto (`esEngarceAmuleto = true`) o slots del inventario de gemas; intercambia gemas si el destino está ocupado y notifica a `AmuletoManager.RecalcularStats()`.
  - *Refs/Vars clave*: `esEngarceAmuleto`.
  - *Métodos públicos*: `ObtenerGemaEquipada()`, `OnDrop(PointerEventData eventData)`.
- **`Assets/Scripts/InventarioGemasManager.cs`** — Administra la cuadrícula paginada `Malla_Inventario_Gemas` (12 slots por página en 2 filas x 6 columnas, `< 1 / N >`), selección y descarte de gemas (botón y zona `DescartarGemaDropZone`).
  - *Refs/Vars clave*: `Instance` *(estática)*, `GemasPorPagina` (`12`), `PaginaActual`, `TotalPaginas`.
  - *Métodos públicos*: `AgregarGema(DatosGema datos)`, `SeleccionarGema(GemaItem gema)`, `DescartarGemaSeleccionada()`, `DescartarGema(GemaItem gema)`, `PaginaAnterior()`, `PaginaSiguiente()`, `MostrarPagina(int indicePagina)`.
- **`Assets/Scripts/GrimorioTabsUI.cs`** — Controla las pestañas superiores **"Hechizos"** y **"Amuleto"** dentro de `Hoja_Principal`, alternando entre la vista de sellos/cartas y `Panel_Amuleto`.
  - *Refs/Vars clave*: `botonHechizos`, `botonAmuleto`, `objetosVistaHechizos`, `panelAmuleto`, `selloTabsUI`.
  - *Métodos públicos*: `MostrarHechizos()`, `MostrarAmuleto()`.
- **`Assets/Scripts/LootLabelsUI.cs`** — Singleton en `Canvas` con pool de placas flotantes estilo Path of Exile (`Button` + `Image` oscuro + `Outline` coloreado + `TextMeshProUGUI`) vinculadas a `LootDrop`; proyecta en `LateUpdate`, oculta detrás de cámara, apila verticalmente si hay solapamiento y recoge o mueve a `ClickToMove` al hacer clic.
  - *Refs/Vars clave*: `Instance` *(estática)*, `distanciaRecogidaDirecta` (`3.5f`), `alturaPlacaMundo` (`1.1f`).
  - *Métodos públicos*: `ObtenerOInstanciar()`, `Registrar(LootDrop drop)`, `ActualizarPlaca(LootDrop drop)`, `Desregistrar(LootDrop drop)`.

## 6. UI, Estado de Entrada y Pruebas
- **`Assets/Scripts/BossHealthBarUI.cs`** — Barra de vida superior estilo Diablo (`BossHealthPanel` en `Canvas`, oculta por defecto) con título del Jefe, relleno rojo suavizado y texto numérico `vidaActual / vidaMax`.
  - *Refs/Vars clave*: `Instance` *(estática)*, `panel`, `textoTitulo`, `barraRelleno`, `textoVida`, `velocidadSuavizado`.
  - *Métodos públicos*: `ObtenerOInstanciar()`, `Mostrar(string titulo, float vidaMax)`, `ActualizarVida(float vidaActual, float vidaMax)`, `Ocultar()`.
- **`Assets/Scripts/BarraHabilidadesHUD.cs`** — Lee las 4 hojas (`Sello_1`..`Sello_4`) de `GestorHechizos` y actualiza los 4 huecos de habilidades en `HUD_Group` (`iconoCarta` con `imagenRectangular` y `textoTecla` `Q`/`W`/`E`/`R`, ocultando el icono si la hoja está vacía).
  - *Refs/Vars clave*: `gestorHechizos`, `huecos` (`HuecoHabilidadUI[]`).
  - *Métodos públicos*: `ActualizarBarra()`.
- **`Assets/Scripts/GameOverUI.cs`** — Construye y gestiona en el `Canvas` el panel modal oscuro `GameOverPanel` (inactivo por defecto) con título `"HAS MUERTO"`, piso alcanzado (`GeneradorNivel.pisoActual`) y botones **Reintentar** (`SaveSystem.CargarAlIniciar = false` y recarga `SampleScene`) y **Volver al Menú** (`MainMenu`), pausando `Time.timeScale = 0f` y bloqueando con `GameInputState.IsUIOpen = true`.
  - *Refs/Vars clave*: `Instance` *(estática)*, `EstaAbiertoGlobal` *(estática)*, `EstaAbierto`, `panelModal`, `textoTitulo`, `textoPisoAlcanzado`, `botonReintentar`, `botonVolverMenu`.
  - *Métodos públicos*: `ObtenerOInstanciar()`, `Mostrar(int pisoAlcanzado)`, `Reintentar()`, `VolverAlMenu()`.
- **`Assets/Scripts/GameInputState.cs`** *(static)* — Bandera global `IsUIOpen` consultada por `GestorHechizos` y `PotionUse` para bloquear acciones cuando la UI está abierta.
  - *Refs/Vars clave*: `IsUIOpen`.
  - *Métodos públicos*: Ninguno.
- **`Assets/Scripts/InventoryToggle.cs`** — Controla la apertura/cierre de `inventoryPanel` y la inversión de `hudGroup` sincronizando `GameInputState.IsUIOpen`, tanto mediante `KeyCode.I` (ignorado si `PauseMenuController.IsPaused` u otro modal está abierto) como mediante botones en pantalla.
  - *Refs/Vars clave*: `inventoryPanel`, `hudGroup`.
  - *Métodos públicos*: `AlternarInventario()`, `AbrirInventario()`, `CerrarInventario()`.
- **`Assets/Scripts/MainMenuController.cs`** — Controla el menú inicial (`MainMenu`): genera el degradado horizontal procedural sobre `LeftMenuPanel`, inicia nueva partida o carga partida guardada (`SaveSystem.CargarAlIniciar`) en `SampleScene`, habilita `loadGameButton` si `SaveSystem.ExisteGuardado()` (sincronizando `MenuButtonHover`) y gestiona la salida (`Application.Quit`).
  - *Refs/Vars clave*: `gameSceneName`, `loadGameButton`, `leftMenuPanel`.
  - *Métodos públicos*: `NuevaPartida()`, `CargarPartida()`, `Salir()`.
- **`Assets/Scripts/MenuButtonHover.cs`** — Efecto hover ARPG para botones uGUI (`IPointerEnterHandler` / `IPointerExitHandler`): ilumina el texto en cian (`#6EE2FF`), lo desplaza suavemente `+12px` a la derecha y muestra un indicador lateral (`HoverIndicator`) en botones interactuables, manteniendo `#555B66` cuando está deshabilitado.
  - *Refs/Vars clave*: `button`, `label`, `normalColor`, `hoverColor`, `disabledColor`, `hoverOffsetX`, `transitionSpeed`.
  - *Métodos públicos*: `OnPointerEnter`, `OnPointerExit`, `RefrescarEstado()`.
- **`Assets/Scripts/PauseMenuController.cs`** — Controla el menú de pausa (`SampleScene`) con `KeyCode.Escape` (ignorado si `GameOverUI.EstaAbiertoGlobal` está activo), pausa `Time.timeScale` (`0f`/`1f`), actualiza `GameInputState.IsUIOpen`, guarda/carga partida con `SaveSystem` (habilitando `loadGameButton` si existe guardado) y permite volver a `MainMenu`.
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
- **Jugador y cámara**: `Personaje` `(Tag: Player)` (hijos: `Personaje` `[MeshRenderer desactivado]`, `HeroeVisual` `(Layer: Player, Animator: HeroeAnimator.controller)`, `Spot Light` `[inactivo]`, `Point Light`), `CameraRig` (hijo: `Main Camera`).
- **UI**: `Canvas` (componente `PauseMenuController`; contenedores: `TestBarsDecay` `[inactivo]`, `Inventario` → `Hoja_Principal` (`SelloTabsUI`) → `Tabs_Sellos` + `Sello_1`..`Sello_4` + `Malla_Inventario_Cartas` (`InventarioCartasManager`, 14 slots paginados) + `Paginacion_Inventario`, `InventoryPanel` `[inactivo]`, `HUD_Group` (`BarraHabilidadesHUD`, contiene `HUD_bar` → `Habilidades_HUD` → `Hueco_Habilidad_1`..`Hueco_Habilidad_4`, `Pocion_Vida` y `Pocion_Mana` con `Overlay_Cooldown`, `Texto_Cooldown`, `Tecla_Fondo`, `Tecla`; `HealthBar_Fill` → `HealthText`; `ManaBar_Fill` → `ManaText`), `InventoryManager`, `PauseMenuPanel` `[inactivo]`, `BossHealthPanel` (`BossHealthBarUI`) `[inactivo]`), `EventSystem`.
- **Audio y pruebas**: `ataque`, `MusicaFondo`.
- **Prefabs/plantillas de escena (inactivos)**: `Mele`, `Enemigo mele`, `Mago`, `Enemigo Mago` `(Tag: Enemy)`, `bola de fuego`, `fireball`.

## Jerarquía Principal de `MainMenu` (`Assets/Scenes/MainMenu.unity`)
- **Cámara e iluminación**: `Main Camera`, `Directional Light`.
- **UI**: `Canvas` (`Scale With Screen Size` 1920x1080, componente `MainMenuController`; hijos: `BackgroundImage` con `imagen_espejo` y `AspectRatioFitter` en `EnvelopeParent`, `LeftMenuPanel` con `TitleText`, `NuevaPartidaButton`, `CargarPartidaButton` deshabilitado y `SalirButton`), `EventSystem` (`InputSystemUIInputModule`).
