using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool ativado = false;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Player") && !ativado)
        {
            ativado = true;

            if (BarraCaixa.instancia != null)
                BarraCaixa.instancia.DefinirCheckpoint(transform.position);

            // Muda cor para verde ao ativar
            if (sr != null)
                sr.color = Color.green;

            Debug.Log("Checkpoint ativado!");
        }
    }
}