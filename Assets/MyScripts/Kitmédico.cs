using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class KitMedicoColetavel : MonoBehaviour
{
    private bool coletado;

    void Reset() => GetComponent<Collider2D>().isTrigger = true;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (coletado) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null || player.EstaMorto() || player.JaVenceu()) return;

        coletado = true;
        player.CurarTotalmente(); 
        Destroy(gameObject);
    }
}
