using Platformer.Core;
using Platformer.Model;
using Platformer.Mechanics;
using UnityEngine;

namespace Platformer.Mechanics
{
    /// <summary>
    /// This class exposes the the game model in the inspector, and ticks the
    /// simulation.
    /// </summary> 
    public class GameController : MonoBehaviour
    {
        public static GameController Instance { get; private set; }

        //This model field is public and can be therefore be modified in the 
        //inspector.
        //The reference actually comes from the InstanceRegister, and is shared
        //through the simulation and events. Unity will deserialize over this
        //shared reference when the scene loads, allowing the model to be
        //conveniently configured inside the inspector.
        public PlatformerModel model = Simulation.GetModel<PlatformerModel>();

        void Awake()
        {
            if (model.player == null)
            {
                model.player = FindPlayerControllerInScene();
                if (model.player != null)
                    Debug.Log("GameController: model.player atribuído automaticamente.");
                else
                    Debug.LogWarning("GameController: player não encontrado na cena. Configure model.player no GameController/PlatformerModel.");
            }

            if (model.virtualCamera == null)
            {
                model.virtualCamera = FindVirtualCameraInScene();
                if (model.virtualCamera != null)
                    Debug.Log("GameController: virtualCamera atribuído automaticamente.");
                else
                    Debug.LogWarning("GameController: virtualCamera não encontrada na cena. Configure model.virtualCamera no GameController/PlatformerModel.");
            }

            if (model.spawnPoint == null)
            {
                var spawn = FindObjectOfType<SpawnPoint>();
                if (spawn != null)
                {
                    model.spawnPoint = spawn.transform;
                    Debug.Log("GameController: spawnPoint atribuído automaticamente ao SpawnPoint da cena.");
                }
                else if (model.player != null)
                {
                    var spawnObject = new GameObject("AutoSpawnPoint");
                    spawnObject.transform.position = model.player.transform.position;
                    model.spawnPoint = spawnObject.transform;
                    Debug.Log("GameController: spawnPoint criado automaticamente na posição inicial do player.");
                }
                else
                {
                    Debug.LogWarning("GameController: spawnPoint não encontrado. Configure model.spawnPoint no GameController/PlatformerModel.");
                }
            }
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

        Cinemachine.CinemachineVirtualCamera FindVirtualCameraInScene()
        {
            foreach (var cam in Resources.FindObjectsOfTypeAll<Cinemachine.CinemachineVirtualCamera>())
            {
                if (cam.gameObject.scene.IsValid())
                    return cam;
            }
            return null;
        }

        void OnEnable()
        {
            Instance = this;
        }

        void OnDisable()
        {
            if (Instance == this) Instance = null;
        }

        void Update()
        {
            if (Instance == this) Simulation.Tick();
        }
    }
}