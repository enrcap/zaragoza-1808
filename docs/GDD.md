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

## Jugador y controles

El jugador tiene 100 de vida, regenera tras 5 s sin recibir daño y lleva como máximo dos armas de fuego más la navaja.

- **Vida:** 100 (150 con la bebida de chocolate). Se regenera a 20 por segundo tras 5 s sin daño. El daño se muestra con un borde rojo en pantalla, sin barra.
- **Movimiento:** andar a 4 m/s, correr a 6,5 m/s durante 5 s de estamina, agacharse y un salto bajo para saltar sacos y escombros.
- **Interacción:** mantener E delante de algo interactivo (comprar, reparar una barricada, beber, usar el cañón). Un texto indica la acción y el precio.
- **Inventario:** dos huecos de arma de fuego y la navaja fija. Comprar un arma con los huecos llenos sustituye la que se lleva en la mano.

| Acción | Teclado y ratón |
|---|---|
| Moverse | WASD |
| Mirar | Ratón |
| Disparar | Clic izquierdo |
| Apuntar por el cañón | Clic derecho |
| Recargar | R |
| Cambiar de arma | 1 / 2 o rueda |
| Navajazo / bayoneta | V |
| Correr | Shift |
| Agacharse | Ctrl |
| Saltar | Espacio |
| Interactuar | E (mantener) |
| Empezar ya la siguiente oleada | F (durante la pausa) |
| Pausa | Esc |

Los controles se definen con el Input System de Unity, con un único esquema de teclado y ratón; no habrá soporte para mando.

## Armas y herrería

La herrería es la única tienda de armas: vende armas y munición y las mejora en dos niveles, y su catálogo crece al superar ciertas oleadas. Las armas son de chispa y de época, con cadencia y recarga ajustadas para que el juego sea ágil.

| Arma | Tiros por carga | Daño por tiro | Recarga | Munición de reserva | Precio | Disponible desde |
|---|---|---|---|---|---|---|
| Pistola de chispa de dos cañones | 2 | 50 | 1,5 s | 16 | Inicial | — |
| Navaja (tecla V) | — | 60 | — | — | Siempre | — |
| Carabina de caballería | 1 | 110 | 1,6 s | 20 | 750 | Oleada 1 |
| Fusil de infantería con bayoneta | 1 | 150 (bayoneta: 100) | 2,2 s | 20 | 1.000 | Oleada 1 |
| Trabuco | 1 | 8 perdigones × 30 | 2,0 s | 12 | 1.250 | Oleada 3 |
| Rifle Baker | 1 | 300, atraviesa 2 enemigos | 2,8 s | 15 | 2.000 | Oleada 5 |
| Fusil de aire Girardoni | 20 | 80 | 4,0 s | 60 | 4.000 | Oleada 7 |

La munición de cualquier arma cuesta la mitad de su precio. Cada disparo deja una nube de humo de pólvora que tarda unos segundos en disiparse, así que disparar mucho desde el mismo sitio reduce la visibilidad.

### Mejoras (por arma, en orden)

| Nivel | Nombre | Efecto | Precio |
|---|---|---|---|
| 1 | Piedra de chispa fina | +25 % de daño y −20 % de tiempo de recarga | 1.500 |
| 2 | Cañón de doble carga | Duplica los tiros por carga y +15 % de daño | 3.000 |

Un arma mejorada se distingue por un grabado dorado. Las mejoras se pierden si el arma se sustituye.

### Cómo funciona la herrería

- El herrero es un personaje animado que trabaja en el yunque. Al mantener E se abre un panel con armas, munición y mejoras.
- El panel no pausa el juego: se puede comprar durante una oleada, con el riesgo que eso supone.
- Cuando entra un arma nueva en el catálogo, el herrero lo grita y aparece un aviso en el HUD («Nuevo en la herrería: Trabuco»).

## Taberna y cañón de Agustina

La taberna vende cuatro bebidas con ventajas que duran toda la partida, y el cañón es un arma fija de un solo disparo que limpia la calle principal.

### Bebidas de la taberna

| Bebida | Efecto | Precio |
|---|---|---|
| Chocolate a la taza | Vida máxima de 100 a 150 | 2.500 |
| Vino de Cariñena | Recarga un 50 % más rápida | 2.000 |
| Aguardiente | Corre un 30 % más rápido y la estamina dura el doble | 2.000 |
| Remedio de la botica | Al caer, te levantas una vez con media vida; después se gasta y se puede volver a comprar | 1.500 |

La tabernera es un personaje animado. Cada bebida comprada se muestra como icono en el HUD y tiene su sonido y animación de beber.

### Cañón de Agustina

- Está en la batería, junto a la puerta del Portillo, apuntando a la calle por la que entran más enemigos.
- Se activa a partir de la oleada 3. Tiene un disparo y se recarga solo cada 2 oleadas completadas.
- Al usarlo (mantener E), la cámara pasa a la vista del cañón. El jugador gira la pieza ±30° con el ratón y dispara con clic.
- El disparo es de metralla: elimina a todos los enemigos normales en un cono de 30 m y 25°, y hace 800 de daño al oficial.
- Efectos: fogonazo, nube de humo enorme, temblor de cámara y sonido grave. Mientras se usa el cañón, el jugador queda expuesto por los lados.

## Puntos y puntuación

Hay dos contadores: los puntos, que se ganan y se gastan durante la partida, y la puntuación final, que nunca baja y decide el récord.

### Cómo se ganan puntos

| Acción | Puntos |
|---|---|
| Impacto a un enemigo | +10 |
| Baja con arma de fuego | +60 |
| Baja de un disparo a la cabeza | +60 y +50 de bonus |
| Baja con navaja o bayoneta | +130 |
| Zapador abatido antes de llegar a la barricada | +150 |
| Tablón de barricada repuesto | +10 (máximo 100 por oleada) |
| Oleada superada | +100 × número de oleada |
| Oficial abatido | +1.000 |

**En qué se gastan:** armas, munición y mejoras en la herrería, y bebidas en la taberna. El cañón no cuesta puntos.

### Puntuación final

- Suma de todos los puntos ganados en la partida, aunque se hayan gastado.
- +5.000 si se gana la partida.
- +20 por cada segundo que sobre del contador de huida.
- Se muestra junto a las estadísticas: oleada alcanzada, bajas, disparos a la cabeza, precisión y tiempo total.

**Récords.** Se guardan las 5 mejores puntuaciones en un archivo JSON local, con fecha, oleada alcanzada y si se ganó. Se consultan desde el menú principal.

Todos los valores de esta sección y de las armas son un punto de partida y se ajustarán probando el juego.
