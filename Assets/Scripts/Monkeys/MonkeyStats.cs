using System;
using UnityEngine;

namespace CloonsTD {
    [Serializable]
    public struct MonkeyStats {
        public Projectile projectilePrefab;
        public float projectileSpeed;
        public bool destroyProjectileOnRangeExit;

        public int damage;
        public int pierce;
        public float range;
        public float fireRate;
    }
}