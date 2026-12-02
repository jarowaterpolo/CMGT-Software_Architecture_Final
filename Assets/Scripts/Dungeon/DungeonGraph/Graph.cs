namespace JJN.DungeonGeneration
{
    using System.Collections.Generic;
    using System.Linq;

    public class Graph<T>
    {
        private Dictionary<T, List<T>> _adjacencyList;
        public Graph()
        {
            _adjacencyList = new Dictionary<T, List<T>>();
        }

        public void AddNode(T node)
        {
            if (!_adjacencyList.ContainsKey(node))
            {
                _adjacencyList[node] = new List<T>();
            }
        }

        public void AddEdge(T fromNode, T toNode)
        {
            if (!_adjacencyList.ContainsKey(fromNode))
            {
                AddNode(fromNode);
            }
            if (!_adjacencyList.ContainsKey(toNode))
            {
                AddNode(toNode);
            }

            _adjacencyList[fromNode].Add(toNode);
            _adjacencyList[toNode].Add(fromNode);
        }
        public T GetFirstKey()
        {
            return _adjacencyList.Keys.First();
        }
        public List<T> GetKeyList()
        {
            return new List<T>(_adjacencyList.Keys);
        }

        public IEnumerable<T> GetKeys()
        {
            return _adjacencyList.Keys;
        }

        public bool ContainsNode(T node)
        {
            return _adjacencyList.ContainsKey(node);
        }

        public List<T> GetNeighbors(T node)
        {
            return new List<T>(_adjacencyList[node]);
        }

        public int Count()
        {
            return _adjacencyList.Count;
        }

        public void ClearGraph()
        {
            _adjacencyList.Clear();
        }
    }
}