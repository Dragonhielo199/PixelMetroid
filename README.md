# 🎮 PixelMetroid

![Unity](https://img.shields.io/badge/Unity-6000.3.24f1-black?logo=unity)
![C#](https://img.shields.io/badge/Language-C%23-512BD4)
![Genre](https://img.shields.io/badge/Genre-Metroidvania-orange)
![Project](https://img.shields.io/badge/Project-DAM-blue)

## 📖 Sobre el juego

PixelMetroid es un videojuego de plataformas 2D con estética pixel art,
inspirado en el género Metroidvania y desarrollado utilizando Unity y C#.

El jugador deberá explorar el escenario, superar diferentes obstáculos,
esquivar enemigos, desbloquear habilidades y recoger todos los
coleccionables antes de agotar sus vidas o el tiempo disponible.

Este videojuego ha sido desarrollado como proyecto académico del ciclo
formativo de Desarrollo de Aplicaciones Multiplataforma (DAM).

## ✨ Características

- Movimiento y físicas en 2D.
- Estética pixel art.
- Doble salto desbloqueable.
- Plataformas móviles.
- Plataformas intermitentes.
- Plataformas derrumbables y regenerables.
- Trampolines.
- Trampas temporizadas.
- Enemigos con patrullas y detección del entorno.
- Sistema de vidas e invulnerabilidad temporal.
- Sistema de reaparición.
- Coleccionables.
- Sistema de puntuación.
- Límite de tiempo.
- Interfaz de usuario (HUD).
- Menú principal, pantalla de resultados y créditos.
- Animaciones y efectos de sonido.
- Fondos con efecto parallax.

## 🕹️ Controles

| Acción | Tecla |
|---|---|
| Movimiento hacia la izquierda | A / ← |
| Movimiento hacia la derecha | D / → |
| Saltar | Espacio |
| Doble salto | Espacio en el aire |

El doble salto debe desbloquearse previamente mediante la estatua
situada en el escenario.

## 🏆 Objetivo del juego

El objetivo principal es recoger todos los coleccionables distribuidos
por el nivel antes de quedarse sin vidas o agotar el tiempo.

La puntuación final se calcula en función de las vidas y el tiempo
restantes al completar la partida.

```
Puntuación = (Vidas restantes × 100) + Tiempo restante
```

## 🛠️ Tecnologías utilizadas

| Tecnología | Uso |
|---|---|
| Unity 6 | Motor de videojuegos |
| C# | Programación |
| Unity Input System | Gestión de controles |
| Cinemachine | Sistema de cámaras |
| Rigidbody2D | Físicas del jugador y enemigos |
| Tilemaps | Diseño del escenario |
| Animator | Animaciones |
| TextMesh Pro | Interfaz de usuario |
| URP | Renderizado |
| Git y GitHub | Control de versiones |

## 📂 Estructura del proyecto

```
PixelMetroid/
├── Assets/
│   ├── Actions/
│   ├── Palettes/
│   ├── Prefabs/
│   ├── Scenes/
│   └── Scripts/
├── Packages/
├── ProjectSettings/
├── .gitignore
└── README.md
```

## 🚀 Instalación y ejecución

### Requisitos

- Unity Hub.
- Unity 6000.3.24f1.
- Git o GitHub Desktop.

### Instalación

1. Clonar el repositorio:

   ```bash
   git clone https://github.com/Dragonhielo199/PixelMetroid.git
   ```

2. Abrir Unity Hub.
3. Añadir el proyecto desde el almacenamiento local.
4. Abrir el proyecto con la versión correspondiente de Unity.
5. Esperar a que se importen los recursos y dependencias.
6. Abrir la escena `Assets/Scenes/MenuPrincipal.unity`.
7. Pulsar Play para iniciar el videojuego.

## 🎨 Recursos gráficos

Para el desarrollo del videojuego se han utilizado los siguientes
recursos gráficos de terceros:

- [Warped Caves](https://assetstore.unity.com/packages/2d/characters/warped-caves-103250)
- [Platformer Tileset - Pixelart Grasslands](https://assetstore.unity.com/packages/2d/environments/platformer-tileset-pixelart-grasslands-248158)

Todos los recursos pertenecen a sus respectivos autores y están sujetos
a sus correspondientes licencias.

## 👨‍💻 Autor

**Alejandro Tejedor Martínez**

- Estudiante de Desarrollo de Aplicaciones Multiplataforma.
- Proyecto académico de 2.º DAM.
- Año: 2026.
- GitHub: [Dragonhielo199](https://github.com/Dragonhielo199)

---

<p align="center">
    Desarrollado con Unity y C# ❤️
</p>
