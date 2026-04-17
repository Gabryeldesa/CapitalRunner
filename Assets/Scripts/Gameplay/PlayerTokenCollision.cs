using Platformer.Core;
using Platformer.Mechanics;
using Platformer.Model;
using UnityEngine;

namespace Platformer.Gameplay
{
    public class PlayerTokenCollision : Simulation.Event<PlayerTokenCollision>
    {
        public PlayerController player;
        public TokenInstance token;

        PlatformerModel model = Simulation.GetModel<PlatformerModel>();

        public override void Execute()
        {
            AudioSource.PlayClipAtPoint(token.tokenCollectAudio, token.transform.position);

            if (BarraCaixa.instancia != null)
            {
                BarraCaixa.instancia.ColetarMoeda(10f);
                Debug.Log("Moeda coletada!");
            }
            else
            {
                Debug.LogError("BarraCaixa.instancia é NULL!");
            }

            token.gameObject.SetActive(false);
        }
    }
}