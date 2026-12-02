namespace JJN.DungeonGeneration
{
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

    public class DeleteRooms : Generator
    {
        private NewDungeonGenerator _dungeonGen;
        private GraphGenerator _graphGen;
        private SearchDungeon _searchDungeon;

        public float deletePercent = 10;
        public bool deleteSmallestRoom = true;

        private RectInt _savedRoom;
        private List<RectInt> _savedDoors = new();

        private int _amountOfRoomsToDelete;

        private HashSet<RectInt> _checkedRooms = new();

        private void Start()
        {
            _dungeonGen = GetComponent<NewDungeonGenerator>();
            _graphGen = GetComponent<GraphGenerator>();
            _searchDungeon = GetComponent<SearchDungeon>();

            _searchDungeon.OnEndGeneration += searchDungeonOnEndGeneration;
        }

        private void searchDungeonOnEndGeneration()
        {
            //Debug.Log("Start deleting rooms");
            StartCoroutine(StartDeleting());
        }

        private IEnumerator StartDeleting()
        {
            _checkedRooms.Clear();

            DispatchOnStartGenerationEvent();


            _amountOfRoomsToDelete = (int)(_dungeonGen.doneRooms.Count * deletePercent / 100);
            //Debug.Log("need to delete " + _amountOfRoomsToDelete + " Rooms");

            while (_amountOfRoomsToDelete > 0)
            {
                yield return null;

                bool addBackRoom = false;

                if (_searchDungeon.allRoomsReachable)
                {
                    DeleteRoom();
                    //Debug.Log("room deleted");
                }
                else
                {
                    AddRoom();
                    _amountOfRoomsToDelete++;
                    addBackRoom = true;
                }

                yield return StartCoroutine(_graphGen.ReBuildGraph());
                yield return StartCoroutine(_searchDungeon.Search());
                if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);

                if (_searchDungeon.allRoomsReachable && addBackRoom == true)
                {
                    break;
                }
            }

            if (!_searchDungeon.allRoomsReachable)
            {
                AddRoom();
                _amountOfRoomsToDelete++;

            }

            yield return StartCoroutine(_graphGen.ReBuildGraph());
            yield return StartCoroutine(_searchDungeon.Search());
            //Debug.Log("room added");
            //Debug.Log($"there are {_dungeonGen.Overlaps.Count} overlaps");
            _dungeonGen.Overlaps.Clear();
            yield return StartCoroutine(_dungeonGen.MakeOverlaps());
            //Debug.Log($"there are {_dungeonGen.Overlaps.Count} overlaps");

            DispatchOnEndGenerationEvent();
        }

        void DeleteRoom()
        {
            if (!deleteSmallestRoom)
            {
                _savedRoom = _dungeonGen.doneRooms[Random.Range(0, _dungeonGen.doneRooms.Count)];
            }
            else
            {
                _savedDoors.Clear();
                RectInt smallestRoom = _dungeonGen.doneRooms[0];

                foreach (var room in _dungeonGen.doneRooms)
                {
                    int smallestRoomSize = smallestRoom.width * smallestRoom.height;
                    int currentRoomSize = room.width * room.height;

                    if (currentRoomSize < smallestRoomSize && !_checkedRooms.Contains(room))
                    {
                        smallestRoom = room;
                    }
                }

                _savedRoom = smallestRoom;
                _checkedRooms.Add(_savedRoom);
            }

            for (int i = 0; i < _dungeonGen.doors.Count; i++)
            {
                if (_savedRoom.Overlaps(_dungeonGen.doors[i]))
                {
                    //Debug.Log("door " + i + " was added " + _dungeonGen.doors[i].ToString());
                    _savedDoors.Add(_dungeonGen.doors[i]);
                }
            }

            _dungeonGen.doneRooms.Remove(_savedRoom);

            foreach (var door in _savedDoors)
            {
                _dungeonGen.doors.Remove(door);
            }

            _amountOfRoomsToDelete--;
        }

        public void AddRoom()
        {
            _dungeonGen.doneRooms.Add(_savedRoom);

            foreach (var door in _savedDoors)
            {
                _dungeonGen.doors.Add(door);
            }

            _savedDoors.Clear();
        }
    }

}