namespace JJN.DungeonGeneration
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class AddFloors : Generator
    {
        private NewDungeonGenerator _dungeonGen;
        private TileMapGenerator _tileMapGen;
        private AddWalls _addWalls;

        [SerializeField]
        private GameObject[] floorPrefabs;

        [SerializeField]
        private Transform dungeonParent;

        [SerializeField] private bool UseRecursive;

        private Vector2Int[] _directions =
        {
        new(-1,-1),
        new(0,-1),
        new(1,-1),
        new(-1,0),
        new(1,0),
        new(-1,1),
        new(0,1),
        new(1,1)
    };

        private int[,] _tileMap;

        private void Start()
        {
            _dungeonGen = GetComponent<NewDungeonGenerator>();
            _tileMapGen = GetComponent<TileMapGenerator>();
            _addWalls = GetComponent<AddWalls>();

            _dungeonGen.OnStartGeneration += dungeonGen_OnStartGeneration;
            _addWalls.OnEndGeneration += addWalls_OnEndGeneration;
        }

        private void dungeonGen_OnStartGeneration()
        {
            foreach (Transform child in dungeonParent)
            {
                Destroy(child.gameObject);
            }
        }

        private void addWalls_OnEndGeneration()
        {
            _tileMap = _tileMapGen.GetTileMap();

            DispatchOnStartGenerationEvent();
            //if (UseRecursive && !(_dungeonGen.startRoom.width > 64))
            //{
            //    RecursiveFloodFill();
            //}
            //else
            //{
            //    StartCoroutine(FloodFill());
            //}
            DispatchOnEndGenerationEvent();
        }

        private IEnumerator FloodFill()
        {
            var StartNode = _dungeonGen.doors[0].position;

            Queue<Vector2Int> ToDo = new();
            HashSet<Vector2Int> DiscoveredNodes = new();

            ToDo.Enqueue(StartNode);
            DiscoveredNodes.Add(StartNode);

            while (ToDo.Count > 0)
            {
                var currentNode = ToDo.Dequeue();

                Instantiate(floorPrefabs[0], new Vector3(currentNode.x + .5f, 0, currentNode.y + .5f), Quaternion.Euler(90, 0, 0), dungeonParent);

                foreach (var neighbor in GetNeighbors(currentNode))
                {
                    if (!DiscoveredNodes.Contains(neighbor) && _tileMap[neighbor.y, neighbor.x] != 1)
                    {
                        DiscoveredNodes.Add(neighbor);
                        ToDo.Enqueue(neighbor);
                    }
                }

                if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);
            }
        }

        private void RecursiveFloodFill()
        {
            var StartNode = _dungeonGen.doors[0].position;

            HashSet<Vector2Int> DiscoveredNodes = new();
            DiscoveredNodes.Add(StartNode);
            FloodFillRecursion(DiscoveredNodes, StartNode);
            Debug.Log("_Discovered nodes count = " + DiscoveredNodes.Count);
        }

        private void FloodFillRecursion(HashSet<Vector2Int> discovered, Vector2Int node)
        {
            Instantiate(floorPrefabs[0], new Vector3(node.x + .5f, 0, node.y + .5f), Quaternion.Euler(90, 0, 0), dungeonParent);
            foreach (var neighbor in GetNeighbors(node))
            {
                if (!discovered.Contains(neighbor) && _tileMap[neighbor.y, neighbor.x] != 1)
                {
                    discovered.Add(neighbor);
                    FloodFillRecursion(discovered, neighbor);
                }
                else if (!discovered.Contains(neighbor))
                {
                    discovered.Add(neighbor);
                }
            }
        }

        private List<Vector2Int> GetNeighbors(Vector2Int pos)
        {
            List<Vector2Int> neighbors = new();

            foreach (var dir in _directions)
            {
                neighbors.Add(pos + dir);
            }
            return neighbors;
        }
    }
}