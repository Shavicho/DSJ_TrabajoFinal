using System.Collections.Generic;
using UnityEngine;

public class PiroclastoProyectil : MonoBehaviour
{
    public const float Gravedad = 9.81f;
    const float DURACION_EXPLOSION = 0.3f;

    // Transparencia de la zona de impacto: 0 = invisible, 1 = sólido
    const float ALPHA_ANILLO = 0.35f;
    const float ALPHA_RELLENO = 0.4f;

    private Vector3 p0;        // posición inicial
    private Vector3 u;         // velocidad inicial
    private Vector3 g;         // gravedad
    private float alturaSuelo;
    private float dano;
    private float radio;
    private bool esCritico;
    private bool esProyectilEnemigo;

    private float tActual;
    private float tImpacto;
    private Vector3 puntoImpacto;
    private bool impactado;
    private float tiempoExplosion;

    private GameObject anillo;   // círculo exterior (zona de impacto)
    private GameObject relleno;  // círculo interior que se llena hasta el impacto

    public void Init(Vector3 posInicial, Vector3 velInicial, float alturaDelSuelo, float danoImpacto, float radioImpacto, bool critico = false, bool esEnemigo = false)
    {
        p0 = posInicial;
        u = velInicial;
        g = new Vector3(0f, -Gravedad, 0f);
        alturaSuelo = alturaDelSuelo;
        dano = danoImpacto;
        radio = radioImpacto;
        esCritico = critico;
        esProyectilEnemigo = esEnemigo;

        // PREDICCIÓN: antes de moverse, ya se sabe cuándo y dónde va a caer
        tImpacto = CalcularTiempoImpacto();
        puntoImpacto = PosicionEn(tImpacto);
        puntoImpacto.y = alturaSuelo;

        CrearIndicador();
        transform.position = p0;
    }

    // Ecuación de trayectoria:  p(t) = p0 + u*t + g*t²/2
    Vector3 PosicionEn(float t)
    {
        return p0 + u * t + g * (t * t / 2f);
    }

    // Tiempo en que el proyectil llega a la altura del suelo (fórmula de la clase):
    //   ti = ( -uy ± sqrt( uy² - 2·gy·(py0 - pyt) ) ) / gy
    // Se toma el mayor tiempo, que es cuando el proyectil va descendiendo.
    float CalcularTiempoImpacto()
    {
        float uy = u.y;
        float gy = g.y;

        float discriminante = uy * uy - 2f * gy * (p0.y - alturaSuelo);
        if (discriminante < 0f) return 0f; // no llega al suelo (no debería pasar)

        float raiz = Mathf.Sqrt(discriminante);
        float t1 = (-uy + raiz) / gy;
        float t2 = (-uy - raiz) / gy;
        return Mathf.Max(t1, t2);
    }

