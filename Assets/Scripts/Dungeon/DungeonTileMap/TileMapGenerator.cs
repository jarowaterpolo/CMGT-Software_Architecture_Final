namespace JJN.DungeonGeneration
{
    using UnityEngine;
    public class TileMapGenerator : Generator
    {
        private NewDungeonGenerator _dungeonGen;
        private DeleteDoors _deleteDoors;

        private int[,] _tileMap;
        private void Start()
        {
            _dungeonGen = GetComponent<NewDungeonGenerator>();
            _deleteDoors = GetComponent<DeleteDoors>();

            _deleteDoors.OnEndGeneration += deleteDoors_OnEndGeneration;
        }

        private void deleteDoors_OnEndGeneration()
        {
            GenerateTileMap();
        }

        public void GenerateTileMap()
        {
            DispatchOnStartGenerationEvent();

            int[,] tilemap = new int[_dungeonGen.startRoom.height, _dungeonGen.startRoom.width];
            int rows = tilemap.GetLength(0);
            int cols = tilemap.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    tilemap[i, j] = 0;
                }
            }

            foreach (var room in _dungeonGen.doneRooms)
            {
                AlgorithmsUtils.FillRectangleOutline(tilemap, room, 1);
            }

            foreach (var door in _dungeonGen.doors)
            {
                AlgorithmsUtils.FillRectangle(tilemap, door, 0);
            }

            _tileMap = tilemap;

            DispatchOnEndGenerationEvent();
        }

        public int[,] GetTileMap()
        {
            return _tileMap;
        }
    }
}