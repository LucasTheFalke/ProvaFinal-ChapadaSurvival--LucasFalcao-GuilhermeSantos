using UnityEngine;

public class ZumbiController : MonoBehaviour //Nota do DEV: Vale ressaltar que esse código foi construido com auxílio de vibe coding(IA), com alterações e ajustes do desenvolvedor :)
{
    public float speed = 0.5f;          
    public float rangeDeteccao = 5f;   

    [Header("Vida")]
    public int vidaMaxima = 30;         
    public int danoPorTiro = 10;       
    [Header("Atordoamento")]
    public float duracaoAtordoamento = 0.6f;    
    public float velocidadeRecuo = 1f;          
    public Color corAtordoado = new Color(1f, 0.55f, 0.55f, 1f);   
    [Header("Ataque")]
    public float distanciaAtaque = 0.7f;   
    public int danoAtaque = 10;             
    public float duracaoAtaque = 0.6f;      
    public float intervaloAtaque = 1.5f;   

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    private Color corOriginal;
    private PlayerController jogador;
    private MenuInicialUI menuUI;
    private Vector2 movementDirection;
    private Vector2 direcaoRecuo;
    private int vidaAtual;
    private bool morto;
    private bool temAnimacaoDeDano;
    private float fimDoAtordoamento;
    private float fimDoAtaque;
    private float proximoAtaque;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) corOriginal = sr.color;

        vidaAtual = vidaMaxima;

        temAnimacaoDeDano = TemParametro("LevarDano");

        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
        }

        GameObject objetoPlayer = GameObject.FindGameObjectWithTag("Player");
        if (objetoPlayer != null) jogador = objetoPlayer.GetComponent<PlayerController>();

        menuUI = FindFirstObjectByType<MenuInicialUI>();
    }

    void Update()
    {
        if (morto || jogador == null) return;

        movementDirection = Vector2.zero;

        bool atordoado = Time.time < fimDoAtordoamento;
        DefinirCor(atordoado ? corAtordoado : corOriginal);

        if (atordoado)
        {
            anim.speed = temAnimacaoDeDano ? 1f : 0f;
            return;
        }

        if (Time.time < fimDoAtaque)
        {
            anim.speed = 1f;
            return;
        }

        if (jogador.EstaMorto())
        {
            anim.speed = 0f;
            return;
        }

        Vector2 posJogador = jogador.transform.position;
        float distancia = Vector2.Distance(rb.position, posJogador);
        Vector2 direcaoAteJogador = (posJogador - rb.position).normalized;

        if (distancia <= distanciaAtaque)
        {
            if (Time.time >= proximoAtaque) Atacar(direcaoAteJogador);
            else anim.speed = 0f;
            return;
        }

        if (distancia <= rangeDeteccao)
        {
            movementDirection = direcaoAteJogador;
            DefinirDirecaoAnimacao(direcaoAteJogador);
        }

        anim.speed = movementDirection != Vector2.zero ? 1f : 0f;
    }

    void FixedUpdate()
    {
        if (morto || rb == null) return;

        if (Time.time < fimDoAtordoamento)
        {
            float restante = (fimDoAtordoamento - Time.time) / Mathf.Max(0.01f, duracaoAtordoamento);
            rb.MovePosition(rb.position + direcaoRecuo * velocidadeRecuo * restante * Time.fixedDeltaTime);
            return;
        }

        if (movementDirection != Vector2.zero)
        {
            rb.MovePosition(rb.position + movementDirection * speed * Time.fixedDeltaTime);
        }
    }

    void Atacar(Vector2 direcaoAteJogador)
    {
        proximoAtaque = Time.time + intervaloAtaque;
        fimDoAtaque = Time.time + duracaoAtaque;

        DefinirDirecaoAnimacao(direcaoAteJogador);
        anim.speed = 1f;
        anim.SetTrigger("Atacar");

        jogador.ReceberDano(danoAtaque);
    }

    public void ReceberTiro(Vector2 direcaoTiro)
    {
        if (morto) return;

        vidaAtual -= danoPorTiro;

        if (vidaAtual > 0)
        {
            movementDirection = Vector2.zero;
            fimDoAtordoamento = Time.time + duracaoAtordoamento;
            fimDoAtaque = 0f;
            direcaoRecuo = direcaoTiro.normalized;

            if (rb != null && rb.bodyType == RigidbodyType2D.Dynamic) rb.linearVelocity = Vector2.zero;

            anim.speed = temAnimacaoDeDano ? 1f : 0f;
            if (temAnimacaoDeDano) anim.SetTrigger("LevarDano");
            return;
        }

        morto = true;
        movementDirection = Vector2.zero;
        direcaoRecuo = Vector2.zero;
        DefinirCor(corOriginal);  

        if (menuUI != null) menuUI.RegistrarZumbiEliminado();

        DesativarFisicaEColisoes();

        anim.speed = 1f;
        anim.SetTrigger("Morrer");
    }

    void DesativarFisicaEColisoes()
    {
        Collider2D[] colisores = GetComponentsInChildren<Collider2D>();
        foreach (Collider2D col in colisores)
        {
            col.enabled = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = false;
            Destroy(rb);
            rb = null;
        }
    }

    void DefinirDirecaoAnimacao(Vector2 direcao)
    {
        float angulo = Mathf.Round(Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg / 45f) * 45f * Mathf.Deg2Rad;

        anim.SetFloat("Horizontal", Mathf.Round(Mathf.Cos(angulo)));
        anim.SetFloat("Vertical", Mathf.Round(Mathf.Sin(angulo)));
    }

    void DefinirCor(Color cor)
    {
        if (sr != null) sr.color = cor;
    }

    bool TemParametro(string nome)
    {
        foreach (AnimatorControllerParameter parametro in anim.parameters)
        {
            if (parametro.name == nome) return true;
        }

        return false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;       
        Gizmos.DrawWireSphere(transform.position, distanciaAtaque);

        Gizmos.color = Color.yellow;   
        Gizmos.DrawWireSphere(transform.position, rangeDeteccao);
    }
}