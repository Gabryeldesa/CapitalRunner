using Platformer.Core;
using Platformer.Mechanics;
using Platformer.Model;
using UnityEngine;

namespace Platformer.Gameplay
{
    /// <summary>
    /// Fired when the player is spawned after dying.
    /// </summary>
    public class PlayerSpawn : Simulation.Event<PlayerSpawn>
    {
        PlatformerModel model = Simulation.GetModel<PlatformerModel>();

        public override void Execute()
        {
            var player = model.player;
            if (player == null)
            {
                player = FindPlayerControllerInScene();
                if (player != null)
                    model.player = player;
            }

            if (player == null)
            {
                Debug.LogError("PlayerSpawn: model.player é null. Não foi possível reiniciar o player.");
                return;
            }

            if (player.collider2d == null)
            {
                Debug.LogError("PlayerSpawn: player.collider2d é null. Adicione um Collider2D ao Player.");
                return;
            }

            if (player.health == null)
            {
                Debug.LogError("PlayerSpawn: player.health é null. Adicione um componente Health ao Player.");
                return;
            }

            player.collider2d.enabled = true;
            player.controlEnabled = false;
            if (player.audioSource && player.respawnAudio)
                player.audioSource.PlayOneShot(player.respawnAudio);
            player.health.Increment();

            if (model.spawnPoint != null)
            {
                player.Teleport(model.spawnPoint.transform.position);
            }
            else
            {
                Debug.LogWarning("PlayerSpawn: spawnPoint é null. Player não foi teleportado.");
            }

            player.jumpState = PlayerController.JumpState.Grounded;

            if (model.virtualCamera != null)
            {
                model.virtualCamera.m_Follow = player.transform;
                model.virtualCamera.m_LookAt = player.transform;
            }
            else
            {
                Debug.LogWarning("PlayerSpawn: virtualCamera é null. O player não foi seguido pela câmera.");
            }

            Simulation.Schedule<EnablePlayerInput>(2f);
        }

        PlayerController FindPlayerControllerInScene()
        {
            foreach (var player in Resources.FindObjectsOfTypeAll<PlayerController>())
            {
                if (player.gameObject.scene.IsValid())
                    return player;
            }
            return null;
        }
    }
}