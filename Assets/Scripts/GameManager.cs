using System;
using System.Collections;
using UnityEngine;

namespace CloonsTD {
    public class GameManager : MonoBehaviour {
        // scene-scoped singleton
        public static GameManager main;

        public static event Action<float> OnHPChanged = delegate { };
        public static event Action<bool> OnRoundRunningChanged = delegate { };

        [SerializeField] private SaveData _saveData;
        [SerializeField] private LevelData _levelData;

        private float _hp;
        public float HP {
            get { return _hp; }
            private set {
                _hp = Mathf.Clamp(value, 0, _levelData.startingHP);
                HP = _hp;
                OnHPChanged.Invoke(HP);
            }
        }

        private bool _isRoundRunning;
        public bool IsRoundRunning {
            get { return _isRoundRunning; }
            private set {
                if (_isRoundRunning == value) return;
                _isRoundRunning = value;
                OnRoundRunningChanged.Invoke(_isRoundRunning);
            }
        }
        private int _nextRoundIndex;

        private void Awake() {
            if (main != null && main != this) {
                Destroy(gameObject);
                return;
            }
            main = this;
            HP = _levelData.startingHP;
        }

        private void OnDestroy() {
            if (main == this) main = null;
        }

        private void Start() {
            _saveData.OnLevelStart.Invoke(_saveData.currentData.level);
            OnHPChanged.Invoke(HP);
        }

        public void StartNextRound() {
            if (_isRoundRunning || _nextRoundIndex >= _levelData.rounds.Length) return;

            var nextRound = _levelData.rounds[_nextRoundIndex];
            print($"Starting round {_nextRoundIndex + 1} with {nextRound.cloonsToSpawn} cloons.");
            StartCoroutine(RunRound(nextRound));
        }

        private IEnumerator RunRound(RoundSettings round) {
            var currentRoundNumber = _nextRoundIndex + 1;
            IsRoundRunning = true;
            _saveData.OnRoundStarted.Invoke(currentRoundNumber); // round data is 1-indexed



            // randomly spawn bloons based on the round settings
            for (int i = 0; i < round.cloonsToSpawn; i++) {
                var randomCloon = round.spawnableCloons[UnityEngine.Random.Range(0, round.spawnableCloons.Length)];
                CloonManager.main.SpawnCloon(randomCloon);
                yield return new WaitForSeconds(round.spawnRate);
            }

            yield return new WaitUntil(() => Cloon.ActiveCount == 0); // wait until all cloons are gone, either by getting popper or reaching the end of the path

            _nextRoundIndex++;
            IsRoundRunning = false;
            _saveData.OnRoundFinished.Invoke(_nextRoundIndex); // round data is 1-indexed
        }
    }
}