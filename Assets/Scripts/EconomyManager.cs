using System;
using UnityEngine;

namespace CloonsTD {

    public class EconomyManager : MonoBehaviour {
        public static EconomyManager main;

        [Header("Initial configuration")]
        [SerializeField] private int startingCash = 100;

        public int CurrentCash { get; private set; }

        // Event to automatically update the UI when the money changes
        public static event Action<int> OnCashChanged;

        private void Awake() {
            if (main != null && main != this) {
                Destroy(gameObject);
                return;
            }
            main = this;
            CurrentCash = startingCash;
        }

        private void Start() {
            OnCashChanged?.Invoke(CurrentCash);
        }

        public static void AddCash(int amount) {
            if (main == null || amount <= 0) return;

            main.CurrentCash += amount;
            OnCashChanged?.Invoke(main.CurrentCash);
        }

        public static bool CanAfford(int cost) {
            return main != null && main.CurrentCash >= cost;
        }

        public static bool SpendCash(int amount) {
            if (!CanAfford(amount) || amount < 0) return false;

            main.CurrentCash -= amount;
            OnCashChanged?.Invoke(main.CurrentCash);
            return true;
        }
    }
}
