# ZARAGOZA 1808

Shooter en primera persona de supervivencia por oleadas, ambientado en el primer Sitio de Zaragoza (2 de julio de 1808). El jugador aguanta 10 oleadas de tropas francesas en la Plaza del Portillo y después escapa por una ruta de huida.

Proyecto final de Paradigmas y Técnicas de Programación (ICAI), hecho en Unity 6000.6.8f1 con URP.

![Estados del GameManager](docs/uml/estados_gamemanager.png)

## Documentación

| Documento | Contenido |
|---|---|
| [Documento de diseño (GDD)](docs/GDD.md) | Visión, ambientación, mecánicas, enemigos, oleadas, mapa, interfaz, arte y audio, arquitectura, historias de usuario, requisitos y plan de trabajo |
| [Plan de trabajo en pareja](docs/PLAN.md) | Reparto entre Enrique y Álvaro por historias, orden de fases y flujo de git hacia `main` |
| [Tareas y commits](docs/TAREAS.md) | Commits de la primera entrega y de cada historia de usuario, por fases |
| [Arquitectura y patrones](docs/GDD.md#arquitectura-técnica-y-patrones) | Módulos, patrones de diseño y su justificación |
| [CLAUDE.md](CLAUDE.md) | Instrucciones de trabajo con Claude Code |

## Diagramas UML

Cada diagrama tiene su fuente editable en draw.io y su imagen en [`docs/uml/`](docs/uml/).

| Diagrama | Fuente | Imagen |
|---|---|---|
| Clases del núcleo e interfaz | [nucleo.drawio](docs/uml/nucleo.drawio) | [nucleo.png](docs/uml/nucleo.png) |
| Clases de jugador, armas y mundo | [jugador_armas_mundo.drawio](docs/uml/jugador_armas_mundo.drawio) | [jugador_armas_mundo.png](docs/uml/jugador_armas_mundo.png) |
| Clases de enemigos e IA | [enemigos_ia.drawio](docs/uml/enemigos_ia.drawio) | [enemigos_ia.png](docs/uml/enemigos_ia.png) |
| Estados del GameManager | [estados_gamemanager.drawio](docs/uml/estados_gamemanager.drawio) | [estados_gamemanager.png](docs/uml/estados_gamemanager.png) |
| Estados del enemigo | [estados_enemigo.drawio](docs/uml/estados_enemigo.drawio) | [estados_enemigo.png](docs/uml/estados_enemigo.png) |

## Estructura del repositorio

```
Assets/_Project/    scripts, datos, prefabs, escenas, arte, audio y modelos de ML
docs/               GDD, tareas y diagramas UML
ml/config/          configuración de entrenamiento del zapador
```

## Integrantes

- Enrique Capella Magallón
- Álvaro Bilbao Pardo
