# Tareas y commits

Convención: mensajes en español con el formato `tipo(HUxx): descripción`, donde tipo es `feat`, `fix`, `docs` o `chore`. Solo se hace commit cuando el proyecto compila y lo añadido se ha probado.

La columna Tipo indica si es código (lo escribe Claude Code), trabajo en el editor de Unity (a mano) o datos (ScriptableObjects, configuración, modelos).

## Primera entrega: fases y commits

La primera entrega es el diseño: el repositorio de GitHub con el GDD, el UML, las historias con sus tareas y los requisitos. Se prepara en 6 fases y 20 commits, y se cierra con la etiqueta `v0.1-diseno` antes de empezar a programar.

| Fase | Commit | Qué incluye | Estado |
|---|---|---|---|
| 0. Repositorio | `chore: crear repositorio con README y .gitignore de Unity` | README con nombre, descripción corta e integrantes | Hecho |
| 0. Repositorio | `chore: configurar Git LFS` | `.gitattributes` para modelos, texturas, audio y `.onnx` | Hecho |
| 0. Repositorio | `chore: proyecto Unity 6000.6.8f1 con plantilla URP` | Carpetas `Packages` y `ProjectSettings` | Pendiente |
| 0. Repositorio | `chore: paquetes Input System y AI Navigation` | Instalados desde el Package Manager | Pendiente |
| 0. Repositorio | `chore: estructura de carpetas de Assets/_Project` | Scripts, Data, Prefabs, Scenes, Art, Audio y ML | Hecho |
| 0. Repositorio | `docs: CLAUDE.md con instrucciones para Claude Code` | Arquitectura, estilo de código y forma de trabajar | Hecho |
| 1. Descripción | `docs: GDD con visión, ambientación y bucle de partida` | `docs/GDD.md` con las primeras secciones, victoria y derrota | Hecho |
| 1. Descripción | `docs(GDD): jugador, armas, tiendas y puntuación` | Mecánicas del jugador y la economía | Hecho |
| 1. Descripción | `docs(GDD): enemigos, IA, oleadas y mapa` | Tablas de enemigos y oleadas, zapador con ML-Agents | Hecho |
| 1. Descripción | `docs(GDD): interfaz, arte, audio y URP` | Pantallas, HUD y estilo visual | Hecho |
| 2. Historias y requisitos | `docs: historias de usuario HU01–HU20 con criterios de aceptación` | Tabla de historias con prioridad | Hecho |
| 2. Historias y requisitos | `docs: tareas y commits de cada historia` | Este documento | Hecho |
| 2. Historias y requisitos | `docs: requisitos, restricciones y trazabilidad con el enunciado` | Requisitos funcionales y no funcionales | Pendiente |
| 3. UML | `docs(uml): clases del núcleo` | `docs/uml/` con el `.drawio` y su PNG: GameManager, GameEvents, WaveManager, SpawnManager, ScoreManager, SaveSystem | Pendiente |
| 3. UML | `docs(uml): clases de jugador, armas y mundo` | PlayerController, WeaponHolder, Weapon, WeaponStats, IInteractable, PerkEffect | Pendiente |
| 3. UML | `docs(uml): clases de enemigos e IA` | Enemy, IEnemyBrain, FsmBrain, SapperAgentBrain | Pendiente |
| 3. UML | `docs(uml): estados del GameManager y del enemigo` | Diagramas de estados | Pendiente |
| 3. UML | `docs: justificación de la arquitectura y los patrones` | Por qué cada patrón y dónde se usa | Pendiente |
| 4. Esqueleto (opcional) | `feat: esqueleto de clases e interfaces del UML` | Clases vacías que compilan, sin lógica | Pendiente |
| 5. Entrega | `docs: README con enlaces al GDD y al UML` | Portada del repositorio | Pendiente |
| 5. Entrega | Etiqueta `v0.1-diseno` | Exportar el GDD y el UML a PDF y subirlos a Moodle | Pendiente |

## Desarrollo: commits por historia

Las 20 historias se dividen en 71 commits repartidos en las seis fases de desarrollo; cada commit es una pieza pequeña que se puede probar sola.

### Base jugable (5–13 dic)

