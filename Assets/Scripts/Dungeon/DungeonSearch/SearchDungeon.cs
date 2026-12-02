namespace JJN.DungeonGeneration
{
using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SearchDungeon : Generator
{
    private NewDungeonGenerator _dungeonGen;
    private GraphGenerator _graphGen;

    private SearchAlgorithms<Vector3> _searchAlgorithm;

    private bool _complete;

    [HideInInspector]
    public Graph<Vector3> roomGraph;

    [HideInInspector]
    public bool allRoomsReachable;
    public Dictionary<Vector3, List<Vector3>> Adjacents;



    void Start()
    {
        _graphGen = GetComponent<GraphGenerator>();
        _dungeonGen = GetComponent<NewDungeonGenerator>();

        roomGraph = _graphGen.roomGraph;

        _searchAlgorithm = new();

        _dungeonGen.OnStartGeneration += DungeonGen_OnStartGeneration;
        _graphGen.OnEndGeneration += GraphGen_OnEndGeneration;
    }
    private void GraphGen_OnEndGeneration()
    {
        if (_complete) return;
        StartCoroutine(SearchDungeonGraph());
    }
    private void DungeonGen_OnStartGeneration()
    {
        _complete = false;
    }

    [Button(enabledMode: EButtonEnableMode.Playmode)]
    public IEnumerator SearchDungeonGraph()
    {
        UnityEngine.Random.InitState(_dungeonGen.Seed);

        DispatchOnStartGenerationEvent();

        yield return Search();

        yield return null;

        DispatchOnEndGenerationEvent();
    }

    public IEnumerator Search()
    {
        roomGraph = _graphGen.roomGraph;
        var FirstRoom = roomGraph.GetFirstKey();

        Action<Vector3> DrawCircleNode = node => DebugExtension.DebugCircle(node /*+ new Vector3(0, 0, 0)*/, colors[5], 1, 3);

        (allRoomsReachable, Adjacents) = _searchAlgorithm.BFS_DungeonGeneration(roomGraph, FirstRoom, DrawCircleNode);

        if (waitingType != WaitingType.Instant) yield return CustomWait(waitingType, splitDelay);
    }
}

}