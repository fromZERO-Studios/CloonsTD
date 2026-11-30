using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace CloonsTD {
    public class MonkeyPlacer : MonoBehaviour {
        public static MonkeyPlacer main;

        private const int PREVIEW_SORTING_ORDER = 100;

        private static readonly Color VALID_RANGE_COLOR = new(0f, 1f, 0f, 0.25f);
        private static readonly Color INVALID_RANGE_COLOR = new(1f, 0f, 0f, 0.25f);
        private static readonly Color PREVIEW_SPRITE_COLOR = new(1f, 1f, 1f, 0.7f);

        [SerializeField] private LayerMask _noPlacementLayers;
        [Tooltip("White circle sprite exactly 1 unit wide (Create > 2D > Sprites > Circle)")]
        [SerializeField] private Sprite _rangeSprite;
        [Tooltip("Minimum distance between the centers of 2 towers")]
        [SerializeField, Min(0f)] private float _towerRadius = 0.4f;
        [Tooltip("Max distance from a monkey's center that a click can select it")]
        [SerializeField, Min(0f)] private float _selectRadius = 0.5f;

        private readonly List<MonkeyHandler> _placedMonkeys = new();

        private Camera _camera;
        private UIUpgradePanel _upgradePanel;

        private MonkeyHandler _pendingPrefab;
        private GameObject _preview;
        private SpriteRenderer _previewSprite;
        private SpriteRenderer _previewRange;

        public bool IsPlacing => _pendingPrefab != null;

        private void Awake() {
            if (main != null && main != this) {
                Destroy(gameObject);
                return;
            }
            main = this;

            Assert.IsNotNull(_rangeSprite, "Range sprite is not assigned in the MonkeyPlacer");
            _camera = Camera.main;
            CreatePreview();
        }

        private void Start() {
            // the HUD is a separate prefab, so the panel can't be assigned in this prefab's Inspector
            _upgradePanel = FindAnyObjectByType<UIUpgradePanel>();
        }

        private void OnDestroy() {
            if (main == this) main = null;
        }

        // called by the HUD when the player clicks a tower button
        public void BeginPlacing(MonkeyHandler monkeyPrefab) {
            if (!EconomyManager.CanAfford(monkeyPrefab.Data.cost)) return;

            _pendingPrefab = monkeyPrefab;
            _previewSprite.sprite = monkeyPrefab.GetComponent<SpriteRenderer>().sprite;

            var rangeDiameter = monkeyPrefab.Data.range * 2f;
            _previewRange.transform.localScale = new Vector3(rangeDiameter, rangeDiameter, 1f);

            _preview.SetActive(true);
            HideUpgradePanel();
        }

        public void CancelPlacing() {
            _pendingPrefab = null;
            _preview.SetActive(false);
        }

        private void Update() {
            var mouse = Mouse.current;
            var isPaused = Time.timeScale == 0f;
            if (mouse == null || isPaused) return;

            var mouseWorldPosition = GetMouseWorldPosition(mouse);

            if (IsPlacing) {
                UpdatePlacing(mouse, mouseWorldPosition);
            } else {
                UpdateSelecting(mouse, mouseWorldPosition);
            }
        }

        private void UpdatePlacing(Mouse mouse, Vector2 mouseWorldPosition) {
            _preview.transform.position = mouseWorldPosition;

            var canPlace = CanPlaceAt(mouseWorldPosition);
            _previewRange.color = canPlace ? VALID_RANGE_COLOR : INVALID_RANGE_COLOR;

            if (mouse.rightButton.wasPressedThisFrame) {
                CancelPlacing();
            } else if (mouse.leftButton.wasPressedThisFrame && canPlace) {
                Place(mouseWorldPosition);
            }
        }

        private void UpdateSelecting(Mouse mouse, Vector2 mouseWorldPosition) {
            if (!mouse.leftButton.wasPressedThisFrame || IsPointerOverUI()) return;

            var clickedMonkey = FindMonkeyAt(mouseWorldPosition);
            if (clickedMonkey != null) {
                if (_upgradePanel != null) _upgradePanel.Show(clickedMonkey);
            } else {
                HideUpgradePanel();
            }
        }

        private void Place(Vector2 position) {
            if (EconomyManager.SpendCash(_pendingPrefab.Data.cost)) {
                var monkey = Instantiate(_pendingPrefab, position, Quaternion.identity);
                _placedMonkeys.Add(monkey);
            }
            CancelPlacing();
        }

        private bool CanPlaceAt(Vector2 position) {
            if (IsPointerOverUI()) return false;
            if (!EconomyManager.CanAfford(_pendingPrefab.Data.cost)) return false;
            if (Physics2D.OverlapCircle(position, _towerRadius, _noPlacementLayers) != null) return false;
            return !IsTooCloseToPlacedMonkey(position);
        }

        private bool IsTooCloseToPlacedMonkey(Vector2 position) {
            var minimumDistance = _towerRadius * 2f;
            foreach (var monkey in _placedMonkeys) {
                if (monkey != null && Vector2.Distance(position, monkey.transform.position) < minimumDistance) return true;
            }
            return false;
        }

        private MonkeyHandler FindMonkeyAt(Vector2 position) {
            MonkeyHandler closestMonkey = null;
            var closestDistance = _selectRadius;

            foreach (var monkey in _placedMonkeys) {
                if (monkey == null) continue;

                var distance = Vector2.Distance(position, monkey.transform.position);
                if (distance <= closestDistance) {
                    closestMonkey = monkey;
                    closestDistance = distance;
                }
            }
            return closestMonkey;
        }

        private void HideUpgradePanel() {
            if (_upgradePanel != null) _upgradePanel.Hide();
        }

        private static bool IsPointerOverUI() {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        private Vector2 GetMouseWorldPosition(Mouse mouse) {
            return _camera.ScreenToWorldPoint(mouse.position.ReadValue());
        }

        private void CreatePreview() {
            // create a preview with a new GameObject instead of using the prefab's sprite directly, 
            // so we can change its color and scale without affecting the prefab.
            _preview = new GameObject("PlacementPreview");
            _preview.transform.SetParent(transform, false);
            _preview.SetActive(false);

            _previewSprite = _preview.AddComponent<SpriteRenderer>();
            _previewSprite.color = PREVIEW_SPRITE_COLOR;
            _previewSprite.sortingOrder = PREVIEW_SORTING_ORDER;

            var range = new GameObject("Range");
            range.transform.SetParent(_preview.transform, false);
            _previewRange = range.AddComponent<SpriteRenderer>();
            _previewRange.sprite = _rangeSprite;
            _previewRange.sortingOrder = PREVIEW_SORTING_ORDER - 1;
        }
    }
}