| HU | Commit | Tipo | Estado |
|---|---|---|---|
| HU01 | `feat(HU01): GameManager con estados y cambio de escena` | Código | Pendiente |
| HU01 | `feat(HU01): MenuView con Jugar, Récords, Opciones, Créditos y Salir` | Código | Pendiente |
| HU01 | `feat(HU01): escena MainMenu con su canvas y botones` | Editor | Pendiente |
| HU01 | `feat(HU01): SaveSystem para sensibilidad, FOV y volúmenes` | Código | Pendiente |
| HU02 | `feat(HU02): acciones del Input System para teclado y ratón` | Datos | Pendiente |
| HU02 | `feat(HU02): PlayerController con andar, mirar y saltar` | Código | Pendiente |
| HU02 | `feat(HU02): correr con estamina y agacharse` | Código | Pendiente |
| HU02 | `feat(HU02): plaza en bloques grises y prefab del jugador` | Editor | Pendiente |
| HU03 | `feat(HU03): WeaponData y clase abstracta Weapon` | Código | Pendiente |
| HU03 | `feat(HU03): HitscanWeapon con disparo y recarga` | Código | Pendiente |
| HU03 | `feat(HU03): WeaponHolder con pistola inicial y navaja` | Código | Pendiente |
| HU03 | `feat(HU03): humo y fogonazo con pool de efectos` | Código y editor | Pendiente |
| HU03 | `feat(HU03): prefab y WeaponData de la pistola y la navaja` | Datos | Pendiente |
| HU04 | `feat(HU04): IDamageable y PlayerHealth con regeneración` | Código | Pendiente |
| HU04 | `feat(HU04): borde rojo e indicador de dirección del daño` | Código | Pendiente |
| HU04 | `feat(HU04): la muerte del jugador lleva al estado Defeat` | Código | Pendiente |
| HU18 | `feat(HU18): pausa con Esc y menú de pausa` | Código y editor | Pendiente |

### Enemigos y oleadas (14–20 dic)

| HU | Commit | Tipo | Estado |
|---|---|---|---|
| HU06 | `feat(HU06): Enemy, EnemyData e interfaz IEnemyBrain` | Código | Pendiente |
| HU06 | `feat(HU06): FsmBrain con los estados del fusilero` | Código | Pendiente |
| HU06 | `feat(HU06): Barricade con tablones que se arrancan` | Código | Pendiente |
| HU06 | `feat(HU06): prefab del fusilero con animaciones de Mixamo` | Editor | Pendiente |
| HU06 | `feat(HU06): NavMesh de la plaza y obstáculos en las barricadas` | Editor | Pendiente |
| HU07 | `feat(HU07): PlayerInteractor con mantener E` | Código | Pendiente |
| HU07 | `feat(HU07): reparar tablones con límite de puntos por oleada` | Código | Pendiente |
| HU05 | `feat(HU05): GameEvents con eventos de oleada, baja y puntos` | Código | Pendiente |
| HU05 | `feat(HU05): IPoolable, pools y SpawnManager` | Código | Pendiente |
| HU05 | `feat(HU05): WaveManager con WaveData, pausa y tecla F` | Código | Pendiente |
| HU05 | `feat(HU05): las 10 WaveData del GDD` | Datos | Pendiente |
| HU05 | `feat(HU05): puntos de aparición, campana y tambores` | Editor | Pendiente |
| HU08 | `feat(HU08): ScoreManager con la tabla de puntos` | Código | Pendiente |
| HU08 | `feat(HU08): HUDView con oleada, puntos y munición` | Código y editor | Pendiente |

### Zapador con ML-Agents (18 dic–2 ene)

| HU | Commit | Tipo | Estado |
|---|---|---|---|
| HU13 | `chore(HU13): paquete ML-Agents y entorno de Python` | Editor | Pendiente |
| HU13 | `feat(HU13): escena SapperTraining con coberturas aleatorias` | Editor | Pendiente |
| HU13 | `feat(HU13): jugador falso que barre la vista y dispara` | Código | Pendiente |
| HU13 | `feat(HU13): SapperAgentBrain con observaciones, acciones y recompensas` | Código | Pendiente |
| HU13 | `feat(HU13): sapper.yaml con PPO y currículo` | Datos | Pendiente |
| HU13 | `feat(HU13): modelo entrenado del zapador (.onnx)` | Datos | Pendiente |
| HU13 | `feat(HU13): zapador en el juego con carga y respaldo FsmBrain` | Código | Pendiente |

