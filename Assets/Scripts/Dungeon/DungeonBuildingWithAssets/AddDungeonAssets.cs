namespace JJN.DungeonGeneration
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class AddDungeonAssets : Generator
    {
        private NewDungeonGenerator _dungeonGen;
        private GraphGenerator _graphGen;
        private DeleteDoors _deleteDoors;

        [SerializeField]
        private GameObject wallPrefab;

        [SerializeField]
        private GameObject floorPrefab;

        [SerializeField]
        private Transform dungeonParent;

        private RectInt _savedRoom;

        private Vector3 _overallOffset = new(.5f, 0, .5f);
        private Vector3 _doorOffset = new();

        HashSet<Vector3> _wallPositions = new();
        HashSet<Vector3> _floorPositions = new();

        private void Start()
        {
            _dungeonGen = GetComponent<NewDungeonGenerator>();
            _graphGen = GetComponent<GraphGenerator>();
            _deleteDoors = GetComponent<DeleteDoors>();

            _dungeonGen.OnStartGeneration += DungeonGen_OnStartGeneration;


            //_deleteDoors.OnEndGeneration += deleteDoors_OnEndGeneration;
        }

        private void DungeonGen_OnStartGeneration()
        {
            StopAllCoroutines();

            foreach (Transform child in dungeonParent.transform)
            {
                Destroy(child.gameObject);
            }

            _savedRoom = RectInt.zero;
            _wallPositions.Clear();
            _floorPositions.Clear();
        }

        private void deleteDoors_OnEndGeneration()
        {
            StartCoroutine(SpawnDungeonAssets());
        }

        //[Button]
        public IEnumerator SpawnDungeonAssets()
        {
            DispatchOnStartGenerationEvent();

            foreach (Transform child in dungeonParent.transform)
            {
                Destroy(child.gameObject);
            }

            yield return SpawnWallsForRooms();
            Debug.Log("Generating Rooms is done");
            //SpawnFloorsForRooms();
            yield return (SpawnFloorsForRooms());
            Debug.Log("Generating Floors is done");

            yield return null;

            DispatchOnEndGenerationEvent();
        }

        private IEnumerator SpawnWallsForRooms()
        {
            _savedRoom = RectInt.zero;

            foreach (var door in _dungeonGen.doors)
            {
                if (_dungeonGen.doorSize > 1)
                {
                    var doorSize = _dungeonGen.doorSize;

                    for (int i = 0; i < doorSize; i++)
                    {
                        //Debug.Log("doorsize = " + i);
                        if (door.width > door.height)
                        {
                            _doorOffset = new(i, 0, 0);
                        }
                        else
                        {
                            _doorOffset = new(0, 0, i);
                        }
                        _wallPositions.Add(new Vector3(door.x, 0, door.y) + _overallOffset + _doorOffset);
                    }
                }
                else
                {
                    _wallPositions.Add(new Vector3(door.x, 0, door.y) + _overallOffset);
                }
            }

            foreach (var room in _dungeonGen.doneRooms)
            {
                //SpawnWallsForRoom(room);
                yield return SpawnWallsForRoom(room);
            }
        }

        private IEnumerator SpawnWallsForRoom(RectInt room)
        {
            for (int i = room.xMin; i < room.xMax; i++)
            {
                Vector3 spawnPos = new Vector3(i, 0, room.yMin) + _overallOffset;

                GameObject horizontalWallFront = AddWall(spawnPos);
                if (horizontalWallFront != null)
                {
                    horizontalWallFront.name = "Horizontal_Wall_Front_" + i;
                }
                if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);

                spawnPos.z = room.yMax - .5f;

                GameObject horizontalWallBack = AddWall(spawnPos);
                if (horizontalWallBack != null)
                {
                    horizontalWallBack.name = "Horizontal_Wall_Back_" + i;
                }
                if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);
            }

            for (int i = room.yMin; i < room.yMax; i++)
            {
                Vector3 spawnPos = new Vector3(room.xMin, 0, i) + _overallOffset;

                GameObject verticalWallLeft = AddWall(spawnPos);
                if (verticalWallLeft != null)
                {
                    verticalWallLeft.name = "Vertical_Wall_Left_" + i;
                }
                if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);

                spawnPos.x = room.xMax - .5f;

                GameObject verticalWallRight = AddWall(spawnPos);
                if (verticalWallRight != null)
                {
                    verticalWallRight.name = "Vertical_Wall_Right_" + i;
                }
                if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);
            }
        }

        private GameObject AddWall(Vector3 spawnPos)
        {
            if (_wallPositions.Contains(spawnPos)) return null;

            GameObject Wall = Instantiate(wallPrefab, spawnPos, Quaternion.identity, dungeonParent);
            _wallPositions.Add(Wall.transform.position);

            return Wall;
        }
        private IEnumerator SpawnFloorsForRooms()
        {
            _savedRoom = RectInt.zero;

            for (int i = 0; i < _dungeonGen.doneRooms.Count; i++)
            {
                var room = _dungeonGen.doneRooms[i];
                //SpawnFloorForRooms(room);
                yield return SpawnFloorForRooms(room);
            }

            foreach (var door in _dungeonGen.doors)
            {
                Vector3 spawnPos = new();
                if (_dungeonGen.doorSize > 1)
                {
                    var doorSize = _dungeonGen.doorSize;

                    for (int i = 0; i < doorSize; i++)
                    {
                        //Debug.Log("doorsize = " + i);
                        if (door.width > door.height)
                        {
                            _doorOffset = new(i, 0, 0);
                        }
                        else
                        {
                            _doorOffset = new(0, 0, i);
                        }
                        spawnPos = new Vector3(door.x, 0, door.y) + _overallOffset + _doorOffset;
                        GameObject floorPiece = AddFloor(spawnPos);
                        if (floorPiece != null)
                        {
                            floorPiece.name = "Floor_Piece_Door";
                        }
                        if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);
                    }
                }
                else
                {
                    spawnPos = new Vector3(door.x, 0, door.y) + _overallOffset;
                    GameObject floorPiece = AddFloor(spawnPos);
                    if (floorPiece != null)
                    {
                        floorPiece.name = "Floor_Piece_Door";
                    }
                    if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);
                }
            }
        }

        private IEnumerator SpawnFloorForRooms(RectInt room)
        {
            for (int i = room.xMin + 1; i < room.xMax - 1; i++)
            {
                for (int j = room.yMin + 1; j < room.yMax - 1; j++)
                {
                    Vector3 spawnPos = new Vector3(i, 0, j) + _overallOffset;

                    GameObject floorPiece = AddFloor(spawnPos);
                    if (floorPiece != null)
                    {
                        floorPiece.name = "Floor_Piece_" + i;
                    }
                    if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);
                }
            }
        }

        private GameObject AddFloor(Vector3 spawnPos)
        {
            if (_floorPositions.Contains(spawnPos)) return null;

            GameObject floorPiece = Instantiate(floorPrefab, spawnPos, Quaternion.Euler(90, 0, 0), dungeonParent);
            _floorPositions.Add(floorPiece.transform.position);

            return floorPiece;
        }
    }
}