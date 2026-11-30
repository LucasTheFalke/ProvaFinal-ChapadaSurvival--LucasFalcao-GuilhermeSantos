using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CanisterColetavel : MonoBehaviour
{
    private bool coletado = false;

    void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (coletado) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null || player.EstaMorto()) return;

        coletado = true;

        MenuInicialUI menu = FindFirstObjectByType<MenuInicialUI>();
        if (menu != null)
        {
            menu.ColetarCanister();
        }

        Destroy(gameObject);
    }
}