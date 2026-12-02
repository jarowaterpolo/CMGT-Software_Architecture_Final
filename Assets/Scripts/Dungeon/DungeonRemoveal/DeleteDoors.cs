namespace JJN.DungeonGeneration
{
    using System.Collections;
    using System.Linq;
    using UnityEngine;

    public class DeleteDoors : Generator
    {
        private NewDungeonGenerator _dungeonGen;
        private GraphGenerator _graphGen;
        private SearchDungeon _searchDungeon;
        private DeleteRooms _deleteRooms;

        private void Start()
        {
            _dungeonGen = GetComponent<NewDungeonGenerator>();
            _graphGen = GetComponent<GraphGenerator>();
            _searchDungeon = GetComponent<SearchDungeon>();
            _deleteRooms = GetComponent<DeleteRooms>();

            _deleteRooms.OnEndGeneration += deleteRoomsOnEndGeneration;
        }

        private void deleteRoomsOnEndGeneration()
        {
            //Debug.Log("Start deleting doors");
            StartCoroutine(StartDeleting());
        }

        private IEnumerator StartDeleting()
        {
            DispatchOnStartGenerationEvent();

            yield return NewDoorDeletion();

            DispatchOnEndGenerationEvent();
        }

        IEnumerator NewDoorDeletion()
        {
            foreach (var door in _dungeonGen.doors.ToList())
            {
                Vector3 doorMiddle = new(door.x + door.width / 2f, 0, door.y + door.height / 2f);

                if (!_searchDungeon.Adjacents.ContainsKey(doorMiddle))
                {
                    //Debug.Log($"removed door {door}");
                    _dungeonGen.doors.Remove(door);
                }

                //if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);

            }

            yield return _graphGen.ReBuildGraph();
            yield return _searchDungeon.Search();
            if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);
        }
    }
}