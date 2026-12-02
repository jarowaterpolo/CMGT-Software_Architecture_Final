    using NaughtyAttributes;
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UIElements;

namespace JJN.DungeonGeneration
{

    public class NewDungeonGenerator : Generator
    {
        public RectInt startRoom;
        [SerializeField] private Transform Player;

        private List<RectInt> _toDoRooms = new();
        [HideInInspector]
        public List<RectInt> doneRooms = new();
        [HideInInspector]
        public List<RectInt> Overlaps = new();
        [HideInInspector]
        public List<RectInt> doors = new();

        private RectInt _currentRoom;

        public RectInt minRoomSize = new RectInt(0, 0, 8, 8);

        public bool splitHorizontally;
        public int roomIndex;

        public bool showDoneRooms = true;
        public bool showOverlaps = true;

        public Vector2 doorRandomRange = new Vector2(1, 7);
        public int doorSize = 2;

        public float dungeonDrawHeight;

        public int Seed;
        public bool useRandomSeed;

        private SearchDungeon _searchDungeon;

        private DungeonCam _cameraScript;

        public void Start()
        {
            _cameraScript = GetComponent<DungeonCam>();

            _searchDungeon = GetComponent<SearchDungeon>();
        }

        void Update()
        {
            DrawAll();
        }
        public void SplitRandom()
        {
            int random;
            RectInt newRoom = _toDoRooms[roomIndex];
            _toDoRooms.Remove(_toDoRooms[roomIndex]);
            _currentRoom = newRoom;

            if (newRoom.width <= minRoomSize.width * 2 && newRoom.height <= minRoomSize.height * 2)
            {
                doneRooms.Add(newRoom);
            }
            else
            {
                if (newRoom.height < minRoomSize.height * 2)
                {
                    splitHorizontally = true;
                }

                if (splitHorizontally == false)
                {
                    random = Random.Range(minRoomSize.height, newRoom.height - minRoomSize.height);
                    newRoom.height = random;

                    _toDoRooms.Add(newRoom);

                    newRoom.height = _currentRoom.height - random + 1;
                    newRoom.y = newRoom.y + random - 1;

                    _toDoRooms.Add(newRoom);
                }
                else
                {
                    random = Random.Range(minRoomSize.width, newRoom.width - minRoomSize.width);
                    newRoom.width = random;

                    _toDoRooms.Add(newRoom);

                    newRoom.width = _currentRoom.width - random + 1;
                    newRoom.x = newRoom.x + random - 1;

                    _toDoRooms.Add(newRoom);
                    splitHorizontally = false;
                }
            }
            //_currentRoom = new RectInt();
        }
        public void LoadDungeon()
        {
            StartCoroutine(GenerateDungeon());
        }

        [Button(enabledMode: EButtonEnableMode.Playmode)]
        public IEnumerator GenerateDungeon()
        {
            yield return null;
            _cameraScript.UpdateCam();

            if (useRandomSeed)
            {
                Seed = System.DateTime.Now.GetHashCode();
                //Debug.Log("Random Seed used = " + Seed);
            }
            else
            {
                //Debug.Log("Seed from inspector used = " + Seed);
            }

            Random.InitState(Seed);
            //Debug.Log("Current Seed in use = " + Seed);

            _toDoRooms.Clear();
            doneRooms.Clear();
            Overlaps.Clear();
            doors.Clear();

            //Main --- Generator script testing
            DispatchOnStartGenerationEvent();

            _toDoRooms.Add(startRoom);

            //O(log(n))
            while (_toDoRooms.Count > 0)
            {
                if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);
                SplitRandom();
            }

            //O(n^2)
            yield return StartCoroutine(MakeOverlaps());

            for (int i = 0; i < Overlaps.Count; i++)
            {
                if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);
                PlaceDoors(i);
            }

            _currentRoom = new();

            SetPlayerPos();

            DispatchOnEndGenerationEvent();
        }

        public IEnumerator MakeOverlaps()
        {
            for (int i = 0; i < doneRooms.Count; i++)
            {
                for (int j = i + 1; j < doneRooms.Count; j++)
                {
                    if (AlgorithmsUtils.Intersect(doneRooms[i], doneRooms[j]).width < 1 && AlgorithmsUtils.Intersect(doneRooms[i], doneRooms[j]).height < 1) continue;

                    if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);
                    GetOverlaps(i, j);
                }
            }
        }
        public void GetOverlaps(int i, int j)
        {
            var OverlapedSpace = AlgorithmsUtils.Intersect(doneRooms[i], doneRooms[j]);
            _currentRoom = OverlapedSpace;

            if (OverlapedSpace.width >= 5 * doorSize || OverlapedSpace.height >= 5 * doorSize)
            {
                Overlaps.Add(OverlapedSpace);
            }
        }

        public void PlaceDoors(int i)
        {
            var overlap = Overlaps[i];
            float Rx = Random.Range(overlap.x + 2 * doorSize, overlap.x + overlap.width - 2 * doorSize);
            float Ry = Random.Range(overlap.y + 2 * doorSize, overlap.y + overlap.height - 2 * doorSize);

            if (overlap.height == 1)
            {
                overlap.x = (int)Rx;
                overlap.width = 1 * doorSize;
            }
            else if (overlap.width == 1)
            {
                overlap.y = (int)Ry;
                overlap.height = 1 * doorSize;
            }

            _currentRoom = overlap;
            doors.Add(overlap);
        }

        public void SetPlayerPos()
        {
            Player.position = new(doneRooms[0].position.x + doneRooms[0].width / 2, 1, doneRooms[0].position.y + doneRooms[0].height / 2);
        }

        void DrawAll()
        {
            if (!DoDebugDraw) return;

            if (showDoneRooms)
            {
                //Drawing Done Rooms
                for (int i = 0; i < doneRooms.Count; i++)
                {
                    AlgorithmsUtils.DebugRectInt(doneRooms[i], colors[0], 0, false, dungeonDrawHeight);
                }
            }

            //Drawing Not Done Rooms
            for (int i = 0; i < _toDoRooms.Count; i++)
            {
                AlgorithmsUtils.DebugRectInt(_toDoRooms[i], colors[1]);
            }

            if (showOverlaps)
            {
                if (Overlaps.Count > 0)
                {
                    //Drawing Overlaps
                    for (int i = 0; i < Overlaps.Count; i++)
                    {
                        AlgorithmsUtils.DebugRectInt(Overlaps[i], colors[3], 0, false, dungeonDrawHeight);
                    }
                }
            }

            for (int i = 0; i < doors.Count; i++)
            {
                AlgorithmsUtils.DebugRectInt(doors[i], colors[4], 0, false, dungeonDrawHeight);
            }

            //Drawing Current Room
            AlgorithmsUtils.DebugRectInt(_currentRoom, colors[2], 0, false, dungeonDrawHeight);
        }
    }
}