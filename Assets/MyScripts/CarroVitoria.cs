using UnityEngine;

public class CarroVitoria : MonoBehaviour
{
    [Header("Cutscene final")]
    public CutsceneFinal cutsceneFinal;     
    [Header("Feedback opcional")]
    public string mensagemFaltandoCanisters = "Colete todos os 5 canisters antes de voltar ao carro!";

    private bool vitoriaAcionada;

    void OnTriggerEnter2D(Collider2D other) => TentarAtivarVitoria(other.gameObject);

    void OnCollisionEnter2D(Collision2D collision) => TentarAtivarVitoria(collision.gameObject);

    void TentarAtivarVitoria(GameObject objeto)
    {
        if (vitoriaAcionada) return;

        PlayerController player = objeto.GetComponentInParent<PlayerController>();
        if (player == null || player.EstaMorto()) return;

        MenuInicialUI menu = FindFirstObjectByType<MenuInicialUI>();
        if (menu == null) return;

        if (!menu.TemTodosCanisters())
        {
            Debug.Log(mensagemFaltandoCanisters);
            return;
        }

        vitoriaAcionada = true;
        player.CongelarParaVitoria();

        if (cutsceneFinal != null) cutsceneFinal.Iniciar(player, menu, transform);
        else menu.MostrarVitoria();
    }
}
