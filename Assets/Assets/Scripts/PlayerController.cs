using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerController : MonoBehaviour  //Nota do DEV: Vale ressaltar que esse código foi construido com auxílio de vibe coding(IA), com alterações e ajustes do desenvolvedor :)

{
    public float speed = 1.0f;              // revisar
    public Animator animEfeitoTiro;         

    [Header("Vida")]
    public int vida = 100;                  
    public float tempoInvulneravel = 1f;    
    public Image barraVidaFill;             
     public Gradient corBarraVida;         
    [Header("Piscar ao levar dano")]
    public Color corDano = Color.red;      
    public int numeroPiscadas = 3;         
    public float intervaloPiscada = 0.1f;  

    [Header("Flash de dano na tela")]
    public Image overlayDanoTela;           
    public Color corFlashTela = new Color(0.85f, 0.08f, 0.08f, 0.22f);
    public float duracaoFlashTela = 0.25f;

    [Header("Game Over")]
    public MenuInicialUI menuUI;           
    public float atrasoGameOver = 0.4f;     

    [Header("Tiro")]
    public float alcanceTiro = 4f;         
    public float larguraTiro = 0.25f;       
    public LayerMask camadaZumbi;           
    public LayerMask camadaParedes;        
    public float duracaoMinimaTiro = 0.3f;  
    [Header("Direção")]
    public float toleranciaDiagonal = 0.1f; // tempo para soltar as duas setas da diagonal

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    private Color corOriginal;
    private int vidaMaxima;
    private Vector2 movementDirection;
    private Vector2 ultimaDirecao = Vector2.down;   // direção inicial (virado para baixo)
    private bool atirando;
    private bool morto;
    private bool venceu;
    private float tempoTiro;
    private float tempoUltimaDiagonal = -10f;
    private float proximoDanoPermitido;

    // ---------- Ciclo de vida ----------

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) corOriginal = sr.color;

        vidaMaxima = Mathf.Max(1, vida);
        AtualizarBarraVida();
        DefinirAlphaOverlay(0f);
        MostrarEfeitoTiro(false);   // o efeito de tiro sempre começa desligado

        if (camadaZumbi.value == 0 || camadaParedes.value == 0)
        {
            Debug.LogWarning("PlayerController: marque 'Camada Zumbi' (Zumbi) e 'Camada Paredes' (Walls) no Inspector, senão o tiro não funciona direito.");
        }
    }

    void Update()
    {
        if (SemControle()) return;

        
        bool apertouTiro = Input.GetKeyDown(KeyCode.Space);
        if (apertouTiro) tempoTiro = duracaoMinimaTiro;
        if (tempoTiro > 0f) tempoTiro -= Time.deltaTime;

        // revisar
        atirando = Input.GetKey(KeyCode.Space) || tempoTiro > 0f;

        HandleMovement();
        HandleTiro();

        // revisar
        if (apertouTiro) Atirar();
    }

    void FixedUpdate()
    {
        if (SemControle()) return;

        if (movementDirection != Vector2.zero)
        {
            rb.MovePosition(rb.position + movementDirection * speed * Time.fixedDeltaTime);
        }
    }

    //revisar
    bool SemControle() => morto || venceu || Time.timeScale == 0f;

    // Os zumbis e o carro consultam estes dois
    public bool EstaMorto() => morto;
    public bool JaVenceu() => venceu;

    void HandleMovement()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.UpArrow))    vertical = 1f;
        if (Input.GetKey(KeyCode.DownArrow))  vertical = -1f;
        if (Input.GetKey(KeyCode.RightArrow)) horizontal = 1f;
        if (Input.GetKey(KeyCode.LeftArrow))  horizontal = -1f;

        Vector2 direcaoTeclas = new Vector2(horizontal, vertical).normalized;
        bool ehDiagonal = horizontal != 0f && vertical != 0f;

        if (ehDiagonal) tempoUltimaDiagonal = Time.time;

        bool acabouDeSoltarUmaSeta = !ehDiagonal && Time.time - tempoUltimaDiagonal < toleranciaDiagonal;
        if (direcaoTeclas != Vector2.zero && !acabouDeSoltarUmaSeta) ultimaDirecao = direcaoTeclas;

        movementDirection = atirando ? Vector2.zero : direcaoTeclas;

        anim.SetFloat("Horizontal", ultimaDirecao.x);
        anim.SetFloat("Vertical", ultimaDirecao.y);
        anim.SetBool("Walk", movementDirection != Vector2.zero);
    }

    void HandleTiro()
    {
        MostrarEfeitoTiro(atirando);

        if (!atirando || animEfeitoTiro == null) return;

        //revisar
        animEfeitoTiro.SetFloat("Horizontal", ultimaDirecao.x);
        animEfeitoTiro.SetFloat("Vertical", ultimaDirecao.y);
    }

    void MostrarEfeitoTiro(bool ligado)
    {
        if (animEfeitoTiro != null) animEfeitoTiro.gameObject.SetActive(ligado);
    }

    void Atirar()
    {
        Vector2 origem = transform.position;

        float alcance = alcanceTiro;
        RaycastHit2D hitParede = Physics2D.Raycast(origem, ultimaDirecao, alcanceTiro, camadaParedes);
        if (hitParede.collider != null) alcance = hitParede.distance;

        RaycastHit2D hitZumbi = Physics2D.CircleCast(origem, larguraTiro, ultimaDirecao, alcance, camadaZumbi);

        Debug.DrawRay(origem, ultimaDirecao * alcance, Color.red, 0.5f);

        if (hitZumbi.collider == null) return;

        ZumbiController zumbi = hitZumbi.collider.GetComponentInParent<ZumbiController>();
        if (zumbi != null) zumbi.ReceberTiro(ultimaDirecao);
    }

    // ---------- Vida ----------

    // Chamado pelo zumbi quando o ataque dele acerta o jogador
    public void ReceberDano(int dano)
    {

        if (morto || venceu || Time.time < proximoDanoPermitido) return;

        proximoDanoPermitido = Time.time + tempoInvulneravel;
        vida = Mathf.Max(0, vida - dano);
        AtualizarBarraVida();

        if (vida == 0)
        {
            Morrer();
            return;
        }

        StopAllCoroutines();
        DefinirAlphaOverlay(0f);
        StartCoroutine(PiscarVermelho());
        StartCoroutine(FlashVermelhoTela());
    }

    public void CurarTotalmente()
    {
        if (morto || venceu) return;

        vida = vidaMaxima;
        AtualizarBarraVida();
    }

    // Chamado pelo MenuInicialUI quando o tempo do gás mortal acaba
    public void MatarPorGas()
    {
        if (morto || venceu) return;

        vida = 0;
        AtualizarBarraVida();
        Morrer();
    }

    void AtualizarBarraVida()
    {
        if (barraVidaFill == null) return;

        float porcentagem = Mathf.Clamp01((float)vida / vidaMaxima);
        barraVidaFill.fillAmount = porcentagem;

        if (corBarraVida != null && corBarraVida.colorKeys.Length > 0)
        {
            barraVidaFill.color = corBarraVida.Evaluate(porcentagem);
        }
    }

    // ---------- Fim de jogo (morte e vitória) ----------

    //revisar: o carro também chama este método quando chega no final da fase
    public void CongelarParaVitoria()
    {
        if (morto || venceu) return;

        venceu = true;
        PararTudo();
    }

    void Morrer()
    {
        morto = true;
        PararTudo();

        rb.simulated = false;           // para o corpo de vez
        anim.SetTrigger("Morrer");

        StartCoroutine(AbrirGameOverComAtraso());
    }

    void PararTudo()
    {
        movementDirection = Vector2.zero;
        atirando = false;

        StopAllCoroutines();
        DefinirAlphaOverlay(0f);
        DefinirCor(corOriginal);
        MostrarEfeitoTiro(false);
        anim.SetBool("Walk", false);
    }

    IEnumerator AbrirGameOverComAtraso()
    {
        // Tempo real, porque o jogo pode estar pausado
        yield return new WaitForSecondsRealtime(atrasoGameOver);

        if (menuUI != null) menuUI.MostrarGameOver();
        else Debug.LogWarning("PlayerController: arraste o MenuManager para o campo Menu UI.");
    }

    // ---------- Efeitos visuais de dano ----------

    // Alterna entre a cor de dano e a cor normal
    IEnumerator PiscarVermelho()
    {
        for (int i = 0; i < numeroPiscadas; i++)
        {
            DefinirCor(corDano);
            yield return new WaitForSeconds(intervaloPiscada);

            DefinirCor(corOriginal);
            yield return new WaitForSeconds(intervaloPiscada);
        }
    }

    // A vinheta vermelha sobe até o alpha máximo e desce de novo
    IEnumerator FlashVermelhoTela()
    {
        float tempo = 0f;

        while (tempo < duracaoFlashTela)
        {
            tempo += Time.deltaTime;
            float t = Mathf.Clamp01(tempo / duracaoFlashTela);   // vai de 0 a 1
            float subeDesce = 1f - Mathf.Abs(2f * t - 1f);       // 0 -> 1 -> 0
            DefinirAlphaOverlay(subeDesce * corFlashTela.a);
            yield return null;
        }

        DefinirAlphaOverlay(0f);
    }

    void DefinirCor(Color cor)
    {
        if (sr != null) sr.color = cor;
    }

    void DefinirAlphaOverlay(float alpha)
    {
        if (overlayDanoTela != null)
        {
            overlayDanoTela.color = new Color(corFlashTela.r, corFlashTela.g, corFlashTela.b, alpha);
        }
    }
}
