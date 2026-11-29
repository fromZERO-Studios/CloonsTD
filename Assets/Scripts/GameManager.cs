using System;
using UnityEngine;

namespace CloonsTD {
    public class GameManager : MonoBehaviour {
        // scene-scoped singleton
        public static GameManager main;

        public event Action<int> OnHPChanged = delegate { };

        [SerializeField] private LevelData _levelData;

        public int HP {
            get { return HP; }
            private set {
                HP = Mathf.Clamp(value, 0, _levelData.startingHP);
                OnHPChanged.Invoke(HP);
            }
        }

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
            OnHPChanged.Invoke(HP);

            foreach (var round in _levelData.rounds) {

            }
        }
    }
}