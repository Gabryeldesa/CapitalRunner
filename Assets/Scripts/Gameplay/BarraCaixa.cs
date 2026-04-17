using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BarraCaixa : MonoBehaviour
{
    public static BarraCaixa instancia;

    [Header("Valores")]
    public float caixaMaxima = 100f;
    public float caixaAtual = 100f;
    public int reservasFinanceiras = 3;

    [Header("UI")]
    public Slider sliderCaixa;
    public TextMeshProUGUI textoCaixa;
    public TextMeshProUGUI textoReservas;
    public TextMeshProUGUI textoMensagem;

    private float moedasFase = 0f;
    private Vector3 posicaoCheckpoint;
    private GameObject player;

    void Awake()
    {
        instancia = this;
        player = GameObject.FindWithTag("Player");
        if (player != null)
            posicaoCheckpoint = player.transform.position;
    }

    void Start()
    {
        AtualizarUI();
    }

    public void ReceberDano(float dano)
    {
        caixaAtual -= dano;
        caixaAtual = Mathf.Clamp(caixaAtual, 0f, caixaMaxima);
        AtualizarUI();

        if (caixaAtual <= 0f)
            Quebrar();
    }

    public void ColetarMoeda(float valor)
    {
        moedasFase += valor;
        caixaAtual += valor;
        AtualizarUI();
    }

    public void DefinirCheckpoint(Vector3 pos)
    {
        posicaoCheckpoint = pos;
        Debug.Log("Checkpoint salvo em: " + pos);
    }

    void Quebrar()
    {
        reservasFinanceiras--;
        moedasFase *= 0.70f;

        string[] mensagens = {
            "Fluxo de caixa interrompido.",
            "Capital insuficiente.",
            "Gestão falhou."
        };

        MostrarMensagem(mensagens[Random.Range(0, mensagens.Length)]);

        if (reservasFinanceiras <= 0)
        {
            MostrarMensagem("FALÊNCIA! Reiniciando o mundo...");
            Invoke(nameof(ReiniciarMundo), 2f);
        }
        else
        {
            caixaAtual = caixaMaxima * 0.5f;
            Invoke(nameof(VoltarCheckpoint), 1.5f);
        }

        AtualizarUI();
    }

    void VoltarCheckpoint()
    {
        if (player != null)
            player.transform.position = posicaoCheckpoint;

        LimparMensagem();
    }

    void ReiniciarMundo()
    {
        UnityEngine.SceneManagement.SceneManager
            .LoadScene(UnityEngine.SceneManagement.SceneManager
            .GetActiveScene().name);
    }

    void MostrarMensagem(string msg)
    {
        if (textoMensagem != null)
        {
            textoMensagem.text = msg;
            CancelInvoke(nameof(LimparMensagem));
            Invoke(nameof(LimparMensagem), 3f);
        }
    }

    void LimparMensagem()
    {
        if (textoMensagem != null)
            textoMensagem.text = "";
    }

    void AtualizarUI()
    {
        if (sliderCaixa != null)
            sliderCaixa.value = caixaAtual / caixaMaxima;

        if (textoCaixa != null)
            textoCaixa.text = "Caixa: R$ " + caixaAtual.ToString("F0");

        if (textoReservas != null)
            textoReservas.text = "Reservas: " + reservasFinanceiras;
    }
}