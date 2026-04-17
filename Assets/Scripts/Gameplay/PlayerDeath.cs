using System.Collections;
using System.Collections.Generic;
using Platformer.Core;
using Platformer.Model;
using UnityEngine;

namespace Platformer.Gameplay
{
    /// <summary>
    /// Fired when the player has died.
    /// </summary>
    /// <typeparam name="PlayerDeath"></typeparam>
    public class PlayerDeath : Simulation.Event<PlayerDeath>
    {
        PlatformerModel model = Simulation.GetModel<PlatformerModel>();

        public override void Execute()
        {
            var player = model.player;
            if (player == null)
            {
                Debug.LogError("PlayerDeath: model.player é null. Verifique se o player está configurado no GameController/PlatformerModel.");
                return;
            }

            if (player.health == null)
            {
                Debug.LogError("PlayerDeath: player.health é null. Adicione o componente Health ao player.");
                return;
            }

            if (player.health.IsAlive)
            {
                player.health.Die();
            }
            else
            {
                Debug.Log("PlayerDeath: player já estava morto, aplicando lógica de morte uma vez.");
            }

            if (model.virtualCamera != null)
            {
                model.virtualCamera.m_Follow = null;
                model.virtualCamera.m_LookAt = null;
            }

            // player.collider.enabled = false;
            player.controlEnabled = false;

            if (player.audioSource && player.ouchAudio)
                player.audioSource.PlayOneShot(player.ouchAudio);

            Simulation.Schedule<PlayerSpawn>(2);
        }
    }
}