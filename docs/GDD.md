# ZARAGOZA 1808 — Documento de diseño

## Visión general

ZARAGOZA 1808 es un shooter en primera persona de supervivencia por oleadas, ambientado en el primer Sitio de Zaragoza. El jugador aguanta 10 oleadas de tropas francesas en la Plaza del Portillo y, tras la última, se abre una ruta de huida que debe recorrer bajo fuego para ganar.

La referencia de juego es el modo Zombies de Call of Duty: oleadas crecientes, puntos por cada impacto y baja, y una mejora progresiva del arsenal dentro de la propia partida.

| Ficha | Valor |
|---|---|
| Género | FPS de supervivencia por oleadas |
| Perspectiva | Primera persona |
| Jugadores | 1 |
| Motor | Unity 6000.6.8f1 con Universal Render Pipeline (URP) |
| IA | NavMesh + máquinas de estados; zapador entrenado con ML-Agents |
| Duración de una partida | 20–25 min (10 oleadas + huida) |
| Plataforma | PC, teclado y ratón |
| Estilo | Semirrealista, tono serio y épico |

### Pilares de diseño

- **Presión creciente.** Cada oleada trae más enemigos y tipos nuevos; el jugador nunca está del todo a salvo.
- **Descubrir cosas mejores.** Los puntos se invierten en la herrería y la taberna, y el catálogo crece con cada oleada.
- **Ambiente histórico creíble.** Humo de pólvora, campanas, tambores franceses y armas de chispa con sabor de época, sin renunciar a la diversión arcade.

## Ambientación e historia

La partida transcurre el 2 de julio de 1808, día del gran asalto francés a la puerta del Portillo durante el primer Sitio de Zaragoza. El jugador es un vecino anónimo del barrio que defiende la plaza junto a la batería.

### Contexto real en el que se apoya el juego

- El primer Sitio duró del 15 de junio al 13–14 de agosto de 1808 y terminó con la retirada francesa.
- El 2 de julio los franceses atacaron varios puntos de la ciudad a la vez, entre ellos la puerta del Portillo, defendida por una batería.
- Ese día, al caer los artilleros, Agustina Zaragoza (Agustina de Aragón) disparó un cañón contra los franceses que entraban. Esa escena inspira el cañón del juego.
- Junto a la plaza está la iglesia de Nuestra Señora del Portillo, que sirve de referencia visual del mapa.

### Licencias del juego

- Las oleadas, la herrería, la taberna y las mejoras son mecánicas, no hechos históricos.
- La huida final es una retirada inventada hacia la segunda línea de defensa; históricamente, el ataque del 2 de julio fue rechazado.
- Algunas armas son de otros países pero reales y de la época (rifle Baker británico, fusil de aire Girardoni austriaco).

**Narrativa mínima.** Una pantalla de introducción con texto y fecha sitúa al jugador. Durante la partida, gritos de vecinos y soldados («¡Al Portillo!», «¡Que vienen por San Pablo!») cuentan la historia sin cinemáticas.

Fuentes: Hispanopedia — Sitio de Zaragoza (1808) · Placa de la Plaza del Portillo (HMDB) · Biografías y Vidas — Agustina de Aragón.

## Estructura de partida

Una partida va del menú a 10 oleadas separadas por pausas, sigue con la huida y termina en la pantalla de resultados, desde donde se vuelve a jugar con todo reiniciado.

```mermaid
flowchart LR
    Menu[Menú principal] --> Intro[Introducción]
    Intro --> Wave[Oleada N]
    Wave --> Check{¿Era la 10?}
    Check -- no --> Pause[Pausa de 20 s<br/>comprar, reparar, beber]
    Pause -- N + 1 --> Wave
    Check -- sí --> Escape[Huida 150 s]
    Wave -- vida 0 --> Defeat[Derrota]
    Escape -- tiempo agotado o vida 0 --> Defeat
    Escape -- a salvo --> Victory[Victoria]
    Defeat --> Results[Resultados y récord]
    Victory --> Results
    Results -- Jugar de nuevo, todo se reinicia --> Intro
    Results -- Volver al menú --> Menu
```

Morir en cualquier oleada o en la huida lleva a la derrota; solo cruzar la barricada amiga da la victoria.

Estos pasos son los estados del `GameManager`: `MainMenu`, `Intro`, `WaveActive`, `Intermission`, `Escape`, `Victory`, `Defeat` y `Results`.

## Victoria y derrota

Se gana llegando vivo a la barricada amiga al final de la ruta de huida; se pierde al morir en cualquier momento o si se agota el tiempo de la huida.

| Estado | Condición | Qué ve el jugador |
|---|---|---|
| Victoria | Superar la oleada 10 (incluido el oficial) y alcanzar la barricada amiga en menos de 150 s | «Zaragoza resiste», puntuación con bonus de victoria |
| Derrota por muerte | La vida llega a 0 sin la bebida de segunda oportunidad | «Has caído en el Portillo», puntuación y oleada alcanzada |
| Derrota por tiempo | En la huida, el contador de 150 s llega a 0: la columna francesa cierra la calle | Misma pantalla de derrota, con el motivo indicado |

**Reinicio.** «Jugar de nuevo» devuelve el juego a su estado inicial: puntos a 0, solo la pistola, sin bebidas ni mejoras, barricadas completas, enemigos y efectos devueltos al pool y portón de huida cerrado. Lo único que persiste entre partidas es la tabla de récords y las opciones.
