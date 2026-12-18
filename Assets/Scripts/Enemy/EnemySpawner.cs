using JJN.PlayerSystem;
using JJN.ScriptableObjects;
using JJN.DungeonGeneration;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace JJN.Enemy
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField]
        private Stage[] stages;
        [SerializeField]
        private float spawnDelay;
        [SerializeField]
        private Transform enemyParent;
        [SerializeField]
        private int maxEnemyCount;
        [SerializeField]
        private IntValueWithAction stage;

        [SerializeField]
        private float spawnSphereRange;

        private NewDungeonGenerator _dungeonGen;
        private List<RectInt> _doneRooms = new();

        private Vector3 _spawnPos;
        private int _enemiesAlive;
        private bool _bossSpawned;


        void Start()
        {
            _dungeonGen = GameObject.FindGameObjectWithTag("DungeonGenerator").GetComponent<NewDungeonGenerator>();
        }

        public void StartSpawningEnemies()
        {
            GetDoneRooms();
            StartCoroutine(SpawnEnemies());
        }
        private void GetDoneRooms()
        {
            _doneRooms = _dungeonGen.doneRooms;
        }

        private IEnumerator SpawnEnemies()
        {
            while (!PlayerDeathController.IsDead && _enemiesAlive < maxEnemyCount)
            {
                yield return new WaitForSeconds(spawnDelay);
                var randomRoom = _doneRooms[Random.Range(1, _doneRooms.Count)];
                _spawnPos = new(randomRoom.x + randomRoom.width / 2, 1, randomRoom.y + randomRoom.height / 2);
                var spawnPosAfterOffset = _spawnPos + new Vector3(Random.Range(-spawnSphereRange, spawnSphereRange), 0, Random.Range(-spawnSphereRange, spawnSphereRange));
                if (stage.value >= stages.Length)
                {
                    stage.value = stages.Length - 1;
                }
                int enemyPrefabLength =  stages[stage.value].enemyPrefabs.Length;

                int randomNumber;
                GameObject enemyPrefab;

                if (!_bossSpawned)
                {
                    randomNumber = Random.Range(0, enemyPrefabLength + 1);
                }
                else
                {
                    randomNumber = Random.Range(0, enemyPrefabLength);
                }

                if (randomNumber >= enemyPrefabLength)
                {
                    enemyPrefab = stages[stage.value].bossPrefab;
                    _bossSpawned = true;
                }
                else
                {
                    enemyPrefab = stages[stage.value].enemyPrefabs[Random.Range(0, stages[stage.value].enemyPrefabs.Length)];
                }

                Instantiate(enemyPrefab, spawnPosAfterOffset, Quaternion.identity, enemyParent);
                _enemiesAlive++;
            }
            yield return null;
            StartCoroutine(SpawnEnemies());
        }
        void changeEnemyAliveCount(EventData eventData)
        {
            _enemiesAlive--;
        }

        void IncreaseStage(EventData eventData)
        {
            stage.value++;
        }

        void ResetStage()
        {
            stage.ResetValue();
        }

        private void OnDrawGizmos()
        {
            DebugExtension.DebugWireSphere(_spawnPos, new Color(1, 0, 0, 0.2f), spawnSphereRange, 5);
        }

        private void OnEnable()
        {
            EventBus<EnemyDieEventData>.OnEventPublished += changeEnemyAliveCount; 
            EventBus<AdvanceStageEventData>.OnEventPublished += IncreaseStage;
            PlayerDeathController.OnPlayerReset += ResetStage;
        }

        private void OnDisable()
        {
            EventBus<EnemyDieEventData>.OnEventPublished -= changeEnemyAliveCount;
            EventBus<AdvanceStageEventData>.OnEventPublished -= IncreaseStage;
            PlayerDeathController.OnPlayerReset -= ResetStage;
        }
    }
}
