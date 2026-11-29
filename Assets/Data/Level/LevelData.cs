using System;
using UnityEngine;

namespace CloonsTD {
    [Serializable]
    public class RoundSettings {
        public int cloonsToSpawn;
        public CloonData[] spawnableCloons;
        public float spawnRate;
    }

    [CreateAssetMenu(menuName = "CloonsTD/Level Data")]
    public class LevelData : ScriptableObject {
        public int startingHP = 100;
        public int startingCash = 650;
        public RoundSettings[] rounds;
    }
}