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

## Enemigos e IA

La horda usa IA clásica (NavMesh y máquinas de estados) y solo el zapador usa un modelo entrenado con ML-Agents. Si el modelo falla, el zapador pasa a usar la IA clásica y el juego sigue funcionando.

| Enemigo | Vida | Velocidad | Comportamiento | Desde | IA |
|---|---|---|---|---|---|
| Fusilero de línea | 100 | 3 m/s | Rompe la barricada más cercana y ataca a bayoneta | Oleada 1 | Máquina de estados |
| Tirador (voltigeur) | 80 | 3,5 m/s | Se para a 20–30 m, dispara (poco preciso), recarga 3 s y cambia de posición | Oleada 2 | Máquina de estados |
| Zapador | 80 | 4,5 m/s | Intenta llegar a una barricada sin ser visto y la vuela entera con una carga | Oleada 3 | ML-Agents |
| Granadero | 200 | 2,5 m/s | Lanza granadas de mecha corta a barricadas y al jugador desde 15 m | Oleada 5 | Máquina de estados |
| Coracero | 400 | 2 m/s | Muy resistente; ataca a sable y hace retroceder al jugador | Oleada 7 | Máquina de estados |
| Oficial (jefe) | 1.500 | 3 m/s | Llega con 4 coraceros, dispara con pistola, ataca a sable y acelera a los enemigos cercanos | Oleada 10 | Máquina de estados con 2 fases |

La vida de todos los enemigos sube un 8 % por oleada. Al morir hacen su animación de muerte, desaparecen a los 5 s y vuelven al pool.

### IA clásica: estados de un enemigo cuerpo a cuerpo

1. **Aparecer:** sale de un punto de aparición al final de una calle.
2. **Avanzar:** va por NavMesh hasta la barricada que tiene asignada.
3. **Romper barricada:** arranca un tablón cada 1,5 s. Si el jugador está a menos de 3 m al otro lado, le ataca a través del hueco.
4. **Perseguir:** con la barricada abierta, entra en la plaza y persigue al jugador por NavMesh.
5. **Atacar:** a menos de 2 m, ataca cada 1,2 s; si el jugador se aleja, vuelve a Perseguir.
6. **Morir:** desde cualquier estado, al llegar su vida a 0.

El tirador sustituye los pasos 3–5 por Buscar posición → Apuntar → Disparar → Recargar → Buscar posición. El oficial pasa a su segunda fase con la mitad de la vida: deja la pistola y carga a sable.

### Zapador con ML-Agents

El objetivo del agente es llegar a una barricada y colocar la carga pasando el menor tiempo posible a la vista del jugador. Solo aprende a moverse; colocar la carga y explotar es código normal.

- **Observaciones:** dirección y distancia a la barricada objetivo, su velocidad, posición del jugador respecto a él, hacia dónde mira el jugador, si está dentro de su campo de visión (ángulo + raycast) y un sensor de rayos 3D que detecta paredes, coberturas, barricadas y al jugador.
- **Acciones (discretas):** moverse (adelante, atrás, izquierda, derecha o quieto), girar (izquierda, derecha o nada) y modo (normal, agachado o correr).
- **Recompensas:** +1 al colocar la carga; −1 si muere; −0,01 por cada paso visible para el jugador; −0,0005 por paso para que no se quede quieto.
- **Entrenamiento:** en una escena aparte con una plaza simplificada, coberturas en posiciones aleatorias y un «jugador falso» que barre la vista y dispara si ve al zapador 0,75 s seguidos. Se usan unas 16 copias de la arena en paralelo con PPO.
- **Currículo:** primero sin jugador, después con un jugador lento y al final con uno rápido.
- **En el juego:** el modelo `.onnx` se carga en modo solo inferencia. Como la plaza real no es igual que la de entrenamiento, se entrena con varias distribuciones de coberturas para que generalice.

## Oleadas y huida

La partida tiene 10 oleadas de 8 a 36 enemigos, cada una con alguna novedad, y después una huida de 150 s. Las oleadas se definen como datos (un ScriptableObject por oleada), así que equilibrarlas no exige tocar código.

