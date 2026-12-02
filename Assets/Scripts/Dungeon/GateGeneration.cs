using UnityEngine;

namespace JJN.DungeonGeneration
{
    public class GateGeneration : Generator
    {
        private NewDungeonGenerator _dungeonGen;
        private ItemContainerGeneration _itemContainerGen;

        [SerializeField]
        private Transform dungeonParent;
        [SerializeField]
        private GameObject gate;

        private GameObject _spawnedGate;

        private void Start()
        {
            _dungeonGen = GetComponent<NewDungeonGenerator>();
            _itemContainerGen = GetComponent<ItemContainerGeneration>();

            _dungeonGen.OnStartGeneration += dungeonGen_OnStartGeneration;
            _itemContainerGen.OnEndGeneration += itemContainerGen_OnEndGeneration;
        }

        private void dungeonGen_OnStartGeneration()
        {
            Destroy(_spawnedGate);
        }

        private void itemContainerGen_OnEndGeneration()
        {
            SpawnGate();
        }

        private void SpawnGate()
        {
            DispatchOnStartGenerationEvent();

            var randomRoom = _dungeonGen.doneRooms[UnityEngine.Random.Range(1, _dungeonGen.doneRooms.Count)];
            
            Vector3 gateSpawnPos = new(randomRoom.x + randomRoom.width / 2, 2.5f, randomRoom.y + randomRoom.height - 2);
            _spawnedGate = Instantiate(gate, gateSpawnPos, Quaternion.identity, dungeonParent);


            DispatchOnEndGenerationEvent();
        }
    }
}
