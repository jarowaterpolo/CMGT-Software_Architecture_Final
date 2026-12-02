namespace JJN.DungeonGeneration
{
using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

    public class GraphGenerator : Generator
    {
        private List<RectInt> _doneRooms = new();
        private List<RectInt> _doors = new();

        [HideInInspector]
        public Graph<Vector3> roomGraph;
        [HideInInspector]
        public Graph<Vector3> doorGraph;

        private NewDungeonGenerator _dungeonGen;

        void Start()
        {
            _dungeonGen = GetComponent<NewDungeonGenerator>();
            _doneRooms = _dungeonGen.doneRooms;
            _doors = _dungeonGen.doors;

            roomGraph = new Graph<Vector3>();
            doorGraph = new Graph<Vector3>();

            _dungeonGen.OnStartGeneration += DungeonGen_OnStartGeneration;
            _dungeonGen.OnEndGeneration += DungeonGen_OnEndGeneration;
        }
        void Update()
        {
            DrawAll();
        }

        private void DungeonGen_OnStartGeneration()
        {
            roomGraph.ClearGraph();
            doorGraph.ClearGraph();
        }

        private void DungeonGen_OnEndGeneration()
        {
            StartCoroutine(GenerateGraph());
        }

        public void MakeGraphKeysRoom(int i)
        {
            Vector3 roomMiddle = new(_doneRooms[i].x + _doneRooms[i].width / 2, 0, _doneRooms[i].y + _doneRooms[i].height / 2);
            roomGraph.AddNode(roomMiddle);
        }

        public void GetGraphEdgesRoom(int i)
        {
            foreach (var door in _doors)
            {
                if (AlgorithmsUtils.Intersects(_doneRooms[i], door))
                {
                    var middleRoom = new Vector3(_doneRooms[i].position.x + _doneRooms[i].width / 2, 0, _doneRooms[i].position.y + _doneRooms[i].height / 2);
                    Vector3 doorMiddle = new(door.x + door.width / 2f, 0, door.y + door.height / 2f);
                    roomGraph.AddEdge(middleRoom, doorMiddle);
                }
            }
        }

        public void MakeGraphKeysDoor(int i)
        {
            Vector3 doorMiddle = new(_doors[i].x + _doors[i].width / 2f, 0, _doors[i].y + _doors[i].height / 2f);
            doorGraph.AddNode(doorMiddle);
        }

        [Button(enabledMode: EButtonEnableMode.Playmode)]
        public IEnumerator GenerateGraph()
        {
            Random.InitState(_dungeonGen.Seed);
            //Debug.Log("Current Seed in use = " + _dungeonGen.Seed);

            //Main --- Generator script testing
            DispatchOnStartGenerationEvent();

            yield return BuildGraph();

            DispatchOnEndGenerationEvent();
            yield return null;
        }

        IEnumerator BuildGraph()
        {
            //Debug.Log("building _Graph");
            roomGraph = new();
            doorGraph = new();

            for (int i = 0; i < _doneRooms.Count; i++)
            {
                if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);
                MakeGraphKeysRoom(i);
            }

            for (int i = 0; i < _doors.Count; i++)
            {
                if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);
                MakeGraphKeysDoor(i);
            }

            for (int i = 0; i < _doneRooms.Count; i++)
            {
                if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);
                GetGraphEdgesRoom(i);
            }

            yield return null;
        }

        public IEnumerator ReBuildGraph()
        {
            _doneRooms = _dungeonGen.doneRooms;
            _doors = _dungeonGen.doors;
            roomGraph.ClearGraph();
            doorGraph.ClearGraph();
            yield return BuildGraph();
        }

        void DrawAll()
        {
            if (!DoDebugDraw) return;

            if (roomGraph != null)
            {
                if (roomGraph.GetKeyList() != null && roomGraph.GetKeyList().Count != 0)
                {
                    foreach (var node in roomGraph.GetKeyList())
                    {
                        DebugExtension.DebugWireSphere(node, colors[2]);

                        foreach (var value in roomGraph.GetNeighbors(node))
                        {
                            Debug.DrawLine(node, value, colors[2]);
                        }
                    }
                }
            }

            if (doorGraph.GetKeyList() != null && doorGraph.GetKeyList().Count != 0)
            {
                foreach (var node in doorGraph.GetKeyList())
                {
                    DebugExtension.DebugWireSphere(node, colors[2]);
                }
            }
        }
    }

}