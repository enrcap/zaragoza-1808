# ZARAGOZA 1808

Shooter en primera persona de supervivencia por oleadas, ambientado en el primer Sitio de Zaragoza (2 de julio de 1808). El jugador aguanta 10 oleadas de tropas francesas en la Plaza del Portillo y después escapa por una ruta de huida. Proyecto final en pareja de Paradigmas y Técnicas de Programación (ICAI). Entrega: 10 de enero de 2027.

El diseño completo está en `docs/GDD.md`. Es la fuente de verdad para mecánicas, valores numéricos, enemigos, oleadas, historias de usuario (HU01–HU20) y plan de trabajo. Léelo antes de implementar cualquier historia.

## Tecnología

- Unity 6000.6.8f1 con Universal Render Pipeline (URP).
- Input System nuevo, solo teclado y ratón (no hay mando).
- NavMesh (AI Navigation) para la IA clásica.
- ML-Agents solo para el zapador (versión pendiente de fijar; no cambiarla una vez fijada).
- uGUI para la interfaz.
- Plataforma: PC.

## Arquitectura

Cinco módulos. Respeta estas clases y patrones; no cambies la arquitectura sin preguntar primero. Si un cambio es necesario, actualiza también `docs/GDD.md`.

- **Núcleo:** `GameManager` (Singleton + State con las fases MainMenu, Intro, WaveActive, Intermission, Escape, Victory, Defeat, Results), `GameEvents` (Observer, eventos estáticos de C#), `ScoreManager`, `SaveSystem` (récords y opciones en JSON), `WaveManager` (lee `WaveData`), `SpawnManager` (Factory + Object Pool), `AudioManager` (Singleton).
- **Jugador:** `PlayerController`, `PlayerHealth` (IDamageable), `PlayerInteractor`, `WeaponHolder`.
- **Armas y mundo:** `Weapon` (abstracta) con `HitscanWeapon`, `ShotgunWeapon` y `MeleeWeapon`; `WeaponStats` con las mejoras como Decorator; `IInteractable` (herrería, taberna, barricada, cañón, portón de huida); `PerkEffect` (Strategy, una por bebida).
- **Enemigos:** `Enemy` (IDamageable, IPoolable) con un `IEnemyBrain` (Strategy): `FsmBrain` (State + NavMesh) o `SapperAgentBrain` (hereda de `Agent` de ML-Agents, solo el zapador). Si el modelo no está o falla, el zapador usa `FsmBrain`.
- **Interfaz:** `HUDView`, `MenuView`, `ResultsView`. Solo escuchan `GameEvents`; el código de juego no conoce la UI.

Interfaces: `IDamageable`, `IInteractable`, `IEnemyBrain`, `IPoolable`.
ScriptableObjects: `WeaponData`, `EnemyData`, `WaveData`, `PerkData`, `UpgradeData`.
Escenas: `MainMenu`, `Game` (plaza y ruta de huida), `SapperTraining` (solo para entrenar).

## Estructura de carpetas

```
Assets/_Project/
  Scripts/Core  Scripts/Player  Scripts/Weapons  Scripts/World
  Scripts/Enemies  Scripts/ML  Scripts/UI  Scripts/Data
  Data/Weapons  Data/Enemies  Data/Waves  Data/Perks  Data/Upgrades
  Prefabs/  Scenes/  Art/  Audio/  ML/Models/
ml/config/          configuración YAML de entrenamiento (sapper.yaml)
docs/GDD.md         documento de diseño
docs/TAREAS.md      commits de cada historia, por fases
docs/uml/           diagramas UML
```

## Estilo de código

- Código sencillo, de nivel estudiante: sin abstracciones extra ni variables intermedias innecesarias, más allá de los patrones del diseño.
- Código limpio sin comentarios en línea.
- Una clase por archivo, con el mismo nombre que la clase.
- Clases y métodos en PascalCase; campos privados en camelCase con `[SerializeField] private` cuando haya que verlos en el Inspector.
- Ningún valor de juego (vida, daño, precios, velocidades, oleadas) escrito a mano en el código: todo sale de los ScriptableObjects, con los valores iniciales de `docs/GDD.md`.
- Cuando te pasemos código nuestro para revisar o completar, haz correcciones mínimas y mantén su estructura y sus comentarios.

## Forma de trabajar

- Trabaja por fases del plan de `docs/GDD.md` y una historia de usuario cada vez. Antes de programar, di qué archivos vas a crear o tocar.
- No puedes usar el editor de Unity. Al terminar cada historia, da los pasos exactos en el editor: qué objetos crear, qué componentes añadir, qué referencias asignar, capas y tags, y si hay que hornear la NavMesh. Después explica cómo probarlo.
- No crees archivos `.meta` a mano y no edites escenas ni prefabs (`.unity`, `.prefab`) como texto salvo que lo pidamos.
- El reinicio de partida tiene que dejar todo como al principio: los enemigos, proyectiles y efectos vuelven a su pool y no queda nada suelto.
- Cada historia se divide en varios commits pequeños, en el orden de `docs/TAREAS.md`. Formato en español: `tipo(HUxx): descripción`, con tipo feat, fix, docs o chore (por ejemplo, `feat(HU05): WaveManager con WaveData, pausa y tecla F`). Solo se hace commit cuando el proyecto compila y lo añadido está probado.

## ML-Agents (zapador)

- Behavior name: `Sapper`. Observaciones, acciones, recompensas y currículo en la sección «Enemigos e IA» de `docs/GDD.md`.
- Se entrena en la escena `SapperTraining` con varias copias de la arena y un jugador falso.
- Entrenamiento: `mlagents-learn ml/config/sapper.yaml --run-id=sapper_01` dentro de un entorno virtual de Python.
- En el juego, el modelo `.onnx` va en `Assets/_Project/ML/Models/` y se usa en modo Inference Only.
- La carpeta `results/` y el entorno virtual no se suben al repositorio.

## Repositorio

- `.gitignore` estándar de Unity (Library, Temp, Logs, obj, Build, UserSettings).
- Git LFS para modelos, texturas, audio y modelos `.onnx` (`*.fbx`, `*.png`, `*.jpg`, `*.tga`, `*.psd`, `*.wav`, `*.mp3`, `*.ogg`, `*.onnx`).
