using UnityEngine;
using Platformer.Mechanics;
using Platformer.Gameplay;
using static Platformer.Core.Simulation;

public class VilaoController : MonoBehaviour
{
    public float velocidade = 2f;
    public float distanciaPatrulha = 3f;

    private Vector2 posicaoInicial;
    private bool movendoDireita = true;
    private SpriteRenderer sprite;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        posicaoInicial = transform.position;
    }

    void Update()
    {
        Patrulhar();
    }

    void Patrulhar()
    {
        float direcao = movendoDireita ? 1 : -1;

        transform.position += new Vector3(direcao * velocidade * Time.deltaTime, 0, 0);

        if (movendoDireita && transform.position.x >= posicaoInicial.x + distanciaPatrulha)
            movendoDireita = false;
        else if (!movendoDireita && transform.position.x <= posicaoInicial.x - distanciaPatrulha)
            movendoDireita = true;

        sprite.flipX = !movendoDireita;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        var player = col.gameObject.GetComponent<PlayerController>();

        if (player != null)
        {
            var ev = Schedule<PlayerEnemyCollision>();
            ev.player = player;
            ev.enemy = GetComponent<EnemyController>();
        }
    }
}