| Oleada | Fusileros | Tiradores | Zapadores | Granaderos | Coraceros | Total | Novedad |
|---|---|---|---|---|---|---|---|
| 1 | 8 | 0 | 0 | 0 | 0 | 8 | Introducción; la herrería vende carabina y fusil |
| 2 | 10 | 2 | 0 | 0 | 0 | 12 | Aparecen los tiradores |
| 3 | 12 | 3 | 1 | 0 | 0 | 16 | Primer zapador; cañón listo; llega el trabuco |
| 4 | 14 | 4 | 2 | 0 | 0 | 20 | — |
| 5 | 13 | 4 | 2 | 3 | 0 | 22 | Granaderos; cañón listo; llega el rifle Baker |
| 6 | 15 | 5 | 3 | 3 | 0 | 26 | Humo de un incendio que reduce la visibilidad |
| 7 | 14 | 5 | 3 | 4 | 2 | 28 | Coraceros; cañón listo; llega el Girardoni |
| 8 | 16 | 6 | 4 | 4 | 2 | 32 | — |
| 9 | 17 | 6 | 5 | 5 | 3 | 36 | Cañón listo |
| 10 | 12 | 4 | 3 | 3 | 4 | 26 + oficial | Jefe: el oficial con su escolta de coraceros |

### Ritmo de una oleada

- La campana de la iglesia del Portillo marca el inicio, y los tambores franceses suenan por la calle por la que llegan los primeros.
- Como mucho hay 24 enemigos vivos a la vez. Aparece uno cada 1,5 s en la oleada 1 y cada 0,8 s en la 10.
- Entre oleadas hay 20 s de pausa para comprar y reparar; con F se empieza antes.

### Fase de huida

1. Al caer el último enemigo de la oleada 10, una explosión abre el portón de San Pablo y un soldado grita «¡Retirada a la segunda línea!».
2. Empieza el contador de 150 s. La herrería y la taberna dejan de estar disponibles.
3. El jugador recorre unos 200 m en tres tramos: una calleja con barricadas ardiendo, el patio interior de una casa y la calle final.
4. Los enemigos aparecen sin parar por delante y por detrás (uno cada 2 s, como mucho 12 vivos). El cañón no se puede usar.
5. En la calle final, soldados españoles tras la barricada amiga cubren con fuego. Al cruzar la barricada se gana la partida.

## Mapa

Toda la defensa ocurre en una sola zona, la Plaza del Portillo, de unos 60 × 45 m. La única zona nueva es la ruta de huida, que se abre al final.

| Elemento | Dónde | Para qué sirve |
|---|---|---|
| Puerta del Portillo | Lado oeste | Entrada principal de enemigos; da a la batería |
| Batería con el cañón | Junto a la puerta, sobre un terraplén de sacos | Cañón de Agustina, apuntando a la calle de entrada |
| Iglesia del Portillo | Lado norte | Referencia visual; su campana marca las oleadas |
| Herrería | Lado sur, bajo un porche | Armas, munición y mejoras |
| Taberna | Lado este | Bebidas |
| 6 ventanas y portones tapiados | Repartidos por las fachadas | Barricadas que los enemigos rompen y el jugador repara |
| Carros, sacos y escombros | Centro de la plaza | Coberturas y obstáculos para moverse |
| Portón de San Pablo | Esquina noreste | Cerrado hasta el final; da a la ruta de huida |

### Puntos de aparición de enemigos

- Calle de entrada por la puerta del Portillo (la principal).
- Calleja del oeste y calleja del sur.
- Brecha del convento: se abre en la oleada 6 tras una explosión y añade una entrada nueva por el este.

**Ruta de huida.** Unos 200 m desde el portón de San Pablo hasta la barricada amiga: calleja con barricadas en llamas, patio interior de una casa y calle final con soldados españoles. Es lineal, para que el jugador no se pierda con el contador en marcha.

La NavMesh se hornea para la plaza y para la ruta de huida por separado. Las barricadas llevan obstáculos de NavMesh (`NavMeshObstacle`) que se desactivan cuando se rompen.

## Interfaz y menús