    void Update()
    {
        if (impactado)
        {
            ActualizarExplosion();
            return;
        }

        tActual += Time.deltaTime;
        if (tActual >= tImpacto)
        {
            Impactar();
            return;
        }

        transform.position = PosicionEn(tActual);

        // Orientar el proyectil según su velocidad instantánea: v(t) = u + g·t
        Vector3 velocidadActual = u + g * tActual;
        if (velocidadActual.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(velocidadActual);

        // El círculo interior se llena hasta el momento del impacto
        float progreso = tImpacto > 0f ? tActual / tImpacto : 1f;
        float d = Mathf.Max(0.01f, radio * 2f * progreso);
        relleno.transform.localScale = new Vector3(d, 0.01f, d);
    }

    void Impactar()
    {
        impactado = true;
        transform.position = puntoImpacto;

        // Ocultar el proyectil
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            r.enabled = false;

        // Daño en área: si es del jugador daña enemigos; si es enemigo daña al jugador y sus zombis
        Collider[] cols = Physics.OverlapSphere(puntoImpacto + Vector3.up * 1f, radio);
        if (esProyectilEnemigo)
        {
            HashSet<PlayerStats> jugadoresGolpeados = new HashSet<PlayerStats>();
            HashSet<MinionHealth> minionsGolpeados = new HashSet<MinionHealth>();
            foreach (Collider col in cols)
            {
                if (col.CompareTag("Player"))
                {
                    PlayerStats ps = col.GetComponentInParent<PlayerStats>();
                    if (ps != null && jugadoresGolpeados.Add(ps))
                        ps.TakeDamage(dano);
                }
                else
                {
                    MinionHealth mh = col.GetComponentInParent<MinionHealth>();
                    if (mh != null && !mh.IsDead && minionsGolpeados.Add(mh))
                        mh.TakeDamage(dano);
                }
            }
        }
        else
        {
            HashSet<EnemyHealth> golpeados = new HashSet<EnemyHealth>();
            foreach (Collider col in cols)
            {
                if (!col.CompareTag("Enemy")) continue;

                EnemyHealth vida = col.GetComponentInParent<EnemyHealth>();
                if (vida != null && golpeados.Add(vida))
                {
                    vida.TakeDamage(dano);
                    HechizoBase.AplicarRoboVidaHechizo(dano);
                }
            }

            if (esCritico && golpeados.Count > 0)
            {
                Debug.Log($"<color=#FFD700>[CRÍTICO!]</color> Piroclasto infligió {dano:0.#} de daño en área a {golpeados.Count} enemigo(s).");
                if (relleno != null)
                {
                    Renderer r = relleno.GetComponent<Renderer>();
                    if (r != null) r.material.color = new Color(1f, 0.85f, 0.15f, ALPHA_RELLENO);
                }
            }
        }

        relleno.transform.localScale = new Vector3(radio * 2f, 0.01f, radio * 2f);
    }

    void ActualizarExplosion()
    {
        tiempoExplosion += Time.deltaTime;
        float k = Mathf.Clamp01(tiempoExplosion / DURACION_EXPLOSION);

        // La explosión se expande un poco...
        float d = radio * 2f * (1f + 0.2f * k);
        relleno.transform.localScale = new Vector3(d, 0.01f, d);

        // ...y se desvanece poco a poco en lugar de desaparecer de golpe
        PonerAlpha(relleno, Mathf.Lerp(ALPHA_RELLENO, 0f, k));
        PonerAlpha(anillo, Mathf.Lerp(ALPHA_ANILLO, 0f, k));

        if (tiempoExplosion >= DURACION_EXPLOSION)
            Destroy(gameObject);
    }

    void CrearIndicador()
    {
        anillo = CrearDisco(new Color(0.55f, 0.05f, 0.05f, ALPHA_ANILLO), 0.03f);
        anillo.transform.localScale = new Vector3(radio * 2f, 0.01f, radio * 2f);

        relleno = CrearDisco(new Color(1f, 0.25f, 0.1f, ALPHA_RELLENO), 0.06f);
        relleno.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
    }

    GameObject CrearDisco(Color color, float alturaExtra)
    {
        GameObject disco = GameObject.CreatePrimitive(PrimitiveType.Cylinder);

        Collider col = disco.GetComponent<Collider>();
        if (col != null) Destroy(col);

        disco.transform.position = new Vector3(puntoImpacto.x, alturaSuelo + alturaExtra, puntoImpacto.z);

        // Material que admite transparencia (el material por defecto de la primitiva no la admite)
        Renderer rend = disco.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = color;
        rend.material = mat;
        rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        rend.receiveShadows = false;

        return disco;
    }

    void PonerAlpha(GameObject disco, float alpha)
    {
        if (disco == null) return;
        Renderer rend = disco.GetComponent<Renderer>();
        Color c = rend.material.color;
        c.a = alpha;
        rend.material.color = c;
    }

    void OnDestroy()
    {
        if (anillo != null) Destroy(anillo);
        if (relleno != null) Destroy(relleno);
    }
}