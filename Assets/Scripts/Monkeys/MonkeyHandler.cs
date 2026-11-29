using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Video;

namespace CloonsTD {
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Animator))]
    public class MonkeyHandler : MonoBehaviour {
        private static readonly int ANIMATOR_UPGRADE_LEVEL = Animator.StringToHash("UpgradeLevel");
        private const string TARGET_TAG = "Cloon";

        private readonly List<Transform> inRange = new();
        private CircleCollider2D _bloonCollider;

        [SerializeField]
        private MonkeyData _data;

        private SpriteRenderer _spriteRenderer;
        private Animator _animator;

        private MonkeyStats _stats;
        private int _upgradeLevel;

        private Transform _target;

        public bool CanUpgrade => _upgradeLevel < _data.upgrades.Length;
        public MonkeyUpgrade? NextUpgrade => CanUpgrade ? _data.upgrades[_upgradeLevel] : null;

        public UIUpgradePanel _uiUpgradePanel;


        private void LookAt2D(Transform target) {
            // print("LookAt2D: " + target.name);
            // transform.LookAt only works in 3D
            var direction = target.position - transform.position;
            var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg; // get the angle and convert it from radians to degrees
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        IEnumerator Shoot() {
            while (true) {
                if (_target != null) StartThrow();
                yield return new WaitForSeconds(1f / _stats.fireRate);
            }
        }

        private void StartThrow() {
            var stateInfo = _animator.GetCurrentAnimatorClipInfo(0)[0];
            _animator.speed = _stats.fireRate * stateInfo.clip.length;
            _animator.Play(_animator.GetCurrentAnimatorStateInfo(0).fullPathHash, 0, 0f); // reset animation to start
        }

        // called by the animation event (same name) when the projectile is released.
        private void ReleaseVolley() {
            if (_target == null) return;

            var count = _data.projectilesPerShot;
            var isFullCircle = _data.spreadAngle >= 360f;
            // A full circle has no edges, so divide by count to avoid stacking the first and last shot.
            var step = count <= 1 ? 0f : _data.spreadAngle / (isFullCircle ? count : count - 1);
            var startAngle = isFullCircle ? 0f : -_data.spreadAngle / 2f;

            for (var i = 0; i < count; i++) {
                var rotation = transform.rotation * Quaternion.Euler(0, 0, startAngle + step * i);
                var projectile = PoolManager.Spawn(_stats.projectilePrefab, transform.position, rotation);
                projectile.Init(_stats);
            }
        }

        private void Awake() {
            _stats = new MonkeyStats {
                projectilePrefab = _data.projectilePrefab,
                projectileSpeed = _data.projectileSpeed,
                destroyProjectileOnRangeExit = _data.destroyProjectileOnRangeExit,

                damage = _data.damage,
                pierce = _data.pierce,
                range = _data.range,
                fireRate = _data.fireRate
            };
            _bloonCollider = GetComponent<CircleCollider2D>();
            _bloonCollider.radius = _data.range;
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _animator = GetComponent<Animator>();

            // since monkeys get dynamically instanciated, we can't just assign the UIUpgradePanel in the inspector. 
            // find the ui in the scene. (this is safe! it doesn't make sense for a scene to have more than one UIUpgradePanel)
            _uiUpgradePanel = FindAnyObjectByType<UIUpgradePanel>();
            Assert.IsNotNull(_uiUpgradePanel, "UIUpgradePanel not found in the scene!");
        }

        private void OnEnable() {
            if (_uiUpgradePanel != null) {
                _uiUpgradePanel.OnUpgradeClicked += Upgrade;
            }
        }

        private void OnDisable() {
            if (_uiUpgradePanel != null) {
                _uiUpgradePanel.OnUpgradeClicked -= Upgrade;
            }
        }

        [ContextMenu("Upgrade")]
        public void Upgrade() {
            if (!CanUpgrade) {
                print($"Can't upgrade monkey {name}");
                return;
            }

            var upgrade = _data.upgrades[_upgradeLevel];
            _upgradeLevel++;

            _stats.damage += upgrade.damageBonus;
            _stats.pierce += upgrade.pierceBonus;
            _stats.range += upgrade.rangeBonus;

            Assert.IsTrue(upgrade.fireRateMultiplier > 0f, $"Fire rate multiplier must be > 0. Got {upgrade.fireRateMultiplier} for upgrade {upgrade.upgradeName}");
            _stats.fireRate *= upgrade.fireRateMultiplier;

            if (upgrade.projectilePrefabOverride != null) {
                _stats.projectilePrefab = upgrade.projectilePrefabOverride;
            }

            if (upgrade.spriteOverride != null) {
                _spriteRenderer.sprite = upgrade.spriteOverride;
            }

            _bloonCollider.radius = _stats.range;

            _animator.SetInteger(ANIMATOR_UPGRADE_LEVEL, (_upgradeLevel + 1));
        }

        private void Start() {
            StartCoroutine(Shoot());
        }

        private void Update() {
            if (_target == null) {
                inRange.RemoveAll(t => t == null); // remove all dead entries
                _target = inRange.Count > 0 ? inRange[0] : null; // try to get a new target if we don't have one
            }

            if (_target == null || !_data.aimsAtTarget) return;

            LookAt2D(_target);
        }

        private void OnTriggerEnter2D(Collider2D other) {
            print("OnTriggerEnter2D: " + other.name);
            if (other.CompareTag(TARGET_TAG))
                inRange.Add(other.transform);
        }

        private void OnTriggerExit2D(Collider2D other) {
            print("OnTriggerExit2D: " + other.name);
            inRange.Remove(other.transform);
            if (other.transform == _target) _target = null;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected() {
            if (_data == null) return;
            UnityEditor.Handles.color = new Color(1f, 0f, 0f, 0.05f);
            UnityEditor.Handles.DrawSolidDisc(transform.position, Vector3.forward, _stats.range);
        }
#endif

    }
};