La interfaz es mínima para no romper la inmersión: un menú principal sobre la plaza en llamas, un HUD discreto y una pantalla de resultados.

| Pantalla | Contenido |
|---|---|
| Menú principal | Jugar, Récords, Opciones, Créditos y Salir. De fondo, la plaza con humo y una cámara lenta. |
| Introducción | Fecha y lugar («Zaragoza, 2 de julio de 1808») y dos frases de contexto. Se puede saltar. |
| Opciones | Sensibilidad del ratón, campo de visión, volumen general, de música y de efectos. Se guardan entre partidas. |
| Récords | Las 5 mejores puntuaciones con fecha, oleada y si se ganó. |
| Pausa | Reanudar, Opciones y Abandonar (vuelve al menú). |
| Resultados | Victoria o derrota y su motivo, puntuación final, estadísticas, aviso de nuevo récord, Jugar de nuevo y Menú. |

### HUD durante la partida

- Abajo a la izquierda: número de oleada en grande y, durante la pausa, la cuenta atrás.
- Abajo a la derecha: puntos, tiros cargados y munición de reserva.
- Iconos de las bebidas compradas y estado del cañón (listo o en recarga).
- Centro: punto de mira, marcador de impacto y texto de interacción («Mantén E — Trabuco — 1.250»).
- Indicador de la dirección del daño recibido y borde rojo según la vida.
- En la huida: contador de 150 s y el objetivo («Llega a la barricada amiga»).
- Avisos breves: «Nuevo en la herrería», «Zapador en la barricada este».

La interfaz se hace con uGUI y una tipografía de estilo imprenta del siglo XIX.

## Arte, audio y render (URP)

El aspecto es semirrealista: una tarde de verano con sol bajo, polvo y humo de pólvora, hecho en URP con assets de la Asset Store y animaciones de Mixamo.

### Arte

- **Escenario:** packs de pueblo mediterráneo o español compatibles con URP (piedra, ladrillo, teja, madera). La iglesia y la puerta del Portillo se montan con piezas modulares.
- **Personajes:** soldados con uniforme napoleónico, a ser posible. Si no hay assets buenos, se usan soldados genéricos con los materiales recoloreados (casaca azul francesa, correaje blanco). El herrero, la tabernera y los soldados españoles salen de packs de aldeanos.
- **Animaciones:** Mixamo (andar, correr, bayoneta, disparo, lanzar granada, morir, martillear, servir).
- **Armas:** modelos de armas de chispa de la Asset Store o de Sketchfab con licencia que permita su uso.
- **Comprobación:** todo asset debe ser compatible con URP; los que salgan rosas se convierten con el Render Pipeline Converter o pasando su material a URP/Lit.

### Render en URP

- Un Volume global con tonemapping ACES, ajuste de color cálido, bloom para los fogonazos, viñeta y grano suave.
- Niebla de URP y partículas de humo que se quedan flotando tras cada disparo.
- Una sola luz direccional (el sol) con iluminación horneada en la plaza. Los fogonazos son partículas con bloom y una luz puntual muy breve, sin abusar de luces dinámicas.
- Decals de impacto en paredes y fuego en las barricadas de la huida.
- Objetivo: 60 fps en un portátil de gama media con 24 enemigos en pantalla.

### Audio

- La campana de la iglesia marca cada oleada; los tambores franceses anuncian por dónde llegan (audio 3D).
- Armas de chispa: chasquido del pedernal y estampido, con eco en la plaza.
- Voces: «¡Vive l'Empereur!» de los franceses y gritos de vecinos y soldados españoles.
- Música tensa durante las oleadas, más tranquila en las pausas y épica en la huida.
- Efectos de freesound.org y música libre de derechos.

## Arquitectura técnica y patrones

El código se organiza en cinco módulos que se comunican mediante un bus de eventos, y todos los valores de juego viven en ScriptableObjects. Los diagramas UML están en [`docs/uml/`](uml/) (un `.drawio` editable y su PNG por diagrama).

