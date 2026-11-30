using UnityEngine;
using TMPro;
using System.Collections;

public class CutsceneInicial : MonoBehaviour //Nota do DEV: Vale ressaltar que esse código foi construido com auxílio de vibe coding(IA), com alterações e ajustes do desenvolvedor :)
{
    [Header("Cena")]
    public Transform carro;               
    public Transform pontoInicialCarro;     
    public Transform pontoSpawnJogador;    
    [Header("Tempos (em segundos)")]
    public float atrasoInicial = 0.5f;         
    public float duracaoChegadaCarro = 3f;      
    public float pausaAposParar = 0.6f;        
    public float duracaoAparecerJogador = 0.4f; 
    public float tempoLeituraFala = 2.5f;       

    [Header("Diálogo")]
    public GameObject painelDialogo;       
    public TMP_Text textoDialogo;           
    [TextArea(2, 4)]
    public string fala = "Parece que estou sem combustível... Será necessário coletar gasolina por aí.";
    public float velocidadeDigitacao = 0.04f;   
    [Header("Pular")]
    public KeyCode teclaPular = KeyCode.Return;

    private MenuInicialUI menu;
    private PlayerController controladorJogador;
    private SpriteRenderer spriteJogador;
    private ZumbiController[] zumbis;
    private Color corJogador;
    private Vector3 posicaoParadaCarro;
    private bool emCutscene;
    private bool pular;

    void Update()
    {
        if (emCutscene && Input.GetKeyDown(teclaPular)) pular = true;
    }

    public void Iniciar(MenuInicialUI menuUI)
    {
        if (emCutscene) return;

        menu = menuUI;
        StartCoroutine(RotinaCutscene());
    }

    IEnumerator RotinaCutscene()
    {
        GameObject objJogador = GameObject.FindGameObjectWithTag("Player");

        if (carro == null || pontoInicialCarro == null || pontoSpawnJogador == null || objJogador == null)
        {
            Debug.LogError("CutsceneInicial: faltam referências (Carro, Ponto Inicial Carro, Ponto Spawn Jogador ou um objeto com a Tag Player). A cutscene foi ignorada.");
            menu.ComecarPartida();
            yield break;
        }

        emCutscene = true;
        pular = false;
        PrepararCena(objJogador);

        Vector3 inicioCarro = carro.position;
        Color cor = corJogador;

        yield return StartCoroutine(Esperar(atrasoInicial));

        yield return StartCoroutine(Animar(duracaoChegadaCarro,
            t => carro.position = Vector3.Lerp(inicioCarro, posicaoParadaCarro, 1f - (1f - t) * (1f - t))));

        yield return StartCoroutine(Esperar(pausaAposParar));

        spriteJogador.color = new Color(cor.r, cor.g, cor.b, 0f);
        spriteJogador.enabled = true;
        yield return StartCoroutine(Animar(duracaoAparecerJogador,
            t => spriteJogador.color = new Color(cor.r, cor.g, cor.b, t * cor.a)));

        if (!pular && painelDialogo != null && textoDialogo != null)
        {
            painelDialogo.SetActive(true);
            yield return StartCoroutine(DigitarFala());
            yield return StartCoroutine(Esperar(tempoLeituraFala));
        }

        FinalizarCutscene();
    }

    void PrepararCena(GameObject objJogador)
    {
        posicaoParadaCarro = carro.position;
        Vector3 inicio = pontoInicialCarro.position;
        carro.position = new Vector3(inicio.x, inicio.y, posicaoParadaCarro.z);

        controladorJogador = objJogador.GetComponent<PlayerController>();
        spriteJogador = objJogador.GetComponent<SpriteRenderer>();
        controladorJogador.enabled = false;
        corJogador = spriteJogador.color;
        spriteJogador.enabled = false;

        Vector3 spawn = pontoSpawnJogador.position;
        objJogador.transform.position = new Vector3(spawn.x, spawn.y, objJogador.transform.position.z);
        Physics2D.SyncTransforms();

        Animator animJogador = objJogador.GetComponent<Animator>();
        animJogador.SetFloat("Horizontal", 0f);
        animJogador.SetFloat("Vertical", -1f);
        animJogador.SetBool("Walk", false);

        zumbis = FindObjectsByType<ZumbiController>(FindObjectsSortMode.None);
        foreach (ZumbiController z in zumbis) z.enabled = false;

        if (painelDialogo != null) painelDialogo.SetActive(false);
    }

        void FinalizarCutscene()
    {
        carro.position = posicaoParadaCarro;
        spriteJogador.color = corJogador;
        spriteJogador.enabled = true;
        if (painelDialogo != null) painelDialogo.SetActive(false);

        controladorJogador.enabled = true;
        foreach (ZumbiController z in zumbis)
        {
            if (z != null) z.enabled = true;
        }

        emCutscene = false;
        menu.ComecarPartida();   
    }

    IEnumerator Esperar(float segundos)
    {
        float tempo = 0f;

        while (tempo < segundos && !pular)
        {
            tempo += Time.deltaTime;
            yield return null;
        }
    }

    IEnumerator Animar(float duracao, System.Action<float> aplicar)
    {
        float tempo = 0f;

        while (tempo < duracao && !pular)
        {
            tempo += Time.deltaTime;
            aplicar(Mathf.Clamp01(tempo / duracao));
            yield return null;
        }

        aplicar(1f);
    }

    IEnumerator DigitarFala()
    {
        for (int i = 1; i <= fala.Length && !pular; i++)
        {
            textoDialogo.text = fala.Substring(0, i);
            yield return new WaitForSeconds(velocidadeDigitacao);
        }

        textoDialogo.text = fala;
    }
}
