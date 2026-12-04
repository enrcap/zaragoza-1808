# Plan de trabajo en pareja

Cómo llevamos el desarrollo a `main` entre los dos, qué hace cada uno y en qué orden. Las historias y sus commits están en [TAREAS.md](TAREAS.md); este documento solo dice quién hace cada cosa y cómo se integra.

## Reparto

La idea del GDD: uno lleva **jugador, armas, tiendas e interfaz** y el otro **enemigos, IA, oleadas y ML-Agents**. Así cada uno es dueño de sus carpetas y casi nunca tocamos los mismos archivos.

| | Enrique | Álvaro |
|---|---|---|
| Carpetas de las que es dueño | `Scripts/Player`, `Scripts/Weapons`, `Scripts/World` (salvo `Barricade`), `Scripts/UI`, `Data/Weapons`, `Data/Perks`, `Data/Upgrades` | `Scripts/Core` (salvo `ScoreManager`), `Scripts/Enemies`, `Scripts/ML`, `World/Barricade`, `Data/Enemies`, `Data/Waves`, `ml/config` |
| Escenas | `MainMenu` | `Game` (plaza y ruta de huida) y `SapperTraining` |
| Historias | HU02, HU03, HU04, HU07, HU08, HU09, HU10, HU11, HU12, HU17, HU19 | HU01, HU05, HU06, HU13, HU14, HU15, HU16, HU18, HU20 |

Archivos compartidos (avisar al otro antes de cambiarlos y hacerlo en un PR pequeño): `GameEvents`, `IDamageable`, `IPoolable`, `IInteractable`, `GameManager`, `Barricade` (Enrique añade la reparación en HU07), `docs/GDD.md`.

## Orden de trabajo por fases

Cada fase se cierra cuando todos sus PR están en `main` y el juego arranca sin errores en la consola. Dentro de una fase, los dos trabajan en paralelo.

### Fase 0 · Integrar la primera entrega

| Quién | Tarea |
|---|---|
| Enrique | Llevar la rama `claude/project-thread-291i6b` a `main` por avance rápido, para que la etiqueta `v0.1-diseno` quede en la historia de `main`: `git fetch origin && git push origin origin/claude/project-thread-291i6b:main`. Después, proteger `main` en GitHub (Settings › Branches): PR obligatorio y 1 aprobación. |
| Álvaro | Clonar el repo, instalar Git LFS (`git lfs install`), abrir el proyecto con Unity 6000.6.8f1 y comprobar que compila. Configurar UnityYAMLMerge (ver «Escenas y prefabs»). |
| Los dos | Fijar la versión de ML-Agents y apuntarla en `CLAUDE.md`. |

### Fase 1 · Base jugable

| Quién | Historias y commits |
|---|---|
| Enrique | **HU02** acciones del Input System; PlayerController con andar, mirar y saltar; correr con estamina y agacharse; plaza en bloques grises y prefab del jugador. **HU03** WeaponData y Weapon; HitscanWeapon; WeaponHolder con pistola y navaja; humo y fogonazo con pool; datos y prefab de pistola y navaja. **HU04** PlayerHealth con regeneración; borde rojo e indicador de daño; la muerte lleva a Defeat. |
| Álvaro | **HU01** GameManager con estados y cambio de escena; MenuView; escena MainMenu con su canvas; SaveSystem de opciones. **HU18** pausa con Esc y menú de pausa. Además: `ObjectPool` genérico listo para que Enrique lo use en HU03. |

Punto de encuentro: HU04 «muerte → Defeat» usa el `GameManager` de Álvaro; Enrique lo integra cuando HU01 esté en `main`.

### Fase 2 · Enemigos y oleadas

| Quién | Historias y commits |
|---|---|
| Álvaro | **HU06** Enemy, EnemyData e IEnemyBrain; FsmBrain del fusilero; Barricade con tablones; prefab del fusilero; NavMesh de la plaza. **HU05** GameEvents de oleada, baja y puntos; pools y SpawnManager; WaveManager con pausa y tecla F; las 10 WaveData; puntos de aparición, campana y tambores. |
| Enrique | **HU07** PlayerInteractor con mantener E; reparar tablones con límite por oleada. **HU08** ScoreManager con la tabla de puntos; HUDView con oleada, puntos y munición. |