| Módulo | Clases principales |
|---|---|
| Núcleo | `GameManager` (Singleton + State), `GameEvents` (Observer), `ScoreManager`, `SaveSystem`, `WaveManager`, `SpawnManager` (Factory + Object Pool), `AudioManager` (Singleton) |
| Jugador | `PlayerController`, `PlayerHealth` (`IDamageable`), `PlayerInteractor`, `WeaponHolder` |
| Armas y mundo | `Weapon` (abstracta) con `HitscanWeapon`, `ShotgunWeapon` y `MeleeWeapon`; `WeaponStats` con las mejoras como Decorator; `IInteractable` (herrería, taberna, barricada, cañón, portón de huida); `PerkEffect` (Strategy, una por bebida) |
| Enemigos | `Enemy` (`IDamageable`, `IPoolable`) con un `IEnemyBrain` (Strategy): `FsmBrain` (State + NavMesh) o `SapperAgentBrain` (ML-Agents, solo el zapador) |
| Interfaz | `HUDView`, `MenuView`, `ResultsView`. Solo escuchan `GameEvents`; el código de juego no conoce la UI |

### Diagramas

**Núcleo e interfaz** · [nucleo.drawio](uml/nucleo.drawio)

![Clases del núcleo](uml/nucleo.png)

**Jugador, armas y mundo** · [jugador_armas_mundo.drawio](uml/jugador_armas_mundo.drawio)

![Clases de jugador, armas y mundo](uml/jugador_armas_mundo.png)

**Enemigos e IA** · [enemigos_ia.drawio](uml/enemigos_ia.drawio)

![Clases de enemigos e IA](uml/enemigos_ia.png)

**Estados del GameManager** · [estados_gamemanager.drawio](uml/estados_gamemanager.drawio)

![Estados del GameManager](uml/estados_gamemanager.png)

**Estados del enemigo** · [estados_enemigo.drawio](uml/estados_enemigo.drawio)

![Estados del enemigo](uml/estados_enemigo.png)

Los enemigos no saben qué cerebro llevan: el zapador usa `SapperAgentBrain` y, si el modelo falla, se le asigna `FsmBrain` sin tocar nada más.

### Patrones de diseño y justificación

| Patrón | Dónde | Por qué |
|---|---|---|
| Singleton | `GameManager` y `AudioManager` | Un único punto de acceso al estado global; solo en gestores que existen una vez |
| State | Fases del `GameManager` y `FsmBrain` de los enemigos | Cada fase o comportamiento es una clase con `Enter`, `Tick` y `Exit`; añadir uno no toca los demás |
| Observer | `GameEvents` | Puntuación, UI y audio reaccionan a bajas, oleadas y compras sin que el código de juego los conozca |
| Factory + Object Pool | `SpawnManager` y pools de proyectiles, granadas y efectos | Cumple el requisito de crear y destruir en cada partida sin picos de rendimiento; al reiniciar, todo vuelve al pool |
| Strategy | `IEnemyBrain` (`FsmBrain` o `SapperAgentBrain`) y `PerkEffect` | Permite cambiar el cerebro del zapador y que cada bebida aplique su efecto sin cadenas de condicionales |
| Decorator | `WeaponStats` y las mejoras de la herrería | Las mejoras se apilan sobre las estadísticas base del arma sin modificar su clase |

#### Detalle de cada decisión

