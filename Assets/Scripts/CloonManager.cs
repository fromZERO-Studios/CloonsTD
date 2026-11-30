using UnityEngine;
using UnityEngine.VFX;

namespace CloonsTD {

    public class CloonManager : MonoBehaviour {
        public static CloonManager main;
        public Transform[] checkpoints;

        [SerializeField] private SFXPlayer sfxPlayer;

        private void Awake() {
            main = this;
        }

        public void SpawnCloon(CloonData cloonData) {
            Vector3 spawnPos = checkpoints.Length > 0 ? checkpoints[0].position : Vector3.zero;
            Cloon cloon = PoolManager.Spawn(cloonData.prefab, spawnPos, Quaternion.identity);
            cloon.Initialize(cloonData, sfxPlayer);
        }
    }
}