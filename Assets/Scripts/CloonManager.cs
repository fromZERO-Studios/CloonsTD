using UnityEngine;

namespace CloonsTD {

    public class CloonManager : MonoBehaviour {
        public static CloonManager main;
        public Transform[] checkpoints;

        public CloonData cloonData;

        private void Awake() {
            main = this;
        }

        private void Start() {
            if (cloonData != null) {
                SpawnCloon(cloonData);
            }
        }

        public void SpawnCloon(CloonData cloonData) {
            Vector3 spawnPos = checkpoints.Length > 0 ? checkpoints[0].position : Vector3.zero;
            Cloon cloon = PoolManager.Spawn(cloonData.prefab, spawnPos, Quaternion.identity);
            cloon.Initialize(cloonData);
        }
    }
}