- **Singleton.** `GameManager` sobrevive al cambio de escena entre `MainMenu` y `Game` y guarda la fase actual; `AudioManager` mantiene la música sonando entre escenas. Se limita a estos dos gestores para no convertir todo en estado global: el resto de componentes se enlazan por referencias del Inspector o por eventos.
- **State.** Las ocho fases de la partida (`MainMenuState`, `IntroState`, `WaveActiveState`, `IntermissionState`, `EscapeState`, `VictoryState`, `DefeatState` y `ResultsState`) heredan de `GameState`. El enemigo hace lo mismo con `EnemyState` dentro de `FsmBrain`. Así cada estado tiene su lógica en un sitio y las transiciones son explícitas, como en los diagramas de estados; un `switch` gigante en `Update` crecería con cada enemigo nuevo.
- **Observer.** `GameEvents` es una clase estática con eventos de C#. Quien produce algo (una baja, una oleada nueva, un cambio de munición) lanza el evento, y `ScoreManager`, `AudioManager` y las vistas se suscriben en `OnEnable` y se dan de baja en `OnDisable`. Esto cumple la regla de que el código de juego no conoce la UI y permite probar la lógica sin interfaz.
- **Factory + Object Pool.** `SpawnManager` es el único sitio que crea enemigos: recibe un `EnemyData` y devuelve un `Enemy` listo, sacado de su `ObjectPool<Enemy>`. Proyectiles, granadas, humo y fogonazos usan pools del mismo tipo. Todo objeto reciclable implementa `IPoolable` para reiniciarse al salir y al volver. Con hasta 24 enemigos vivos y humo en cada disparo, instanciar y destruir provocaría picos del recolector de basura; además, el reinicio de partida se reduce a devolver todo a los pools.
- **Strategy.** `Enemy` delega su comportamiento en un `IEnemyBrain`. El zapador lleva `SapperAgentBrain` (que hereda de `Agent` de ML-Agents) y, si el modelo `.onnx` no está o falla, se le pone un `FsmBrain` sin cambiar `Enemy`. Las bebidas siguen la misma idea: cada `PerkData` apunta a un `PerkEffect` que aplica su efecto, y la taberna solo llama a `Apply`.
- **Decorator.** `WeaponStats` es la abstracción de daño, recarga y tiros por carga. `BaseWeaponStats` lee los valores del `WeaponData` y cada mejora comprada envuelve las estadísticas actuales en un `UpgradeStats` con su `UpgradeData`. Las dos mejoras se apilan en orden y, al sustituir el arma, se descartan junto con ella.

### Interfaces y datos

- **Interfaces:** `IDamageable` (jugador, enemigos, barricadas), `IInteractable` (herrería, taberna, barricada, cañón, portón), `IEnemyBrain`, `IPoolable`.
- **ScriptableObjects:** `WeaponData`, `EnemyData`, `WaveData`, `PerkData` y `UpgradeData`.
- **Escenas:** `MainMenu`, `Game` (plaza y ruta de huida) y `SapperTraining` (solo para entrenar).

## Historias de usuario

Veinte historias cubren el juego: once imprescindibles para cumplir el enunciado, siete importantes que lo hacen completo y dos deseables de ambientación. Todas siguen el formato «Como jugador quiero… para…».

