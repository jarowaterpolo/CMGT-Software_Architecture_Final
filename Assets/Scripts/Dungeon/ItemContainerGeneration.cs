using System.Collections;
using UnityEngine;

namespace JJN.DungeonGeneration
{
    public class ItemContainerGeneration : Generator
    {
        private NewDungeonGenerator _dungeonGen;
        private AddFloors _addFloors;

        [SerializeField]
        private Transform itemContainersParent;
        [SerializeField]
        private GameObject[] itemContainers;

        private void Start()
        {
            _dungeonGen = GetComponent<NewDungeonGenerator>();
            _addFloors = GetComponent<AddFloors>();

            _dungeonGen.OnStartGeneration += dungeonGen_OnStartGeneration;
            _addFloors.OnEndGeneration += addFloors_OnEndGeneration;
        }

        private void dungeonGen_OnStartGeneration()
        {
            for (int i = 0; i < itemContainersParent.childCount; i++)
            {
                Destroy(itemContainersParent.GetChild(i));
            }
        }

        private void addFloors_OnEndGeneration()
        {
            StartCoroutine(SpawnItemContainers());
        }

        private IEnumerator SpawnItemContainers()
        {
            DispatchOnStartGenerationEvent();

            var randomNum = 0;
            var itemContainerSpawnPos = new Vector3(0, 1, 0);
            var randomItemContainer = itemContainers[UnityEngine.Random.Range(0, itemContainers.Length)];
            foreach (var room in _dungeonGen.doneRooms)
            {
                randomNum = UnityEngine.Random.Range(0, 100);
                if (randomNum < 33)
                {
                    randomItemContainer = itemContainers[UnityEngine.Random.Range(0, itemContainers.Length)];
                    itemContainerSpawnPos = new(room.x + room.width / 2, 1, room.y + room.height - 2);
                    Instantiate(randomItemContainer, itemContainerSpawnPos, Quaternion.identity, itemContainersParent);
                }
                if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);
            }

            DispatchOnEndGenerationEvent();
        }
    }
}
