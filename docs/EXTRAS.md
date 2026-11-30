## Requisitos adicionales

- **Pools** genéricas (`ObjectPool`), una por prefab, para Cloons y proyectiles:
  - Scripts: PoolManager, PooledObject
- **Físicas**:
  - Rigidbody2D con `MovePosition`/`linearVelocity` en FixedUpdate (Scripts: Cloon, StraightProjectile, BoomerangProjectile)
  - Triggers para impactos con pierce y rango de los monos (Scripts: Projectile, MonkeyHandler)
  - `OverlapCircle` + LayerMask para zonas no colocables (Script: MonkeyPlacer)
- **Animaciones** mediante Animator Controllers, una por upgrade:
  - Art/Sprites/DartMonkey, BoomerangMonkey, TackShooter
  - Animation Event `ReleaseVolley` para disparar en el frame exacto (Script: MonkeyHandler)
- **Pathfinding** por checkpoints:
  - Scripts: CloonManager, Cloon
- **IA de los enemigos**: los Cloons se dividen en hijos al explotar y el daño sobrante pasa a ellos:
  - Script: Cloon
- **IA de las torres**: targeting, rotación hacia el objetivo y disparo en spread:
  - Script: MonkeyHandler

## Extras

- **Sistema de mejoras** de torres con 7 niveles por mono, que modifican daño, perforación, rango, cadencia, proyectil y sprite:
  - Scripts: MonkeyUpgrade, MonkeyHandler, UIUpgradePanel
  - Datos: Data/Monkeys (DartMonkey, BoomerangMonkey, TackShooter)
- **Colocación de torres** con vista previa del rango en verde/rojo según si se puede colocar, cancelación con clic derecho y selección de torres ya colocadas:
  - Script: MonkeyPlacer
- **Economía** con dinero por Cloon explotado y botones de torre que se desactivan si no hay suficiente dinero:
  - Scripts: EconomyManager, UITowerSelector, UICashDisplay
- **3 niveles** con rondas configurables (cantidad, tipos de Cloon y ritmo de aparición):
  - Script: LevelData
  - Datos: Data/Level (Level1Data, Level2Data, Level3Data)
- **Menú de opciones y pausa**:
  - Scene: UIOptions + escape dentro de los Levels, cargada de forma aditiva sobre el nivel
  - Scripts: UIPause, UIOptions
- **Música y efectos de sonido**:
  - Script: SFXPlayer
  - AudioMixer con volúmenes separados de Master, Music y SFX (Audio/GameAudioMixer)
- **Configuración persistente** en PlayerPrefs (volúmenes y pantalla completa):
  - Script: GameSettings
- **Aviso de error al guardar** con opción de reintentar si falla la escritura del archivo:
  - Scripts: SaveSystem, UISaveError
- **Pantallas de menú principal, game over y victoria**, con opción de continuar partida, reintentar o pasar al siguiente nivel:
  - Scenes: MainMenu, UIGameOver, VictoryScene
  - Scripts: UIMainMenu, UIGameOver, VictoryManager
- **Arranque seguro desde el editor**: si se ejecuta un nivel directamente, redirige al menú principal para inicializar el sistema de guardado:
  - Script: StartFromMainMenu
- **Input System** para la pausa y el ratón:
  - InputActions, Scripts: UIPause, MonkeyPlacer