| ID | Como jugador quiero… | Para… | Criterios de aceptación | Prioridad |
|---|---|---|---|---|
| HU01 | un menú principal con Jugar, Récords, Opciones y Salir | empezar o ajustar el juego | Cada botón abre su pantalla; las opciones se guardan entre sesiones | Imprescindible |
| HU02 | moverme en primera persona (andar, correr, agacharme, saltar) | desplazarme por la plaza y esquivar | Velocidades y estamina de la sección Jugador; no atraviesa paredes ni barricadas | Imprescindible |
| HU03 | disparar y recargar armas de chispa | defender la plaza | Cada arma usa sus valores de la tabla; sin munición no dispara; cada disparo deja humo | Imprescindible |
| HU04 | recibir daño, regenerarme y poder morir | sentir el peligro | Regenera tras 5 s sin daño; con vida 0 aparece la pantalla de derrota | Imprescindible |
| HU05 | enfrentarme a oleadas cada vez más duras | tener un reto creciente | Composición según la tabla de oleadas; campana al inicio; pausa de 20 s; F la adelanta | Imprescindible |
| HU06 | que los enemigos rompan barricadas y me persigan | tener que reaccionar en varios frentes | Siguen los estados de la IA clásica; un tablón cada 1,5 s; persiguen por NavMesh | Imprescindible |
| HU07 | reparar barricadas | frenar a los enemigos y ganar puntos | Mantener E repone un tablón y da 10 puntos, como mucho 100 por oleada | Imprescindible |
| HU08 | ganar puntos y verlos en pantalla | saber cuánto puedo gastar | Puntos según su tabla; el HUD se actualiza al momento | Imprescindible |
| HU09 | comprar armas y munición en la herrería | descubrir armas mejores | Catálogo según la oleada; no deja comprar sin puntos; aviso al llegar un arma nueva | Imprescindible |
| HU10 | mejorar mis armas en la herrería | que sigan sirviendo en oleadas altas | Dos niveles en orden; el efecto se aplica; el arma muestra el grabado | Importante |
| HU11 | comprar bebidas en la taberna | conseguir ventajas para toda la partida | Cuatro bebidas con su efecto; icono en el HUD; el remedio se gasta al usarse | Importante |
| HU12 | disparar el cañón de Agustina | salvar una situación desesperada | Listo en las oleadas 3, 5, 7 y 9; cono de 30 m y 25°; cámara propia del cañón | Importante |
| HU13 | un zapador que intente volar barricadas sin que le vea | tener que vigilar toda la plaza | El modelo coloca la carga en más de la mitad de intentos contra el jugador falso y evita su vista; si falla, usa la IA clásica | Importante |
| HU14 | tiradores, granaderos y coraceros | que cada oleada pida una táctica distinta | Comportamientos de la tabla de enemigos; aparecen en su oleada | Importante |
| HU15 | un jefe en la oleada 10 | tener un clímax antes de la huida | El oficial tiene 1.500 de vida, dos fases y escolta; da 1.000 puntos | Importante |
| HU16 | huir por una zona nueva tras la oleada 10 | ganar la partida | El portón se abre; contador de 150 s; victoria al cruzar la barricada amiga; derrota si el contador llega a 0 | Imprescindible |
| HU17 | ver mi puntuación, mis récords y volver a jugar | intentar mejorar | Puntuación según la fórmula; top 5 en JSON; al reiniciar todo vuelve al estado inicial y no quedan enemigos ni efectos | Imprescindible |
| HU18 | pausar la partida | atender algo sin perder | Esc detiene el juego; Reanudar, Opciones y Abandonar funcionan | Importante |
| HU19 | una ambientación con introducción, campanas, tambores y voces | sentirme en el Sitio de 1808 | Introducción que se puede saltar; sonidos de la sección de audio | Deseable |
| HU20 | cambios en el mapa (brecha del convento, humo del incendio) | que la plaza no se haga monótona | La brecha se abre en la oleada 6 con una explosión; el humo reduce la visibilidad en esa oleada | Deseable |

Cada historia se divide en varios commits pequeños, recogidos en [TAREAS.md](TAREAS.md).

## Requisitos y restricciones

El diseño cumple los 4 requisitos obligatorios del videojuego y 2 de los 3 deseables; el multijugador local se descarta a propósito.

### Trazabilidad con el enunciado

| Requisito del enunciado | Cómo se cumple | Historias |
|---|---|---|
| 1. Menú principal | Menú con Jugar, Récords, Opciones, Créditos y Salir | HU01 |
| 2. Bucle cerrado (jugar, victoria, derrota, volver a jugar) | Oleadas → huida → victoria; muerte o tiempo → derrota; Jugar de nuevo reinicia todo | HU04, HU16, HU17 |
| 3. Sistema de puntuaciones | Puntos para gastar, puntuación final y top 5 guardado | HU08, HU17 |
| 4. Oponentes con IA programada | Máquinas de estados con NavMesh y zapador entrenado con ML-Agents | HU06, HU13, HU14, HU15 |
| 5. (Deseable) Componentes creados y destruidos en cada partida | Enemigos, proyectiles, granadas, humo y efectos que salen del pool y vuelven a él; barricadas que se rompen y se reparan | HU05, HU07, HU17 |
| 6. (Deseable) Personajes con animaciones | Soldados, herrero, tabernera y soldados españoles animados con Mixamo | HU06, HU09, HU11 |
| 7. (Deseable) Multijugador local | No se incluye: el juego está pensado para un jugador | — |

**Requisitos del proyecto:** trabajo en pareja; repositorio de GitHub con la documentación y el código; diagrama UML con la arquitectura y los patrones justificados; esta descripción del objetivo, las mecánicas y las condiciones de victoria y derrota.

### Requisitos funcionales

