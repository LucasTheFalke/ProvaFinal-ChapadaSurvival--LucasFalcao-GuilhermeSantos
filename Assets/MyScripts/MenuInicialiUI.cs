using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuInicialUI : MonoBehaviour  //Nota do DEV: Vale ressaltar que esse código foi construido com auxílio de vibe coding(IA), com alterações e ajustes do desenvolvedor :)

{
    [Header("Painéis da UI")]
    public GameObject painelMenuInicial;
    public GameObject painelComoJogar;
    public GameObject painelGameOver;
    public GameObject painelVitoria;
    public GameObject painelHUD;

    [Header("HUD e Score")]
    public TMP_Text textoCanistersHUD;
    public TMP_Text textoScoreGameOver;
    public TMP_Text textoTempoVitoria;
    public bool pausarNoGameOver = true;
    public bool pausarNaVitoria = true;

    [Header("Objetivo / Vitória")]
    public int canistersNecessarios = 5;

    [Header("Gás mortal (timer)")]
    public TMP_Text textoTimerGas;          // texto do timer (dentro do painel do HUD)
    public float duracaoGasSegundos = 240f; // 4 minutos = 240 segundos

    [Header("Cutscenes")]
    public CutsceneInicial cutscene;        
    public CutsceneFinal cutsceneFinal;    

    [Header("Configuração de Cena")]
    public bool carregarOutraCena = false;
    public string nomeCenaJogo = "SampleScene";
    public bool pausarEnquantoNoMenu = true;

    private int zumbisEliminados;
    private int canistersColetados;
    private float tempoPartida;
    private float tempoRestanteGas;
    private int segundoMostrado = -1;
    private bool partidaAtiva;

    void Start()
    {
        ReiniciarTimerGas();
        AtualizarTextos();
        AbrirMenuInicial();
    }

    void Update()
    {
        if (!partidaAtiva || Time.timeScale <= 0f) return;

        tempoPartida += Time.deltaTime;

        // O gás mortal vai chegando: o tempo só corre durante a partida
        tempoRestanteGas -= Time.deltaTime;
        AtualizarTextoTimer();

        if (tempoRestanteGas <= 0f) AcabouOGas();
    }

    public void RegistrarZumbiEliminado()
    {
        zumbisEliminados++;
        AtualizarTextos();
    }

    public void ColetarCanister()
    {
        canistersColetados++;
        AtualizarTextos();

        if (canistersColetados == canistersNecessarios && cutsceneFinal != null)
        {
            cutsceneFinal.MostrarFalaCanisters();
        }
    }

    public bool TemTodosCanisters() => canistersColetados >= canistersNecessarios;

    void AtualizarTextos()
    {
        if (textoScoreGameOver != null) textoScoreGameOver.text = "Zumbis eliminados: " + zumbisEliminados;
        if (textoCanistersHUD != null) textoCanistersHUD.text = $"Canisters: {canistersColetados}/{canistersNecessarios}";
    }

    // ---------- Timer do gás mortal ----------

    void ReiniciarTimerGas()
    {
        tempoRestanteGas = duracaoGasSegundos;
        segundoMostrado = -1;   // força o texto a ser atualizado
        AtualizarTextoTimer();
    }

    void AtualizarTextoTimer()
    {
        if (textoTimerGas == null) return;

        // Arredonda para cima: mostra 4:00 no começo e 0:00 só quando o tempo acaba
        int segundos = Mathf.Max(0, Mathf.CeilToInt(tempoRestanteGas));

        // Só mexe no texto quando o segundo muda
        if (segundos == segundoMostrado) return;

        segundoMostrado = segundos;
        textoTimerGas.text = $"TEMPO RESTANTE PARA O GÁS MORTAL: {segundos / 60}:{segundos % 60:00}";
    }

    // O tempo acabou: o gás mata o jogador e aparece o game over
    void AcabouOGas()
    {
        partidaAtiva = false;   // para o relógio, para não repetir
        tempoRestanteGas = 0f;
        AtualizarTextoTimer();

        PlayerController jogador = FindFirstObjectByType<PlayerController>();

        if (jogador != null) jogador.MatarPorGas();
        else MostrarGameOver();   // sem jogador na cena: vai direto ao game over
    }

    // ---------- Painéis ----------

    void MostrarSomente(GameObject painel)
    {
        GameObject[] paineis = { painelMenuInicial, painelComoJogar, painelGameOver, painelVitoria, painelHUD };

        foreach (GameObject p in paineis)
        {
            if (p != null) p.SetActive(p == painel);
        }
    }

    public void AbrirMenuInicial()
    {
        partidaAtiva = false;
        Time.timeScale = (!carregarOutraCena && pausarEnquantoNoMenu) ? 0f : 1f;
        MostrarSomente(painelMenuInicial);
    }

    public void AbrirComoJogar() => MostrarSomente(painelComoJogar);

    public void FecharComoJogar() => MostrarSomente(painelMenuInicial);

    // ---------- Início, fim e reinício da partida ----------

    public void IniciarJogo()
    {
        Time.timeScale = 1f;
        zumbisEliminados = 0;
        canistersColetados = 0;
        tempoPartida = 0f;
        ReiniciarTimerGas();
        partidaAtiva = false;   //revisar
        AtualizarTextos();

        if (carregarOutraCena && !string.IsNullOrEmpty(nomeCenaJogo))
        {
            SceneManager.LoadScene(nomeCenaJogo);
            return;
        }

        MostrarSomente(null);  

        if (cutscene != null) cutscene.Iniciar(this);   
        else ComecarPartida();
    }

    public void ComecarPartida()
    {
        partidaAtiva = true;
        if (painelHUD != null) painelHUD.SetActive(true);
    }

    public void PausarPartidaParaCutscene()
    {
        partidaAtiva = false;
        if (painelHUD != null) painelHUD.SetActive(false);
    }

    public void MostrarGameOver()
    {
        partidaAtiva = false;

        if (cutsceneFinal != null) cutsceneFinal.EsconderDialogo();

        MostrarSomente(painelGameOver);
        if (pausarNoGameOver) Time.timeScale = 0f;
    }

    public void MostrarVitoria()
    {
        partidaAtiva = false;

        if (textoTempoVitoria != null)
        {
            textoTempoVitoria.text = $"Tempo total: {Mathf.FloorToInt(tempoPartida / 60f):00}:{tempoPartida % 60f:00.0}s";
        }

        MostrarSomente(painelVitoria);
        if (pausarNaVitoria) Time.timeScale = 0f;
    }

    public void ReiniciarJogo()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

       public void VoltarParaMenu() => ReiniciarJogo();

    public void SairDoJogo()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