Punto de encuentro: Álvaro sube primero los eventos de `GameEvents` que necesitan HU07 y HU08.

### Fase 3 · Zapador con ML-Agents (en paralelo con la fase 4)

| Quién | Historias y commits |
|---|---|
| Álvaro | **HU13** paquete ML-Agents y entorno de Python; escena SapperTraining; jugador falso; SapperAgentBrain; `sapper.yaml`; modelo `.onnx`; zapador en el juego con respaldo FsmBrain. El entrenamiento corre en su ordenador mientras avanza la fase 4. |

### Fase 4 · Herrería, taberna y cañón

| Quién | Historias y commits |
|---|---|
| Enrique | **HU09** ForgeShop con catálogo por oleada; panel de compra; ShotgunWeapon; datos y prefabs de las cinco armas; herrero y aviso de arma nueva. **HU10** WeaponStats y mejoras como decoradores; UpgradeData y grabado. **HU11** PerkData y PerkEffect de las cuatro bebidas; taberna e iconos en el HUD. **HU12** CannonStation; metralla en cono y recarga por oleadas; batería y efectos. |
| Álvaro | **HU14** tirador; granadero con granadas del pool; coracero con empuje; prefabs y EnemyData de los tres. |

### Fase 5 · Huida, jefe y resultados

| Quién | Historias y commits |
|---|---|
| Álvaro | **HU15** oficial con dos fases y aura; escolta en la oleada 10. **HU16** estado Escape con contador; portón de San Pablo y aparición continua; ruta de huida y barricada amiga. |
| Enrique | **HU17** ResultsView; top 5 de récords en JSON; reinicio completo con todo devuelto a los pools. |
| Los dos | `fix(HU17)`: 5 reinicios seguidos, cada uno revisa que sus objetos vuelven al pool. |

### Fase 6 · Arte, audio y pulido

| Quién | Historias y commits |
|---|---|
| Enrique | **HU19** introducción que se puede saltar; AudioManager con campana, tambores, voces y música; assets definitivos y Volume de URP. |
| Álvaro | **HU20** brecha del convento en la oleada 6; humo del incendio. |
| Los dos | Ajustes de balance tras partidas de prueba (cada uno en sus ScriptableObjects); build final para Windows; GDD y README actualizados. |

## Flujo de git

1. **Una rama por historia**, creada desde `main` actualizado: `git switch main && git pull && git switch -c hu03-armas`.
2. **Commits pequeños** con el formato de `CLAUDE.md`: `feat(HU03): HitscanWeapon con disparo y recarga`. Solo se hace commit si compila y está probado.
3. **Subir la rama y abrir un PR a `main`** en cuanto la historia esté terminada (o antes, como borrador). El otro lo revisa: abre la rama en Unity, prueba lo que dice el PR y aprueba.
4. **Integrar con «Rebase and merge»** para que en `main` quede cada commit tal cual. Borrar la rama después.
5. **Antes de abrir Unity cada día:** `git pull` en `main` y, en tu rama, `git rebase main` si `main` ha avanzado.

Plantilla del PR: qué historia es, qué archivos toca, pasos en el editor que haya que repetir y cómo probarlo.

## Escenas y prefabs

- Cada escena tiene un único dueño (ver «Reparto»). Si el otro necesita algo en ella, lo hace como prefab y el dueño lo coloca.
- Todo lo que se pueda va en prefabs dentro de `Prefabs/`, no suelto en la escena.
- Configurar UnityYAMLMerge para resolver conflictos de `.unity` y `.prefab`: en `.git/config` de cada uno, `merge.unityyamlmerge.driver` apuntando a `UnityYAMLMerge.exe` de la instalación de Unity, y la regla `*.unity merge=unityyamlmerge` y `*.prefab merge=unityyamlmerge` en `.gitattributes`.
- Los `.meta` siempre se suben junto a su archivo; nunca se crean ni editan a mano.
- Texturas, audio, modelos y `.onnx` van por Git LFS; comprobar con `git lfs status` antes de hacer push.

## Reuniones cortas

Al empezar cada fase, 15 minutos para repasar qué toca a cada uno y qué eventos o interfaces compartidas hacen falta. Al cerrar la fase, una partida de prueba juntos desde `main`.