Son las historias de usuario HU01–HU20 con sus criterios de aceptación (sección anterior). Las once imprescindibles cubren los requisitos obligatorios del enunciado.

### Requisitos no funcionales

- 60 fps en un portátil de gama media con 24 enemigos en pantalla.
- Partida completa de 20–25 minutos.
- Sin errores ni objetos sobrantes tras 5 reinicios seguidos; el uso de memoria no crece entre partidas.
- Valores de armas, enemigos, oleadas y bebidas en ScriptableObjects, editables sin tocar código.
- El zapador debe funcionar también sin el modelo entrenado.

### Restricciones

- Entrega del juego compilado el 10 de enero de 2027; dos personas.
- Unity 6000.6.8f1 con URP en los dos ordenadores; la versión de ML-Agents se fija al principio y no se cambia.
- Assets gratuitos o baratos y con licencia que permita su uso.
- El entrenamiento se hace en los ordenadores propios, así que debe caber en unas horas.
- Repositorio con `.gitignore` de Unity y Git LFS para modelos, texturas y audio.

## Plan de trabajo

El juego se construye en seis fases de una semana aproximadamente, con el entrenamiento del zapador en paralelo para que no bloquee nada. La entrega es el 10 de enero de 2027.

```mermaid
gantt
    dateFormat YYYY-MM-DD
    axisFormat %d %b
    section Desarrollo
    Base jugable                  :2026-12-05, 2026-12-13
    Enemigos y oleadas            :2026-12-14, 2026-12-20
    Zapador con ML-Agents         :2026-12-18, 2027-01-02
    Herrería, taberna y cañón     :2026-12-21, 2026-12-27
    Huida, jefe y resultados      :2026-12-28, 2027-01-03
    Arte, audio y pulido          :2027-01-02, 2027-01-09
    Entrega                       :milestone, 2027-01-10, 0d
```

Las fiestas de Navidad caen en mitad del plan; conviene que la base jugable y los enemigos estén terminados antes del 21 de diciembre.

| Fase | Tareas | Historias |
|---|---|---|
| Base jugable | Proyecto URP en Unity 6000.6.8f1 y repositorio con Git LFS; plaza en bloques grises; PlayerController, PlayerHealth y pistola; GameManager con sus estados; menú principal, opciones y pausa | HU01–HU04, HU18 |
| Enemigos y oleadas | Enemy con FsmBrain y NavMesh; barricadas que se rompen y se reparan; WaveManager con WaveData; SpawnManager y pools; ScoreManager y HUD | HU05–HU08 |
| Zapador con ML-Agents | Escena SapperTraining con jugador falso; observaciones, acciones y recompensas; entrenamiento por currículo; exportar el `.onnx` e integrarlo con FsmBrain como respaldo | HU13 |
| Herrería, taberna y cañón | Resto de armas; WeaponStats y mejoras; bebidas; cañón de Agustina; tiradores y granaderos | HU09–HU12, HU14 |
| Huida, jefe y resultados | Coraceros y oficial; portón y ruta de huida con contador; pantalla de resultados; SaveSystem y récords; reinicio completo | HU14–HU17 |
| Arte, audio y pulido | Assets definitivos y Volume de URP; humo, sonido e introducción; brecha del convento; balance; prueba de 5 reinicios seguidos; build final | HU19, HU20 |
| Entrega | Juego compilado y documentación en GitHub | — |

Los commits de cada fase, con su tipo y estado, están en [TAREAS.md](TAREAS.md).

### Decisiones pendientes

Quedan cinco decisiones por cerrar; ninguna cambia el diseño, pero conviene resolverlas la primera semana.

- Versión exacta de ML-Agents, la misma en los dos ordenadores y compatible con Unity 6000.6.8f1.
- Assets de soldados con uniforme de época: buscar opciones o asumir soldados genéricos recoloreados.
- Reparto de trabajo entre los dos (por ejemplo, uno jugador, armas y tiendas; otro enemigos, IA y ML-Agents).
- Confirmar con el profesor el cambio de proyecto, si ya se entregó la primera parte con otra idea.
- Valores de balance definitivos, tras las primeras partidas de prueba.
