using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;

public class GeneradorNivel : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject prefabPared;      // un cubo (o tu modelo de pared de 1x1x1)
    public GameObject suelo;            // un cubo/plano para el piso
    public NavMeshSurface navMeshSurface;
    public Transform jugador;

    [Header("Tamaño (se fuerza a impar)")]
    public int filas = 41;
    public int cols = 41;
    public float tamanoCelda = 2f;
    public float alturaPared = 3f;

    [Header("Salas")]
    public int intentosSalas = 60;
    public int tamSalaMin = 3;
    public int tamSalaMax = 7;

    [Header("Ajustes del laberinto")]
    [Range(0f, 0.2f)] public float probConexionExtra = 0.03f; // más = más ciclos
    public int pasadasQuitarCallejones = 3;                   // más = menos callejones

    [Header("Semilla")]
    public bool semillaAleatoria = true;
    public int seed = 0;

    int[,] mapa;      // 1 = pared, 0 = suelo
    int[,] region;    // id de región (-1 = ninguna)
    int numRegiones;
    System.Random rng;
    List<RectInt> salas = new List<RectInt>();

    [Header("Enemigos")]
    public List<GameObject> prefabsEnemigos = new List<GameObject>();
    public int cantidadEnemigos = 30; // total (las patrullas cuentan dentro de este número)
    public int maxEnemigosEnEscena = 65;

    [Header("Progresión por Pisos y Puertas")]
    public int pisoActual = 1;
    public GameObject prefabPuerta;

    [Header("Encuentro de Jefe (cada 5 pisos)")]
    public GameObject prefabJefe;
    public int tamanoArenaJefe = 23;
    public int anchoBrazoCruz = 7;

    [Header("Patrullas (Waypoints)")]
    public int cantidadPatrullas = 3;      // cuántos grupos patrullan
    public int enemigosPorPatrulla = 3;    // monstruos por grupo
    [Range(2, 6)] public int salasPorRuta = 3;        // cuántas salas recorre cada patrulla
    [Range(2, 8)] public int separacionWaypoints = 3; // cada cuántas celdas se coloca un waypoint
    [Range(0, 4)] public int margenPared = 3;         // distancia mínima a las paredes (en celdas); 3 = centro del pasillo

    Transform raizWaypoints; // objeto "Waypoints" que agrupa todas las patrullas
    int[,] distPared;        // distancia de cada celda a la pared más cercana
    int filasBase;
    int colsBase;

    readonly List<GameObject> paredesInstanciadas = new List<GameObject>();
    readonly List<GameObject> puertasInstanciadas = new List<GameObject>();
    readonly List<GameObject> enemigosInstanciados = new List<GameObject>();
    readonly List<GameObject> objetosArenaJefe = new List<GameObject>();
    bool puertasJefeDesplegadas = false;
    bool collectObjectsGuardado = false;
    CollectObjects collectObjectsOriginal;

    public bool EsPisoJefe() => pisoActual > 0 && pisoActual % 5 == 0;

    float multVidaBaseAcumulado = 1f;
    float multDanoBaseAcumulado = 1f;
    float proxIncrementoVidaBase = 0.15f;
    float proxIncrementoDanoBase = 0.10f;

    public float MultVidaBaseAcumulado => multVidaBaseAcumulado;
    public float MultDanoBaseAcumulado => multDanoBaseAcumulado;
    public float ProxIncrementoVidaBase => proxIncrementoVidaBase;
    public float ProxIncrementoDanoBase => proxIncrementoDanoBase;

    float multVidaTempActiva = 1f;
    float multDanoTempActiva = 1f;
    float multCantidadTempActiva = 1f;
    float multVelocidadTempActiva = 1f;

    void Start()
    {
        if (filas % 2 == 0) filas++;
        if (cols % 2 == 0) cols++;
        filasBase = filas;
        colsBase = cols;

        SortearProximoEscaladoBase();

        SaveData datosGuardados = null;
        if (SaveSystem.CargarAlIniciar)
        {
            datosGuardados = SaveSystem.Cargar();
            SaveSystem.CargarAlIniciar = false;
        }

        if (datosGuardados != null)
        {
            seed = datosGuardados.seedMapa;
        }
        else if (semillaAleatoria)
        {
            seed = System.Environment.TickCount;
        }

        rng = new System.Random(seed);

        Generar();
        Construir();

        if (datosGuardados != null)
        {
            RestaurarPartidaGuardada(datosGuardados);
        }

        PortalConfirmUI ui = PortalConfirmUI.ObtenerOInstanciar();
        if (ui != null)
            ui.ActualizarTextoPiso(pisoActual);
    }

    public void AvanzarAlSiguientePiso(PortalPuerta puertaElegida)
    {
        if (puertaElegida != null)
        {
            multVidaTempActiva = puertaElegida.multVidaTemp;
            multDanoTempActiva = puertaElegida.multDanoTemp;
            multCantidadTempActiva = puertaElegida.multCantidadTemp;
            multVelocidadTempActiva = puertaElegida.multVelocidadTemp;
        }
        else
        {
            ReiniciarMultiplicadoresTemporales();
        }

        LimpiarNivelActual();

        pisoActual++;
        multVidaBaseAcumulado += proxIncrementoVidaBase;
        multDanoBaseAcumulado += proxIncrementoDanoBase;
        SortearProximoEscaladoBase();

        seed = System.Environment.TickCount ^ (pisoActual * 7919);
        rng = new System.Random(seed);

        filas = filasBase;
        cols = colsBase;

        Generar();
        Construir();

        PortalConfirmUI ui = PortalConfirmUI.ObtenerOInstanciar();
        if (ui != null)
            ui.ActualizarTextoPiso(pisoActual);
    }

    void SortearProximoEscaladoBase()
    {
        proxIncrementoVidaBase = Random.Range(10, 21) / 100f; // +10% a +20% vida base
        proxIncrementoDanoBase = Random.Range(8, 16) / 100f;  // +8% a +15% daño base
    }

    void ReiniciarMultiplicadoresTemporales()
    {
        multVidaTempActiva = 1f;
        multDanoTempActiva = 1f;
        multCantidadTempActiva = 1f;
        multVelocidadTempActiva = 1f;
    }

    void LimpiarNivelActual()
    {
        foreach (GameObject p in paredesInstanciadas)
        {
            if (p != null)
            {
                p.SetActive(false);
                Destroy(p);
            }
        }
        paredesInstanciadas.Clear();

        foreach (GameObject puerta in puertasInstanciadas)
        {
            if (puerta != null)
            {
                puerta.SetActive(false);
                Destroy(puerta);
            }
        }
        puertasInstanciadas.Clear();

        foreach (GameObject enemigo in enemigosInstanciados)
        {
            if (enemigo != null)
            {
                enemigo.SetActive(false);
                Destroy(enemigo);
            }
        }
        enemigosInstanciados.Clear();

        foreach (GameObject objArena in objetosArenaJefe)
        {
            if (objArena != null)
            {
                objArena.SetActive(false);
                Destroy(objArena);
            }
        }
        objetosArenaJefe.Clear();

        if (suelo != null)
        {
            if (!suelo.activeSelf)
                suelo.SetActive(true);

            Renderer rs = suelo.GetComponent<Renderer>();
            if (rs != null) rs.enabled = true;

            Collider cs = suelo.GetComponent<Collider>();
            if (cs != null) cs.enabled = true;
        }

        if (navMeshSurface != null && collectObjectsGuardado)
        {
            navMeshSurface.collectObjects = collectObjectsOriginal;
            collectObjectsGuardado = false;
        }

        if (BossHealthBarUI.Instance != null)
            BossHealthBarUI.Instance.Ocultar();

        if (raizWaypoints != null)
        {
            raizWaypoints.gameObject.SetActive(false);
            Destroy(raizWaypoints.gameObject);
            raizWaypoints = null;
        }

        LootDrop[] lootsActivos = FindObjectsByType<LootDrop>(FindObjectsSortMode.None);
        foreach (LootDrop loot in lootsActivos)
        {
            if (loot != null)
            {
                loot.gameObject.SetActive(false);
                Destroy(loot.gameObject);
            }
        }

        MinionFlockManager flock = FindAnyObjectByType<MinionFlockManager>();
        if (flock != null)
        {
            var zombies = new List<ZombieFlockUnit>(flock.ZombiesVivos);
            foreach (ZombieFlockUnit z in zombies)
            {
                if (z == null) continue;
                MinionHealth mh = z.GetComponent<MinionHealth>();
                if (mh != null)
                    mh.Die();
                else
                    Destroy(z.gameObject);
            }
        }
    }

    // ---------- GENERACIÓN ----------
    void Generar()
    {
        if (EsPisoJefe())
        {
            GenerarArenaJefe();
            return;
        }

        mapa = new int[filas, cols];
        region = new int[filas, cols];
        for (int f = 0; f < filas; f++)
            for (int c = 0; c < cols; c++) { mapa[f, c] = 1; region[f, c] = -1; }

        numRegiones = 0;
        salas.Clear();

        CrearSalas();
        for (int y = 1; y < filas; y += 2)
            for (int x = 1; x < cols; x += 2)
                if (mapa[y, x] == 1) ExcavarLaberinto(x, y);

        ConectarRegiones();
        QuitarCallejones();
        ExpandirPasillos();
    }

    int RandomImpar(int min, int max)
    {
        if (min % 2 == 0) min++;
        if (max % 2 == 0) max--;
        if (max < min) return -1;
        return min + 2 * rng.Next((max - min) / 2 + 1);
    }

    void Poner(int x, int y, int id) { mapa[y, x] = 0; region[y, x] = id; }

    void CrearSalas()
    {
        for (int i = 0; i < intentosSalas; i++)
        {
            int w = RandomImpar(tamSalaMin, tamSalaMax);
            int h = RandomImpar(tamSalaMin, tamSalaMax);
            if (w < 0 || h < 0) return;
            int x = RandomImpar(1, cols - 1 - w);
            int y = RandomImpar(1, filas - 1 - h);
            if (x < 0 || y < 0) continue;

            // no debe tocar otra sala (deja al menos 1 pared de separación)
            bool libre = true;
            for (int yy = y - 1; yy <= y + h && libre; yy++)
                for (int xx = x - 1; xx <= x + w; xx++)
                    if (mapa[yy, xx] == 0) { libre = false; break; }
            if (!libre) continue;

            int id = numRegiones++;
            for (int yy = y; yy < y + h; yy++)
                for (int xx = x; xx < x + w; xx++)
                    Poner(xx, yy, id);

            salas.Add(new RectInt(x, y, w, h));
        }
    }

    void ExcavarLaberinto(int sx, int sy)
    {
        int id = numRegiones++;
        var pila = new Stack<Vector2Int>();
        Poner(sx, sy, id);
        pila.Push(new Vector2Int(sx, sy));
        Vector2Int[] dirs = {
            new Vector2Int(2, 0), new Vector2Int(-2, 0),
            new Vector2Int(0, 2), new Vector2Int(0, -2)
        };

        while (pila.Count > 0)
        {
            var a = pila.Peek();
            var opciones = new List<Vector2Int>();
            foreach (var d in dirs)
            {
                int nx = a.x + d.x, ny = a.y + d.y;
                if (nx > 0 && nx < cols - 1 && ny > 0 && ny < filas - 1 && mapa[ny, nx] == 1)
                    opciones.Add(d);
            }
            if (opciones.Count == 0) { pila.Pop(); continue; }

            var e = opciones[rng.Next(opciones.Count)];
            Poner(a.x + e.x / 2, a.y + e.y / 2, id);
            Poner(a.x + e.x, a.y + e.y, id);
            pila.Push(new Vector2Int(a.x + e.x, a.y + e.y));
        }
    }

    void ConectarRegiones()
    {
        int[] padre = new int[numRegiones];
        for (int i = 0; i < numRegiones; i++) padre[i] = i;
        int Buscar(int a)
        {
            while (padre[a] != a) { padre[a] = padre[padre[a]]; a = padre[a]; }
            return a;
        }

        // paredes que separan dos regiones distintas
        var conectores = new List<(int x, int y, int a, int b)>();
        for (int y = 1; y < filas - 1; y++)
        {
            for (int x = 1; x < cols - 1; x++)
            {
                if (mapa[y, x] != 1) continue;
                if (mapa[y, x - 1] == 0 && mapa[y, x + 1] == 0 && region[y, x - 1] != region[y, x + 1])
                    conectores.Add((x, y, region[y, x - 1], region[y, x + 1]));
                else if (mapa[y - 1, x] == 0 && mapa[y + 1, x] == 0 && region[y - 1, x] != region[y + 1, x])
                    conectores.Add((x, y, region[y - 1, x], region[y + 1, x]));
            }
        }

        // barajar
        for (int i = conectores.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            var tmp = conectores[i]; conectores[i] = conectores[j]; conectores[j] = tmp;
        }

        // abrir una puerta solo si une regiones aún no conectadas
        foreach (var k in conectores)
        {
            int ra = Buscar(k.a), rb = Buscar(k.b);
            if (ra != rb) { mapa[k.y, k.x] = 0; padre[ra] = rb; }
            else if (rng.NextDouble() < probConexionExtra) mapa[k.y, k.x] = 0; // ciclo extra
        }
    }

    void QuitarCallejones()
    {
        for (int p = 0; p < pasadasQuitarCallejones; p++)
        {
            for (int y = 1; y < filas - 1; y++)
            {
                for (int x = 1; x < cols - 1; x++)
                {
                    if (mapa[y, x] != 0) continue;
                    int vecinos = (mapa[y - 1, x] == 0 ? 1 : 0) + (mapa[y + 1, x] == 0 ? 1 : 0)
                                + (mapa[y, x - 1] == 0 ? 1 : 0) + (mapa[y, x + 1] == 0 ? 1 : 0);
                    if (vecinos <= 1) mapa[y, x] = 1;
                }
            }
        }
    }

    // ---------- CONSTRUCCIÓN EN UNITY ----------
    Vector3 CeldaAMundo(int c, int f) => new Vector3(c * tamanoCelda, 0f, f * tamanoCelda);

    bool TocaSuelo(int f, int c)
    {
        for (int df = -1; df <= 1; df++)
            for (int dc = -1; dc <= 1; dc++)
            {
                int nf = f + df, nc = c + dc;
                if (nf >= 0 && nf < filas && nc >= 0 && nc < cols && mapa[nf, nc] == 0)
                    return true;
            }
        return false;
    }

    void Construir()
    {
        if (EsPisoJefe())
        {
            ConstruirArenaJefe();
            return;
        }

        // solo se crean paredes que se ven (las que tocan un suelo)
        for (int f = 0; f < filas; f++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (mapa[f, c] != 1 || !TocaSuelo(f, c)) continue;
                Vector3 pos = CeldaAMundo(c, f) + Vector3.up * (alturaPared / 2f);
                GameObject p = Instantiate(prefabPared, pos, Quaternion.identity, transform);
                p.transform.localScale = new Vector3(tamanoCelda, alturaPared, tamanoCelda);
                paredesInstanciadas.Add(p);
            }
        }

        if (suelo != null)
        {
            float ancho = cols * tamanoCelda, largo = filas * tamanoCelda;
            suelo.transform.position = new Vector3(ancho / 2f - tamanoCelda / 2f, -0.05f, largo / 2f - tamanoCelda / 2f);
            suelo.transform.localScale = new Vector3(ancho, 0.1f, largo); // si es cubo
        }

        // Fuerza a Unity a registrar las nuevas posiciones/escalas antes de hornear
        Physics.SyncTransforms();

        if (navMeshSurface != null) navMeshSurface.BuildNavMesh();

        // jugador en el centro de la primera sala
        if (jugador != null)
        {
            int cx = 1, cy = 1;
            if (salas.Count > 0)
            {
                var s = salas[0];
                cx = s.x + s.width / 2; cy = s.y + s.height / 2;
            }
            Vector3 posAproximada = CeldaAMundo(cx, cy) + Vector3.up * 2.0f;
            PosicionarJugadorEnNavMesh(posAproximada);
        }

        GenerarPuertas();
        GenerarEnemigos();
    }

    void GenerarPuertas()
    {
        if (salas.Count <= 1) return;

        List<int> salasDisponibles = new List<int>();
        for (int i = 1; i < salas.Count; i++)
            salasDisponibles.Add(i);

        // Barajar salas disponibles (excluyendo salas[0])
        for (int i = salasDisponibles.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            int tmp = salasDisponibles[i];
            salasDisponibles[i] = salasDisponibles[j];
            salasDisponibles[j] = tmp;
        }

        TipoModificadorPuerta[] tipos = new TipoModificadorPuerta[]
        {
            TipoModificadorPuerta.MasVida,
            TipoModificadorPuerta.MasDano,
            TipoModificadorPuerta.MasEnemigos,
            TipoModificadorPuerta.MasVelocidad
        };

        int puertasACrear = Mathf.Min(4, salasDisponibles.Count);
        List<int> salasRestantes = new List<int>(salasDisponibles);
        HashSet<Vector2Int> celdasPuertasOcupadas = new HashSet<Vector2Int>();

        for (int i = 0; i < puertasACrear; i++)
        {
            Vector3 pos = Vector3.zero;
            Quaternion rot = Quaternion.identity;
            int indiceSalaElegida = -1;
            Vector2Int celdaPuerta = Vector2Int.zero;

            for (int r = 0; r < salasRestantes.Count; r++)
            {
                int idxSala = salasRestantes[r];
                if (IntentarObtenerPosicionEnMuro(salas[idxSala], celdasPuertasOcupadas, out pos, out rot, out celdaPuerta))
                {
                    indiceSalaElegida = r;
                    break;
                }
            }

            if (indiceSalaElegida >= 0)
            {
                salasRestantes.RemoveAt(indiceSalaElegida);
                celdasPuertasOcupadas.Add(celdaPuerta);
            }
            else
            {
                RectInt salaRespaldo = salas[salasRestantes[0]];
                salasRestantes.RemoveAt(0);
                Vector2Int centro = CentroSala(salaRespaldo);
                celdasPuertasOcupadas.Add(centro);
                pos = CeldaAMundo(centro.x, centro.y);
                if (NavMesh.SamplePosition(pos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                    pos = hit.position;
            }

            TipoModificadorPuerta tipoSorteado = (TipoModificadorPuerta)rng.Next(tipos.Length);

            GameObject puertaObj;
            if (prefabPuerta != null)
            {
                puertaObj = Instantiate(prefabPuerta, pos, rot, transform);
            }
            else
            {
                puertaObj = new GameObject($"PortalPuerta_{tipoSorteado}_{i + 1}");
                puertaObj.transform.SetParent(transform);
                puertaObj.transform.SetPositionAndRotation(pos, rot);
            }

            PortalPuerta puerta = puertaObj.GetComponent<PortalPuerta>();
            if (puerta == null)
                puerta = puertaObj.AddComponent<PortalPuerta>();

            puerta.Configurar(tipoSorteado, this);
            puertasInstanciadas.Add(puertaObj);
        }
    }

    bool IntentarObtenerPosicionEnMuro(RectInt s, HashSet<Vector2Int> celdasOcupadas, out Vector3 posicion, out Quaternion rotacion, out Vector2Int celdaPuerta)
    {
        Vector2Int centro = CentroSala(s);
        int cx = centro.x;
        int cy = centro.y;

        if (cx < 0 || cx >= cols || cy < 0 || cy >= filas || mapa[cy, cx] != 0)
        {
            posicion = Vector3.zero;
            rotacion = Quaternion.identity;
            celdaPuerta = Vector2Int.zero;
            return false;
        }

        Vector2Int[] dirs =
        {
            new Vector2Int(0, 1),
            new Vector2Int(1, 0)
        };

        for (int i = dirs.Length - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            Vector2Int tmp = dirs[i];
            dirs[i] = dirs[j];
            dirs[j] = tmp;
        }

        int maxPasos = Mathf.Max(s.width, s.height) + 4;

        foreach (Vector2Int d in dirs)
        {
            int dx = d.x;
            int dy = d.y;
            int px = cx;
            int py = cy;

            for (int paso = 1; paso <= maxPasos; paso++)
            {
                int nx = cx + dx * paso;
                int ny = cy + dy * paso;

                if (nx < 0 || nx >= cols || ny < 0 || ny >= filas)
                    break;

                if (mapa[ny, nx] == 1)
                {
                    Vector2Int celdaAnterior = new Vector2Int(px, py);
                    if (!celdasOcupadas.Contains(celdaAnterior) && ContarVecinosLibres(px, py) >= 2)
                    {
                        Vector3 basePos = CeldaAMundo(px, py);
                        if (NavMesh.SamplePosition(basePos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                            basePos.y = hit.position.y;

                        posicion = basePos + new Vector3(dx, 0f, dy) * (tamanoCelda * 0.45f);
                        rotacion = Quaternion.LookRotation(new Vector3(-dx, 0f, -dy), Vector3.up);
                        celdaPuerta = celdaAnterior;
                        return true;
                    }
                    break;
                }

                px = nx;
                py = ny;
            }
        }

        posicion = Vector3.zero;
        rotacion = Quaternion.identity;
        celdaPuerta = Vector2Int.zero;
        return false;
    }

    int ContarVecinosLibres(int x, int y)
    {
        int libres = 0;
        if (x + 1 < cols && mapa[y, x + 1] == 0) libres++;
        if (x - 1 >= 0 && mapa[y, x - 1] == 0) libres++;
        if (y + 1 < filas && mapa[y + 1, x] == 0) libres++;
        if (y - 1 >= 0 && mapa[y - 1, x] == 0) libres++;
        return libres;
    }

    void PosicionarJugadorEnNavMesh(Vector3 posAproximada)
    {
        if (jugador == null) return;

        var agente = jugador.GetComponent<NavMeshAgent>();
        if (agente != null)
        {
            agente.enabled = false;

            // Busca el punto válido más cercano en el NavMesh
            UnityEngine.AI.NavMeshHit hit;
            if (UnityEngine.AI.NavMesh.SamplePosition(posAproximada, out hit, 10.0f, UnityEngine.AI.NavMesh.AllAreas))
            {
                jugador.position = hit.position; // Posición exacta anclada al suelo
            }
            else
            {
                jugador.position = posAproximada; // Respaldo en caso de error
            }

            agente.enabled = true;
        }
        else
        {
            jugador.position = posAproximada;
        }
    }

    void RestaurarPartidaGuardada(SaveData datos)
    {
        if (jugador == null || datos == null) return;

        PosicionarJugadorEnNavMesh(new Vector3(datos.posX, datos.posY, datos.posZ));

        PlayerStats stats = jugador.GetComponent<PlayerStats>();
        if (stats != null)
            stats.RestaurarEstado(datos.vidaActual, datos.manaActual);

        PotionUse potions = jugador.GetComponent<PotionUse>();
        if (potions != null)
            potions.RestaurarPociones(datos.pocionesVida, datos.pocionesMana);
    }

    void ExpandirPasillos()
    {
        int factor = 3;
        int nuevasFilas = filas * factor;
        int nuevasCols = cols * factor;
        int[,] nuevoMapa = new int[nuevasFilas, nuevasCols];

        // 1. Ampliar todo el laberinto (1 celda se vuelve un bloque de 3x3)
        for (int f = 0; f < filas; f++)
        {
            for (int c = 0; c < cols; c++)
            {
                int valor = mapa[f, c];
                for (int df = 0; df < factor; df++)
                    for (int dc = 0; dc < factor; dc++)
                        nuevoMapa[f * factor + df, c * factor + dc] = valor;
            }
        }

        // 2. Erosionar paredes: si una pared toca un pasillo, se convierte en pasillo
        int[,] mapaErosionado = (int[,])nuevoMapa.Clone();
        for (int f = 1; f < nuevasFilas - 1; f++)
        {
            for (int c = 1; c < nuevasCols - 1; c++)
            {
                if (nuevoMapa[f, c] == 1) // Es pared
                {
                    bool tocaSuelo = nuevoMapa[f - 1, c] == 0 || nuevoMapa[f + 1, c] == 0 ||
                                     nuevoMapa[f, c - 1] == 0 || nuevoMapa[f, c + 1] == 0;
                    if (tocaSuelo)
                    {
                        mapaErosionado[f, c] = 0; // El borde del muro se vuelve pasillo
                    }
                }
            }
        }

        // 3. Actualizar el mapa global con la nueva versión gigante
        mapa = mapaErosionado;
        filas = nuevasFilas;
        cols = nuevasCols;

        // 4. Escalar las posiciones de las salas
        for (int i = 0; i < salas.Count; i++)
        {
            var s = salas[i];
            salas[i] = new RectInt(s.x * factor, s.y * factor, s.width * factor, s.height * factor);
        }
    }

    // ---------- WAYPOINTS ----------
    Vector2Int CentroSala(RectInt s)
    {
        return new Vector2Int(s.x + s.width / 2, s.y + s.height / 2);
    }

    // Calcula, para cada celda, la distancia a la pared más cercana (BFS desde todas las paredes)
    void CalcularDistanciaPared()
    {
        distPared = new int[filas, cols];
        Queue<Vector2Int> cola = new Queue<Vector2Int>();

        for (int f = 0; f < filas; f++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (mapa[f, c] == 1) { distPared[f, c] = 0; cola.Enqueue(new Vector2Int(c, f)); }
                else distPared[f, c] = -1;
            }
        }

        while (cola.Count > 0)
        {
            Vector2Int a = cola.Dequeue();
            for (int df = -1; df <= 1; df++)
            {
                for (int dc = -1; dc <= 1; dc++)
                {
                    int nx = a.x + dc, ny = a.y + df;
                    if (nx < 0 || nx >= cols || ny < 0 || ny >= filas) continue;
                    if (distPared[ny, nx] != -1) continue;
                    distPared[ny, nx] = distPared[a.y, a.x] + 1;
                    cola.Enqueue(new Vector2Int(nx, ny));
                }
            }
        }
    }

    // Intenta primero con el margen pedido; si no hay camino, va bajando el margen
    List<Vector2Int> BuscarCamino(Vector2Int inicio, Vector2Int fin)
    {
        for (int margen = margenPared; margen >= 0; margen--)
        {
            List<Vector2Int> camino = BuscarCaminoConMargen(inicio, fin, margen);
            if (camino != null) return camino;
        }
        return null;
    }

    // BFS que solo pisa celdas con al menos 'margen' celdas de distancia a la pared
    List<Vector2Int> BuscarCaminoConMargen(Vector2Int inicio, Vector2Int fin, int margen)
    {
        Vector2Int[] dirs = { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1) };
        Vector2Int[,] padre = new Vector2Int[filas, cols];
        bool[,] visitado = new bool[filas, cols];

        Queue<Vector2Int> cola = new Queue<Vector2Int>();
        cola.Enqueue(inicio);
        visitado[inicio.y, inicio.x] = true;

        while (cola.Count > 0)
        {
            Vector2Int actual = cola.Dequeue();
            if (actual == fin)
            {
                List<Vector2Int> camino = new List<Vector2Int>();
                Vector2Int n = fin;
                while (n != inicio) { camino.Add(n); n = padre[n.y, n.x]; }
                camino.Add(inicio);
                camino.Reverse();
                return camino;
            }

            foreach (Vector2Int d in dirs)
            {
                int nx = actual.x + d.x, ny = actual.y + d.y;
                if (nx < 0 || nx >= cols || ny < 0 || ny >= filas) continue;
                if (mapa[ny, nx] != 0 || visitado[ny, nx]) continue;
                if (distPared[ny, nx] < margen) continue; // demasiado cerca de la pared
                visitado[ny, nx] = true;
                padre[ny, nx] = actual;
                cola.Enqueue(new Vector2Int(nx, ny));
            }
        }
        return null;
    }

    // Elige una sala de inicio y las salas más cercanas a ella; las ordena para formar un circuito
    List<int> ElegirSalasDeRuta(List<int> libres)
    {
        int cantidad = Mathf.Min(salasPorRuta, libres.Count);
        if (cantidad < 2) return null;

        int inicio = libres[rng.Next(libres.Count)];
        Vector2Int centroInicio = CentroSala(salas[inicio]);

        // las más cercanas a la sala de inicio
        List<int> candidatas = new List<int>(libres);
        candidatas.Remove(inicio);
        candidatas.Sort((a, b) =>
            (CentroSala(salas[a]) - centroInicio).sqrMagnitude.CompareTo(
            (CentroSala(salas[b]) - centroInicio).sqrMagnitude));

        List<int> elegidas = new List<int> { inicio };
        for (int i = 0; i < cantidad - 1; i++) elegidas.Add(candidatas[i]);

        // ordenar por vecino más cercano para que el recorrido no se cruce de más
        List<int> ordenadas = new List<int> { inicio };
        List<int> pendientes = new List<int>(elegidas);
        pendientes.Remove(inicio);
        while (pendientes.Count > 0)
        {
            Vector2Int ultimo = CentroSala(salas[ordenadas[ordenadas.Count - 1]]);
            int mejor = pendientes[0];
            float mejorDist = float.MaxValue;
            foreach (int idx in pendientes)
            {
                float d = (CentroSala(salas[idx]) - ultimo).sqrMagnitude;
                if (d < mejorDist) { mejorDist = d; mejor = idx; }
            }
            ordenadas.Add(mejor);
            pendientes.Remove(mejor);
        }
        return ordenadas;
    }

    // Crea los objetos Waypoint_N siguiendo el camino real entre las salas
    // y los agrupa bajo "Waypoints > Patrulla N" en la Jerarquía.
    Transform[] CrearRutaEntreSalas(List<int> indicesSalas, int numeroPatrulla)
    {
        // 1. Recorrido por el laberinto: sala A -> B -> C -> ... -> A
        List<Vector2Int> celdas = new List<Vector2Int>();
        for (int i = 0; i < indicesSalas.Count; i++)
        {
            Vector2Int a = CentroSala(salas[indicesSalas[i]]);
            Vector2Int b = CentroSala(salas[indicesSalas[(i + 1) % indicesSalas.Count]]);
            List<Vector2Int> camino = BuscarCamino(a, b);
            if (camino == null) continue;

            // un waypoint cada 'separacionWaypoints' celdas (el último punto es el inicio del siguiente tramo)
            for (int j = 0; j < camino.Count - 1; j += separacionWaypoints)
                celdas.Add(camino[j]);
        }

        if (celdas.Count < 2) return null;

        // 2. Crear los objetos en la Jerarquía
        if (raizWaypoints == null)
        {
            raizWaypoints = new GameObject("Waypoints").transform;
            raizWaypoints.SetParent(transform);
        }

        Transform grupo = new GameObject("Patrulla " + numeroPatrulla).transform;
        grupo.SetParent(raizWaypoints);

        Transform[] puntos = new Transform[celdas.Count];
        WaypointGizmo[] gizmos = new WaypointGizmo[celdas.Count];

        for (int i = 0; i < celdas.Count; i++)
        {
            GameObject wp = new GameObject("Waypoint_" + i);
            wp.transform.SetParent(grupo);
            wp.transform.position = CeldaAMundo(celdas[i].x, celdas[i].y) + Vector3.up * 0.5f;
            gizmos[i] = wp.AddComponent<WaypointGizmo>();
            puntos[i] = wp.transform;
        }

        // cada waypoint apunta al siguiente (circuito cerrado) para dibujar las líneas
        for (int i = 0; i < puntos.Length; i++)
            gizmos[i].siguiente = puntos[(i + 1) % puntos.Length];

        return puntos;
    }

    // ---------- ENEMIGOS ----------
    void GenerarEnemigos()
    {
        // Filtrar la lista para ignorar los espacios vacíos (None)
        List<GameObject> enemigosValidos = new List<GameObject>();
        foreach (GameObject prefab in prefabsEnemigos)
            if (prefab != null) enemigosValidos.Add(prefab);

        if (enemigosValidos.Count == 0)
        {
            Debug.LogWarning("No se generaron enemigos porque la lista está vacía o todos los espacios dicen 'None'.");
            ReiniciarMultiplicadoresTemporales();
            return;
        }
        if (jugador == null)
        {
            ReiniciarMultiplicadoresTemporales();
            return;
        }

        float multVidaTotal = multVidaBaseAcumulado * multVidaTempActiva;
        float multDanoTotal = multDanoBaseAcumulado * multDanoTempActiva;
        float multVelocidadTotal = multVelocidadTempActiva;
        int baseEnemigos = Mathf.Max(30, cantidadEnemigos);
        float multCantidad = Mathf.Max(1f, multCantidadTempActiva);
        int topeEscena = Mathf.Max(30, maxEnemigosEnEscena);
        int objetivoEnemigos = Mathf.Min(topeEscena, Mathf.RoundToInt(baseEnemigos * multCantidad));

        CalcularDistanciaPared();

        // ---------- 1. PATRULLAS (waypoints entre varias salas) ----------
        int creadosEnPatrulla = 0;

        // salas disponibles (se excluye la 0, que es la del jugador)
        List<int> libres = new List<int>();
        for (int i = 1; i < salas.Count; i++) libres.Add(i);

        for (int p = 0; p < cantidadPatrullas && creadosEnPatrulla < objetivoEnemigos; p++)
        {
            List<int> salasRuta = ElegirSalasDeRuta(libres);
            if (salasRuta == null)
            {
                Debug.LogWarning($"No hay salas suficientes: se crearon {p} patrullas (pediste {cantidadPatrullas}).");
                break;
            }

            Transform[] ruta = CrearRutaEntreSalas(salasRuta, p + 1);
            foreach (int idx in salasRuta) libres.Remove(idx); // una sala no se comparte entre patrullas
            if (ruta == null) continue;

            for (int k = 0; k < enemigosPorPatrulla && creadosEnPatrulla < objetivoEnemigos; k++)
            {
                // reparte el grupo a lo largo de toda la ruta
                int indiceInicio = (k * ruta.Length) / enemigosPorPatrulla;
                Vector3 offset = new Vector3((float)rng.NextDouble() - 0.5f, 0f, (float)rng.NextDouble() - 0.5f);
                Vector3 pos = ruta[indiceInicio].position + offset + Vector3.up * 0.5f;

                GameObject prefab = enemigosValidos[rng.Next(enemigosValidos.Count)];
                GameObject enemigo = InstanciarEnemigoEscalado(prefab, pos, multVidaTotal, multDanoTotal, multVelocidadTotal);
                EnemyBase script = enemigo.GetComponent<EnemyBase>();
                if (script != null)
                    script.AsignarRuta(ruta, indiceInicio);

                creadosEnPatrulla++;
            }
        }

        // ---------- 2. ENEMIGOS ERRANTES (el resto) ----------
        int errantes = Mathf.Max(0, objetivoEnemigos - creadosEnPatrulla);

        List<Vector2Int> celdasSuelo = new List<Vector2Int>();
        for (int f = 0; f < filas; f++)
            for (int c = 0; c < cols; c++)
                if (mapa[f, c] == 0) celdasSuelo.Add(new Vector2Int(c, f));

        if (celdasSuelo.Count == 0)
        {
            ReiniciarMultiplicadoresTemporales();
            return;
        }

        int enemigosCreados = 0;
        int intentos = 0;

        while (enemigosCreados < errantes && intentos < errantes * 3)
        {
            intentos++;
            Vector2Int celdaAzar = celdasSuelo[rng.Next(celdasSuelo.Count)];

            // Evitar la primera sala
            if (salas.Count > 0)
            {
                var s = salas[0];
                if (celdaAzar.x >= s.x && celdaAzar.x < s.x + s.width &&
                    celdaAzar.y >= s.y && celdaAzar.y < s.y + s.height)
                    continue;
            }

            Vector3 pos = CeldaAMundo(celdaAzar.x, celdaAzar.y) + Vector3.up * 1f;
            GameObject prefab = enemigosValidos[rng.Next(enemigosValidos.Count)];
            InstanciarEnemigoEscalado(prefab, pos, multVidaTotal, multDanoTotal, multVelocidadTotal);

            enemigosCreados++;
        }

        ReiniciarMultiplicadoresTemporales();
    }

    GameObject InstanciarEnemigoEscalado(GameObject prefab, Vector3 pos, float multVida, float multDano, float multVelocidad)
    {
        GameObject enemigo = Instantiate(prefab, pos, Quaternion.identity, transform);
        enemigosInstanciados.Add(enemigo);

        EnemyHealth health = enemigo.GetComponent<EnemyHealth>();
        if (health != null)
            health.AplicarMultiplicadorVida(multVida);

        EnemyBase script = enemigo.GetComponent<EnemyBase>();
        if (script != null)
        {
            script.Inicializar(jugador);
            script.AplicarMultiplicadoresCombate(multDano, multVelocidad);
        }

        return enemigo;
    }

    public void RegistrarEnemigo(GameObject enemigo)
    {
        if (enemigo != null && !enemigosInstanciados.Contains(enemigo))
            enemigosInstanciados.Add(enemigo);
    }

    // ---------- ARENA DE JEFE (CADA 5 PISOS) ----------
    void GenerarArenaJefe()
    {
        int dim = tamanoArenaJefe % 2 == 0 ? tamanoArenaJefe + 1 : tamanoArenaJefe;
        filas = dim;
        cols = dim;

        mapa = new int[filas, cols];
        region = new int[filas, cols];
        for (int f = 0; f < filas; f++)
            for (int c = 0; c < cols; c++) { mapa[f, c] = 1; region[f, c] = -1; }

        numRegiones = 1;
        salas.Clear();

        int centro = dim / 2;
        int mitadBrazo = Mathf.Max(1, anchoBrazoCruz / 2);

        for (int f = 1; f < filas - 1; f++)
        {
            for (int c = 1; c < cols - 1; c++)
            {
                bool enBrazoVertical = c >= centro - mitadBrazo && c <= centro + mitadBrazo;
                bool enBrazoHorizontal = f >= centro - mitadBrazo && f <= centro + mitadBrazo;
                if (enBrazoVertical || enBrazoHorizontal)
                {
                    mapa[f, c] = 0;
                    region[f, c] = 0;
                }
            }
        }

        salas.Add(new RectInt(centro - mitadBrazo, 1, anchoBrazoCruz, filas - 2));
        salas.Add(new RectInt(1, centro - mitadBrazo, cols - 2, anchoBrazoCruz));
    }

    void ConstruirArenaJefe()
    {
        puertasJefeDesplegadas = false;

        int centro = filas / 2;
        int mitadBrazo = Mathf.Max(1, anchoBrazoCruz / 2);

        // 1. Suelo en forma de cruz (ocultando temporalmente el suelo rectangular completo para exponer la lava)
        CrearSueloCruz(centro, mitadBrazo);

        // 2. Paredes exteriores del perímetro 23x23
        if (prefabPared != null)
        {
            for (int f = 0; f < filas; f++)
            {
                for (int c = 0; c < cols; c++)
                {
                    bool esBordeExterior = f == 0 || f == filas - 1 || c == 0 || c == cols - 1;
                    if (!esBordeExterior) continue;

                    Vector3 pos = CeldaAMundo(c, f) + Vector3.up * (alturaPared / 2f);
                    GameObject p = Instantiate(prefabPared, pos, Quaternion.identity, transform);
                    p.transform.localScale = new Vector3(tamanoCelda, alturaPared, tamanoCelda);
                    paredesInstanciadas.Add(p);
                }
            }
        }

        // 3. 4 fosos de lava transitables con daño continuo en las esquinas
        CrearFososLava(centro, mitadBrazo);

        // 4. Hornear NavMesh sobre toda la arena (23x23, incluyendo los fosos de lava)
        Physics.SyncTransforms();
        if (navMeshSurface != null)
        {
            if (!collectObjectsGuardado)
            {
                collectObjectsOriginal = navMeshSurface.collectObjects;
                collectObjectsGuardado = true;
            }
            navMeshSurface.collectObjects = CollectObjects.All;
            if (suelo != null)
                navMeshSurface.layerMask |= (1 << suelo.layer);

            navMeshSurface.RemoveData();
            navMeshSurface.BuildNavMesh();
        }

        // 5. Posicionar jugador al extremo Sur de la cruz
        if (jugador != null)
        {
            Vector3 posJugador = CeldaAMundo(centro, 2) + Vector3.up * 2.0f;
            PosicionarJugadorEnNavMesh(posJugador);
        }

        // 6. Instanciar Jefe en el extremo Norte (las 4 puertas aparecerán al derrotarlo)
        InstanciarJefeEnArena(centro, filas - 3);
        ReiniciarMultiplicadoresTemporales();
    }

    void CrearSueloCruz(int centro, int mitadBrazo)
    {
        // Mantener 'suelo' activo porque NavMeshSurface está adjunto a él; solo ocultar su visual y collider
        if (suelo != null)
        {
            if (!suelo.activeSelf) suelo.SetActive(true);

            Renderer rs = suelo.GetComponent<Renderer>();
            if (rs != null) rs.enabled = false;

            Collider cs = suelo.GetComponent<Collider>();
            if (cs != null) cs.enabled = false;
        }

        float anchoBrazo = (mitadBrazo * 2 + 1) * tamanoCelda;
        float largoBrazo = (filas - 2) * tamanoCelda;
        Vector3 centroMundo = CeldaAMundo(centro, centro);

        CrearBloqueSueloCruz("ArenaSuelo_Vertical", new Vector3(centroMundo.x, -0.05f, centroMundo.z), new Vector3(anchoBrazo, 0.1f, largoBrazo));
        CrearBloqueSueloCruz("ArenaSuelo_Horizontal", new Vector3(centroMundo.x, -0.05f, centroMundo.z), new Vector3(largoBrazo, 0.1f, anchoBrazo));
    }

    void CrearBloqueSueloCruz(string nombre, Vector3 pos, Vector3 escala)
    {
        GameObject bloque = GameObject.CreatePrimitive(PrimitiveType.Cube);
        if (suelo != null)
        {
            bloque.layer = suelo.layer;
            bloque.tag = suelo.tag;

            Renderer rSrc = suelo.GetComponent<Renderer>();
            Renderer rDst = bloque.GetComponent<Renderer>();
            if (rSrc != null && rDst != null)
                rDst.sharedMaterial = rSrc.sharedMaterial;

            Collider cSrc = suelo.GetComponent<Collider>();
            BoxCollider boxDst = bloque.GetComponent<BoxCollider>();
            if (boxDst != null)
            {
                boxDst.enabled = true;
                if (cSrc != null)
                    boxDst.sharedMaterial = cSrc.sharedMaterial;
            }
        }
        else
        {
            BoxCollider boxDst = bloque.GetComponent<BoxCollider>();
            if (boxDst != null) boxDst.enabled = true;
        }

        if (navMeshSurface != null)
            navMeshSurface.layerMask |= (1 << bloque.layer);

        bloque.name = nombre;
        bloque.transform.SetParent(transform);
        bloque.transform.position = pos;
        bloque.transform.localScale = escala;
        objetosArenaJefe.Add(bloque);
    }

    void CrearFososLava(int centro, int mitadBrazo)
    {
        int tamEsquina = centro - mitadBrazo - 1; // 7 celdas por esquina en 23x23 con brazo de 7
        if (tamEsquina <= 0) return;

        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material matLava = new Material(urpLit);
        Texture2D texLava = CrearTexturaLavaProcedural(256);

        Color colorLavaBase = Color.white;
        matLava.color = colorLavaBase;
        matLava.mainTexture = texLava;
        matLava.mainTextureScale = new Vector2(3f, 3f);
        if (matLava.HasProperty("_BaseColor")) matLava.SetColor("_BaseColor", colorLavaBase);
        if (matLava.HasProperty("_BaseMap"))
        {
            matLava.SetTexture("_BaseMap", texLava);
            matLava.SetTextureScale("_BaseMap", new Vector2(3f, 3f));
        }
        matLava.EnableKeyword("_EMISSION");
        if (matLava.HasProperty("_EmissionColor")) matLava.SetColor("_EmissionColor", new Color(2.4f, 0.85f, 0.25f));
        if (matLava.HasProperty("_EmissionMap"))
        {
            matLava.SetTexture("_EmissionMap", texLava);
            matLava.SetTextureScale("_EmissionMap", new Vector2(3f, 3f));
        }

        float ladoLava = tamEsquina * tamanoCelda;
        float centroBajo = (1 + tamEsquina) * 0.5f;
        float centroAlto = (centro + mitadBrazo + 1 + (filas - 2)) * 0.5f;

        Vector2[] centrosEsquinas =
        {
            new Vector2(centroBajo, centroBajo),
            new Vector2(centroAlto, centroBajo),
            new Vector2(centroBajo, centroAlto),
            new Vector2(centroAlto, centroAlto)
        };

        for (int i = 0; i < centrosEsquinas.Length; i++)
        {
            Vector2 c = centrosEsquinas[i];
            GameObject lava = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lava.name = $"LavaFoso_{i + 1}";
            lava.transform.SetParent(transform);
            lava.transform.position = new Vector3(c.x * tamanoCelda, -0.15f, c.y * tamanoCelda);
            lava.transform.localScale = new Vector3(ladoLava, 0.1f, ladoLava);

            if (suelo != null)
            {
                lava.layer = suelo.layer;
                lava.tag = suelo.tag;
            }

            Renderer rl = lava.GetComponent<Renderer>();
            if (rl != null) rl.sharedMaterial = matLava;

            // Trigger de daño continuo (altura 2m en mundo) sin bloquear NavMesh ni raycasts del suelo
            GameObject triggerObj = new GameObject($"TriggerLava_{i + 1}");
            triggerObj.layer = LayerMask.NameToLayer("Ignore Raycast");
            triggerObj.transform.SetParent(lava.transform, false);
            triggerObj.transform.localPosition = new Vector3(0f, 10f, 0f);

            BoxCollider triggerCol = triggerObj.AddComponent<BoxCollider>();
            triggerCol.isTrigger = true;
            triggerCol.size = new Vector3(1f, 20f, 1f);

            triggerObj.AddComponent<ZonaLava>();
            objetosArenaJefe.Add(lava);
        }
    }

    Texture2D CrearTexturaLavaProcedural(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Repeat;

        Color rocaOscura = new Color(0.10f, 0.03f, 0.02f, 1f);
        Color magmaNaranja = new Color(1.0f, 0.34f, 0.04f, 1f);
        Color magmaAmarillo = new Color(1.0f, 0.85f, 0.22f, 1f);

        Color[] pixeles = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            float v = (float)y / size;
            for (int x = 0; x < size; x++)
            {
                float u = (float)x / size;
                float n1 = Mathf.PerlinNoise(u * 4f + 1.3f, v * 4f + 2.7f);
                float n2 = Mathf.PerlinNoise(u * 9f + 7.1f, v * 9f + 4.9f) * 0.5f;
                float n3 = Mathf.PerlinNoise(u * 18f + 13.7f, v * 18f + 9.3f) * 0.25f;
                float ruido = (n1 + n2 + n3) / 1.75f;

                // Vetas brillantes en los valles/grietas de la corteza volcánica
                float grieta = 1f - Mathf.Abs(ruido * 2f - 1f);
                grieta = Mathf.Pow(Mathf.Clamp01(grieta), 2.2f);

                Color c = Color.Lerp(rocaOscura, magmaNaranja, Mathf.SmoothStep(0.25f, 0.75f, grieta));
                c = Color.Lerp(c, magmaAmarillo, Mathf.SmoothStep(0.72f, 0.98f, grieta));
                pixeles[y * size + x] = c;
            }
        }

        tex.SetPixels(pixeles);
        tex.Apply();
        return tex;
    }

    void InstanciarJefeEnArena(int celdaX, int celdaZ)
    {
        if (prefabJefe == null)
        {
            Debug.LogWarning("GeneradorNivel: prefabJefe no está asignado en el Inspector.");
            return;
        }

        Vector3 posJefe = CeldaAMundo(celdaX, celdaZ) + Vector3.up * 0.5f;
        if (NavMesh.SamplePosition(posJefe, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            posJefe = hit.position + Vector3.up * 0.1f;

        float multVidaTotal = multVidaBaseAcumulado * multVidaTempActiva;
        float multDanoTotal = multDanoBaseAcumulado * multDanoTempActiva;
        float multVelocidadTotal = multVelocidadTempActiva;

        GameObject jefe = Instantiate(prefabJefe, posJefe, Quaternion.LookRotation(Vector3.back), transform);
        enemigosInstanciados.Add(jefe);

        BossController bossCtrl = jefe.GetComponent<BossController>();
        if (bossCtrl != null)
        {
            if (jugador != null) bossCtrl.Inicializar(jugador);
            bossCtrl.ConfigurarParaPiso(pisoActual, multVidaTotal, multDanoTotal, multVelocidadTotal, prefabsEnemigos);
        }
        else
        {
            EnemyHealth health = jefe.GetComponent<EnemyHealth>();
            if (health != null) health.AplicarMultiplicadorVida(multVidaTotal);
            EnemyBase eb = jefe.GetComponent<EnemyBase>();
            if (eb != null && jugador != null)
            {
                eb.Inicializar(jugador);
                eb.AplicarMultiplicadoresCombate(multDanoTotal, multVelocidadTotal);
            }
        }
    }

    public void AlDerrotarJefe()
    {
        if (puertasJefeDesplegadas) return;
        puertasJefeDesplegadas = true;

        int centro = filas / 2;
        Vector2Int[] puntosPuertas =
        {
            new Vector2Int(centro, filas - 2), // Norte
            new Vector2Int(cols - 2, centro),  // Este
            new Vector2Int(1, centro),         // Oeste
            new Vector2Int(centro, 1)          // Sur
        };

        Vector3[] direccionesHaciaCentro =
        {
            Vector3.back,
            Vector3.left,
            Vector3.right,
            Vector3.forward
        };

        TipoModificadorPuerta[] tipos =
        {
            TipoModificadorPuerta.MasVida,
            TipoModificadorPuerta.MasDano,
            TipoModificadorPuerta.MasEnemigos,
            TipoModificadorPuerta.MasVelocidad
        };

        for (int i = 0; i < puntosPuertas.Length; i++)
        {
            Vector3 pos = CeldaAMundo(puntosPuertas[i].x, puntosPuertas[i].y);
            if (NavMesh.SamplePosition(pos, out NavMeshHit hit, 4f, NavMesh.AllAreas))
                pos = hit.position;

            Quaternion rot = Quaternion.LookRotation(direccionesHaciaCentro[i], Vector3.up);
            TipoModificadorPuerta tipo = tipos[i % tipos.Length];

            GameObject puertaObj;
            if (prefabPuerta != null)
            {
                puertaObj = Instantiate(prefabPuerta, pos, rot, transform);
            }
            else
            {
                puertaObj = new GameObject($"PortalPuerta_Jefe_{tipo}_{i + 1}");
                puertaObj.transform.SetParent(transform);
                puertaObj.transform.SetPositionAndRotation(pos, rot);
            }

            PortalPuerta puerta = puertaObj.GetComponent<PortalPuerta>();
            if (puerta == null)
                puerta = puertaObj.AddComponent<PortalPuerta>();

            puerta.Configurar(tipo, this);
            puertasInstanciadas.Add(puertaObj);
        }
    }
}