### Herrería, taberna y cañón (21–27 dic)

| HU | Commit | Tipo | Estado |
|---|---|---|---|
| HU09 | `feat(HU09): ForgeShop con catálogo según la oleada` | Código | Pendiente |
| HU09 | `feat(HU09): panel de compra de armas y munición` | Código y editor | Pendiente |
| HU09 | `feat(HU09): ShotgunWeapon para el trabuco` | Código | Pendiente |
| HU09 | `feat(HU09): datos y prefabs de las cinco armas nuevas` | Datos | Pendiente |
| HU09 | `feat(HU09): herrero animado y aviso de arma nueva` | Código y editor | Pendiente |
| HU10 | `feat(HU10): WeaponStats y mejoras como decoradores` | Código | Pendiente |
| HU10 | `feat(HU10): UpgradeData de los dos niveles y grabado dorado` | Datos | Pendiente |
| HU11 | `feat(HU11): PerkData y PerkEffect de las cuatro bebidas` | Código | Pendiente |
| HU11 | `feat(HU11): taberna, iconos en el HUD y tabernera animada` | Código y editor | Pendiente |
| HU12 | `feat(HU12): CannonStation con cámara propia y giro limitado` | Código | Pendiente |
| HU12 | `feat(HU12): metralla en cono y recarga por oleadas` | Código | Pendiente |
| HU12 | `feat(HU12): batería, efectos y temblor de cámara` | Editor | Pendiente |
| HU14 | `feat(HU14): tirador que dispara y cambia de posición` | Código | Pendiente |
| HU14 | `feat(HU14): granadero con granadas del pool` | Código | Pendiente |
| HU14 | `feat(HU14): coracero con empuje` | Código | Pendiente |
| HU14 | `feat(HU14): prefabs y EnemyData de los tres enemigos` | Datos | Pendiente |

### Huida, jefe y resultados (28 dic–3 ene)

| HU | Commit | Tipo | Estado |
|---|---|---|---|
| HU15 | `feat(HU15): oficial con dos fases y aura de velocidad` | Código | Pendiente |
| HU15 | `feat(HU15): escolta del oficial en la oleada 10` | Datos | Pendiente |
| HU16 | `feat(HU16): estado Escape con contador de 150 s` | Código | Pendiente |
| HU16 | `feat(HU16): portón de San Pablo y aparición continua` | Código | Pendiente |
| HU16 | `feat(HU16): ruta de huida y barricada amiga con trigger de victoria` | Editor | Pendiente |
| HU17 | `feat(HU17): ResultsView con puntuación final y estadísticas` | Código y editor | Pendiente |
| HU17 | `feat(HU17): top 5 de récords en JSON` | Código | Pendiente |
| HU17 | `feat(HU17): reinicio completo con todo devuelto a los pools` | Código | Pendiente |
| HU17 | `fix(HU17): errores encontrados en 5 reinicios seguidos` | Código | Pendiente |

### Arte, audio y pulido (2–9 ene)

| HU | Commit | Tipo | Estado |
|---|---|---|---|
| HU19 | `feat(HU19): introducción que se puede saltar` | Código | Pendiente |
| HU19 | `feat(HU19): AudioManager con campana, tambores, voces y música` | Código | Pendiente |
| HU19 | `feat(HU19): assets definitivos y Volume de URP` | Editor | Pendiente |
| HU20 | `feat(HU20): brecha del convento en la oleada 6` | Código y editor | Pendiente |
| HU20 | `feat(HU20): humo del incendio en la oleada 6` | Editor | Pendiente |
| — | `chore: ajustes de balance tras las partidas de prueba` | Datos | Pendiente |
| — | `chore: build final para Windows` | Editor | Pendiente |
| — | `docs: GDD y README actualizados para la entrega final` | Documentación | Pendiente |
