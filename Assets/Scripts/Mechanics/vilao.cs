using UnityEngine;
using Platformer.Mechanics;
using static Platformer.Core.Simulation;
using Platformer.Gameplay;

public class vilao : MonoBehaviour
{
    [Header("Patrulha")]
    public float velocidade = 2f;
    public float distanciaPatrulha = 4f;

    [Header("Dano")]
    public float danoAoCaixa = 20f;
    public float tempoEntreAtaques = 1.5f;

    private Vector2 posicaoInicial;
    private bool movendoDireita = true;
    private float timerAtaque = 0f;
    private SpriteRenderer spriteRenderer;
    private Collider2D vilaoCollider;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        vilaoCollider = GetComponent<Collider2D>();
        posicaoInicial = transform.position;
    }

    void Update()
    {
        Patrulhar();
        timerAtaque -= Time.deltaTime;
    }

    void Patrulhar()
    {
        float direcao = movendoDireita ? 1 : -1;
        transform.position += new Vector3(direcao * velocidade * Time.deltaTime, 0, 0);

        if (movendoDireita && transform.position.x >= posicaoInicial.x + distanciaPatrulha)
            movendoDireita = false;
        else if (!movendoDireita && transform.position.x <= posicaoInicial.x - distanciaPatrulha)
            movendoDireita = true;

        if (spriteRenderer != null)
            spriteRenderer.flipX = !movendoDireita;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (timerAtaque > 0f) return;

        var player = other.GetComponent<PlayerController>();
        if (player == null) return;

        bool pulouNaCabeca = player.Bounds.center.y >= vilaoCollider.bounds.max.y - 0.1f;

        if (pulouNaCabeca)
        {
            Debug.Log("Vilão derrotado!");
            Destroy(gameObject);
        }
        else
        {
            if (BarraCaixa.instancia != null)
            {
                BarraCaixa.instancia.ReceberDano(danoAoCaixa);
                timerAtaque = tempoEntreAtaques;
                Debug.Log("Vilão causou dano! -R$" + danoAoCaixa);
            }
        }
    }
}