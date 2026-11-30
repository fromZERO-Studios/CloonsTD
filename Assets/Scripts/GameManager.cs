using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CloonsTD {
    public class GameManager : MonoBehaviour {
        // scene-scoped singleton
        public static GameManager main;

        private const string GAME_OVER_SCENE = "UIGameOver";

        public static event Action<int> OnHPChanged = delegate { };
        public static event Action<bool> OnRoundRunningChanged = delegate { };

        [SerializeField] private SaveData _saveData;
        [SerializeField] private LevelData _levelData;

        private int _hp;
        public int HP {
            get { return _hp; }
            private set {
                _hp = Mathf.Clamp(value, 0, _levelData.startingHP);
                OnHPChanged.Invoke(_hp);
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

        private bool _isGameOver;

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
            var roundIndex = _nextRoundIndex;
            IsRoundRunning = true;
            _saveData.OnRoundStarted.Invoke(roundIndex);



            // randomly spawn bloons based on the round settings
            for (int i = 0; i < round.cloonsToSpawn; i++) {
                var randomCloon = round.spawnableCloons[UnityEngine.Random.Range(0, round.spawnableCloons.Length)];
                CloonManager.main.SpawnCloon(randomCloon);
                yield return new WaitForSeconds(round.spawnRate);
            }

            yield return new WaitUntil(() => Cloon.ActiveCount == 0); // wait until all cloons are gone, either by getting popper or reaching the end of the path

            _nextRoundIndex++;
            _saveData.currentData.round = _nextRoundIndex;
            IsRoundRunning = false;

            var isLevelComplete = _nextRoundIndex >= _levelData.rounds.Length;
            if (isLevelComplete) _saveData.currentData.isVictory = true;

            _saveData.OnRoundFinished.Invoke(roundIndex); // saves the game

            if (isLevelComplete) SceneManager.LoadScene(GAME_OVER_SCENE);
        }

        internal void TakeDamage(int amount) {
            if (_isGameOver) return;

            HP -= amount;

            if (HP <= 0) {
                _isGameOver = true;
                Lose();
            }
        }

        private void Lose() {
            _isGameOver = true;
            StopAllCoroutines(); // stop spawning
            IsRoundRunning = false;
            _saveData.currentData.isVictory = false;
            if (SaveSystem.Instance != null) SaveSystem.Instance.SaveGame(); // null when a level is played directly from the editor
            SceneManager.LoadScene(GAME_OVER_SCENE);
        }
    }
}