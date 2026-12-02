using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

namespace JJN.DungeonGeneration
{
    public class EventAfterDungeonGeneration : Generator
    {
        private NewDungeonGenerator _dungeonGen;
        private GateGeneration _gateGen;

        public UnityEvent TurnOn;
        public UnityEvent TurnOff;

        private void Start()
        {
            _dungeonGen = GetComponent<NewDungeonGenerator>();
            _gateGen = GetComponent<GateGeneration>();

            _dungeonGen.OnStartGeneration += dungeonGen_OnStartGeneration;
            _gateGen.OnEndGeneration += GateGeneration_OnEndGeneration;
        }

        private void dungeonGen_OnStartGeneration()
        {
            TurnOff?.Invoke();
        }

        private void GateGeneration_OnEndGeneration()
        {
            TurnOn?.Invoke();  
        }
    }
}
