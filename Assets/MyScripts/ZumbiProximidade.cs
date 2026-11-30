using UnityEngine;

public class ZumbiProximidade : MonoBehaviour
{
    public float distanciaSpawn = 10f;     // entra nesse raio -> zumbi aparece e age
    public float distanciaQuebra = 18f;    // passa desse raio -> zumbi some para economizar
    public bool comecarDesativado = true;

    private Transform player;
    private ZumbiController zumbiController;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    private Collider2D[] colliders;
    private bool estaAtivo;

    void Awake()
    {
        zumbiController = GetComponent<ZumbiController>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();
        colliders = GetComponentsInChildren<Collider2D>();
    }

    void Start()
    {
        GameObject objPlayer = GameObject.FindGameObjectWithTag("Player");
        if (objPlayer != null)
        {
            player = objPlayer.transform;
        }

        DefinirEstado(!comecarDesativado);
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector2.Distance(transform.position, player.position);

        if (!estaAtivo && dist <= distanciaSpawn)
        {
            DefinirEstado(true);
        }
        else if (estaAtivo && dist > distanciaQuebra)
        {
            DefinirEstado(false);
        }
    }

    void DefinirEstado(bool ativo)
    {
        estaAtivo = ativo;

        if (zumbiController != null) zumbiController.enabled = ativo;
        if (anim != null) anim.enabled = ativo;
        if (sr != null) sr.enabled = ativo;

        if (rb != null)
        {
            rb.simulated = ativo;
            if (!ativo) rb.linearVelocity = Vector2.zero; // ou rb.velocity = Vector2.zero em versões antigas
        }

        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i] != null) colliders[i].enabled = ativo;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, distanciaSpawn);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanciaQuebra);
    }
}