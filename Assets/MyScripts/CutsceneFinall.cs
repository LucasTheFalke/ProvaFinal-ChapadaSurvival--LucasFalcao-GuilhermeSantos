using UnityEngine;
using TMPro;
using System.Collections;

public class CutsceneFinal : MonoBehaviour //Nota do DEV: Vale ressaltar que esse código foi construido com auxílio de vibe coding(IA), com alterações e ajustes do desenvolvedor :)
{
    [Header("Cena final")]
    public Transform pontoDestinoCarro;     

    [Header("Tempos (em segundos)")]
    public float duracaoSumirJogador = 0.3f;    
    public float pausaAntesDoCarroSair = 0.5f;  
    public float duracaoSaidaCarro = 3f;        
    public float pausaAntesDaVitoria = 0.5f;   

    [Header("Diálogo")]
    public GameObject painelDialogo;        
    public TMP_Text textoDialogo;           
    [TextArea(2, 4)]
    public string falaCanisters = "Isso deve ser o suficiente. Preciso voltar ao carro e seguir para Lençóis.";
    public float velocidadeDigitacao = 0.04f;   
    public float tempoLeituraFala = 3f;         

    private bool emCutsceneFinal;
    private Coroutine rotinaFala;

    void Start() => FecharPainel();
       public void MostrarFalaCanisters()
    {
        if (emCutsceneFinal) return;

        EsconderDialogo();  
        rotinaFala = StartCoroutine(RotinaFalaCanisters());
    }

    IEnumerator RotinaFalaCanisters()
    {
        if (painelDialogo == null || textoDialogo == null)
        {
            Debug.LogWarning("CutsceneFinal: Painel Dialogo ou Texto Dialogo não foi atribuído, então a fala não vai aparecer.");
            yield break;
        }

        painelDialogo.SetActive(true);

        for (int i = 1; i <= falaCanisters.Length; i++)
        {
            textoDialogo.text = falaCanisters.Substring(0, i);
            yield return new WaitForSeconds(velocidadeDigitacao);
        }

        yield return new WaitForSeconds(tempoLeituraFala);

        FecharPainel();
        rotinaFala = null;
    }

    public void EsconderDialogo()
    {
        if (rotinaFala != null) StopCoroutine(rotinaFala);

        rotinaFala = null;
        FecharPainel();
    }

    void FecharPainel()
    {
        if (textoDialogo != null) textoDialogo.text = "";
        if (painelDialogo != null) painelDialogo.SetActive(false);
    }

    public void Iniciar(PlayerController jogador, MenuInicialUI menu, Transform carro)
    {
        if (emCutsceneFinal) return;

        emCutsceneFinal = true;
        EsconderDialogo();   
        StartCoroutine(RotinaFinal(jogador, menu, carro));
    }

    IEnumerator RotinaFinal(PlayerController jogador, MenuInicialUI menu, Transform carro)
    {
        if (pontoDestinoCarro == null)
        {
            Debug.LogError("CutsceneFinal: falta o Ponto Destino Carro. Indo direto para a vitória.");
            menu.MostrarVitoria();
            yield break;
        }

        menu.PausarPartidaParaCutscene();
        foreach (ZumbiController z in FindObjectsByType<ZumbiController>(FindObjectsSortMode.None)) z.enabled = false;

        SpriteRenderer sr = jogador.GetComponent<SpriteRenderer>();
        Color cor = sr.color;
        yield return StartCoroutine(Animar(duracaoSumirJogador,
            t => sr.color = new Color(cor.r, cor.g, cor.b, (1f - t) * cor.a)));

        foreach (SpriteRenderer s in jogador.GetComponentsInChildren<SpriteRenderer>(true)) s.enabled = false;
        jogador.GetComponent<Rigidbody2D>().simulated = false;

        yield return new WaitForSeconds(pausaAntesDoCarroSair);

        Vector3 inicio = carro.position;
        Vector3 fim = new Vector3(pontoDestinoCarro.position.x, pontoDestinoCarro.position.y, inicio.z);
        yield return StartCoroutine(Animar(duracaoSaidaCarro,
            t => carro.position = Vector3.Lerp(inicio, fim, t * t)));

        yield return new WaitForSeconds(pausaAntesDaVitoria);
        menu.MostrarVitoria();
    }

    IEnumerator Animar(float duracao, System.Action<float> aplicar)
    {
        float tempo = 0f;

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;
            aplicar(Mathf.Clamp01(tempo / duracao));
            yield return null;
        }

        aplicar(1f);
    }
}
