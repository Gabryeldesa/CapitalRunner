using UnityEngine;

public class FiscalMunicipal : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 2.5f;
    public float distanciaDeteccao = 6f;
    public float distanciaAtaque = 1.2f;

    [Header("Dano")]
    public float danoMulta = 20f;
    public float tempoEntreMultas = 2f;

    private Transform player;
    private float proximaMulta = 0f;
    private SpriteRenderer sr;

    void Start()
    {
        player = GameObject.FindWithTag("Player")?.transform;
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (player == null) return;

        float distancia = Vector2.Distance(transform.position, player.position);

        if (distancia < distanciaDeteccao)
        {
            Vector2 direcao = (player.position - transform.position).normalized;

            if (distancia > distanciaAtaque)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    player.position,
                    velocidade * Time.deltaTime
                );
            }

            if (sr != null)
                sr.flipX = direcao.x < 0;

            if (distancia < distanciaAtaque && Time.time >= proximaMulta)
            {
                AplicarMulta();
                proximaMulta = Time.time + tempoEntreMultas;
            }
        }
    }

    void AplicarMulta()
    {
        if (BarraCaixa.instancia != null)
        {
            BarraCaixa.instancia.ReceberDano(danoMulta);
            Debug.Log("Fiscal aplicou multa! -R$ " + danoMulta);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanciaDeteccao);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, distanciaAtaque);
    }
}