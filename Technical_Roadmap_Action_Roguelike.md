# Technical Roadmap — 3D First-Person Action Roguelike

**Documento:** Master Development Roadmap  
**Estado:** Propuesta inicial / sujeto a validación contra el proyecto real  
**Motor:** Unity (versión y pipeline gráfico por confirmar)  
**Propósito:** orientar arquitectura, planificación, implementación y validación.

---

## 1. Visión del proyecto

Videojuego 3D de acción roguelike en primera persona, con ambientación medieval fantástica. Cada run representa una campaña que se genera proceduralmente. Al morir, la campaña y la progresión temporal se reinician. El jugador avanza por un mapa de nodos/salas ramificadas, selecciona rutas y afronta encuentros, recompensas, eventos y jefes.

### Pilares de diseño

1. **Combate:** armas medievales, ataques cuerpo a cuerpo, ataques a distancia y magia.
2. **Personajes y entidades:** atributos internos, salud, recursos, estados, enemigos y jefes.
3. **Campaña procedural:** grafo lógico de salas, plantillas 3D, conexiones y encuentros.
4. **Progresión roguelike:** objetos, habilidades, mejoras, sinergias y recompensas por run.
5. **Presentación:** animación, interfaz, VFX, audio, escenarios y flujo de juego.

### Principios arquitectónicos

- Priorizar sistemas reutilizables, pero evitar construir frameworks genéricos sin una necesidad demostrada.
- Separar datos configurables de comportamiento.
- Mantener límites claros de responsabilidad entre sistemas.
- Construir contenido mediante composición y configuración cuando sea razonable, no una clase nueva por cada arma/enemigo/hechizo.
- Mantener generación procedural reproducible mediante semillas.
- Validar cada sistema con pruebas y una escena de laboratorio.
- Desarrollar por incrementos verticales jugables; no esperar a terminar todos los frameworks para integrarlos.
- No introducir dependencias externas hasta comprobar que resuelven una necesidad concreta.
- La arquitectura propuesta es una dirección, no una descripción del estado actual del repositorio. Auditar antes de modificar.

---

## 2. Herramientas y tecnologías a evaluar

La disponibilidad, compatibilidad, precio, mantenimiento y licencia de cada paquete deben verificarse contra la versión exacta de Unity y el pipeline gráfico del proyecto antes de instalarlo o comprarlo.

| Herramienta | Prioridad orientativa | Uso previsto |
|---|---|---|
| Unity Input System | Base | Entrada de teclado, ratón y gamepad |
| Unity Test Framework | Base | Pruebas Edit Mode y Play Mode |
| ProBuilder | Recomendada temprano | Bloqueo de niveles y geometría de prototipo |
| AI Navigation | Al crear enemigos | NavMesh, agentes, obstáculos y navegación |
| Mecanim / Animator | Base para animación | Estados, clips, blending y control de animaciones |
| Animation Rigging | Según necesidad | IK, apuntado y ajustes procedurales |
| Cinemachine | Según necesidad | Cámara, feedback y secuencias |
| Timeline | Más adelante | Secuencias y eventos dirigidos |
| Addressables | Cuando crezca el contenido | Carga y gestión de assets |
| Profiler / Memory Profiler | Desde prototipos | Rendimiento y memoria |
| Blender | Recurso externo | Ajustes puntuales de modelos, pivotes y assets |
| Fab / Unity Asset Store / Sketchfab | Fuentes de contenido | Modelos, escenarios, materiales y animaciones |
| Mixamo | Prototipado selectivo | Animaciones humanoides y auto-rigging |
| Animancer Pro | Evaluar más adelante | Alternativa/complemento para control de animaciones |
| Dungeon Architect / DunGen | Evaluar con prototipo | Generación y conexión de habitaciones |

**Regla:** no instalar ni comprar una herramienta solo porque aparece en este documento. Preparar un pequeño caso de prueba, comparar alternativas y comprobar compatibilidad, licencia, soporte y coste de mantenimiento.

---

## 3. EPIC 01 — Project Foundation & Development Infrastructure

**Objetivo:** preparar una base organizada, comprobable y fácil de mantener.

### FEATURE 01.1 — Estructura del proyecto
- Definir estructura de carpetas para código, escenas, prefabs, datos, arte, audio y pruebas.
- Definir convenciones de nombres y namespaces.
- Definir Assembly Definitions para separar runtime, editor y tests cuando aporte valor.
- Establecer convenciones para ScriptableObjects y assets.
- Definir qué contenido se versiona y cómo se gestionan assets grandes.

### FEATURE 01.2 — Escenas y arranque
- Mantener una escena de gameplay/prototipo.
- Mantener una escena de laboratorio para físicas y movimiento.
- Crear escenas de pruebas específicas cuando sea útil.
- Definir inicialización y ciclo de vida de sistemas globales.
- Definir carga, descarga y transición entre escenas.
- Evitar duplicación de servicios al cambiar de escena.

### FEATURE 01.3 — Herramientas de desarrollo
- Configurar herramientas de debugging.
- Visualizar colisiones, hitboxes, zonas de detección y puntos de spawn.
- Mostrar estado de entidades y datos de combate en desarrollo.
- Mostrar seed y configuración de la run.
- Crear formas rápidas de reiniciar y reproducir escenarios.

### FEATURE 01.4 — Testing
- Incorporar Unity Test Framework.
- Definir pruebas unitarias, de integración y Play Mode.
- Definir criterios de aceptación por feature.
- Preparar escenas de prueba reproducibles.
- Añadir pruebas para cálculos, transiciones de estado y generación procedural.

### FEATURE 01.5 — Pipeline de assets
- Definir escala, orientación, pivotes y formatos aceptados.
- Definir convenciones de importación de modelos, texturas, materiales, rigs y animaciones.
- Verificar colisiones y configuración de prefabs.
- Registrar procedencia y licencias de assets externos.
- Establecer criterios de calidad visual y rendimiento.

**Entregable:** proyecto organizado, escenas de prueba útiles, convenciones documentadas y un proceso verificable para incorporar contenido.

---

## 4. EPIC 02 — Player & Character Framework

**Objetivo:** convertir el controlador FPS existente en una entidad de gameplay integrada con combate y progresión.

### FEATURE 02.1 — Player Controller
- Estabilizar movimiento, salto y detección de suelo.
- Centralizar parámetros configurables.
- Evaluar sprint, agacharse y otras acciones de movimiento.
- Preparar knockback y restricciones de movimiento.
- Integrar controles con Input System.

### FEATURE 02.2 — Estado del personaje
- Definir estados y transiciones válidas.
- Separar estados de locomoción, combate, incapacitación y muerte.
- Evitar que sistemas distintos impongan estados incompatibles.
- Definir interrupciones y prioridades de acciones.

### FEATURE 02.3 — Atributos
- Definir atributos primarios según el diseño: fuerza, agilidad, destreza y otros que se justifiquen.
- Definir atributos derivados: vida máxima, maná máximo, armadura, poder físico/mágico, velocidad, crítico y resistencias.
- Definir valores base, fórmulas, límites y modificadores.
- Preparar configuraciones de arquetipo sin obligar a implementar clases rígidas.
- Mantener las estadísticas internas ocultas si el diseño no las expone al jugador.
- Probar fórmulas y acumulación de modificadores.

### FEATURE 02.4 — Salud y recursos
- Salud actual/máxima y curación.
- Maná u otros recursos, costes y regeneración.
- Muerte e invulnerabilidad temporal cuando corresponda.
- Eventos de cambios de recursos.
- Preparar recursos adicionales solo si aparecen en el diseño.

### FEATURE 02.5 — Daño y efectos de estado
- Definir datos de un evento de daño: fuente, objetivo, cantidad, tipo y contexto.
- Resolver mitigación, armadura, resistencias y críticos.
- Separar recepción de daño, salud y muerte.
- Implementar efectos como quemadura, congelación, maldición o sangrado.
- Definir duración, acumulación, inmunidades y limpieza de efectos.

### FEATURE 02.6 — Interacción
- Detección e identificación de interactuables.
- Contrato común de interacción.
- Interacción con puertas, cofres, objetos y estaciones.
- Feedback de interacción.

### FEATURE 02.7 — Inventario y equipamiento
- Definir datos de objetos y categorías.
- Recoger, almacenar, equipar y retirar objetos.
- Preparar armas, consumibles y objetos pasivos.
- Mantener separadas las reglas del inventario y la presentación UI.

**Entregable:** jugador con atributos, recursos, daño, estados e interacción probados independientemente del contenido final.

---

## 5. EPIC 03 — Combat & Action Framework

**Objetivo:** compartir infraestructura entre armas, hechizos y habilidades sin forzar todos los comportamientos a ser iguales.

### FEATURE 03.1 — Acciones de combate
- Definir estructura y ciclo de vida de una acción.
- Definir requisitos, coste, cooldown y duración.
- Definir ejecución, cancelación, interrupción y recuperación.
- Definir objetivos válidos y resolución.
- Integrar acciones con estados y animaciones.

### FEATURE 03.2 — Armas
- Definir datos comunes de armas: categoría, estadísticas, acciones y referencias visuales.
- Equipar, retirar y cambiar armas.
- Separar definición del arma de la forma de entregar el ataque.
- Preparar ataques primarios y secundarios.

### FEATURE 03.3 — Combate cuerpo a cuerpo
- Detección de objetivos y alcance.
- Hitboxes/consultas durante ventanas de ataque.
- Evitar impactos duplicados en un mismo ataque.
- Resolver daño, bloqueo, interrupción y knockback.
- Integrar animación, VFX, audio y feedback.
- Primera implementación: una espada de una mano.

### FEATURE 03.4 — Combate a distancia
- Proyectiles, trayectoria y colisiones.
- Impacto y aplicación de daño.
- Ciclo de vida y reutilización de proyectiles.
- Munición y recarga si corresponde.
- Primera implementación posterior: arco y flecha.

### FEATURE 03.5 — Habilidades y magia
- Definir datos de habilidad, costes, cooldowns, requisitos y targeting.
- Separar ejecución de habilidad y efecto producido.
- Soportar proyectiles, áreas, efectos sobre objetivos, buffs, curaciones e invocaciones.
- Integrar animación, VFX, audio y estados.
- Primera implementación: una bola de fuego.
- No implementar cada escuela como un sistema independiente si puede reutilizar la infraestructura común.

### FEATURE 03.6 — Feedback de combate
- Impactos, críticos, bloqueos y estados.
- Indicadores de daño cuando el diseño lo requiera.
- Audio, VFX y respuesta de cámara.
- Mantener feedback desacoplado de las reglas de daño.

### FEATURE 03.7 — Object pooling
- Evaluar pooling para proyectiles, partículas e indicadores de alta frecuencia.
- Definir ciclo de obtención, reinicio y devolución.
- Medir antes de aplicar pooling indiscriminadamente.

**Entregable:** una espada funcional y una acción mágica funcional que reutilizan los sistemas de ejecución, targeting y resolución donde corresponda.

---

## 6. EPIC 04 — Animation Framework

**Objetivo:** permitir animaciones fluidas y consistentes para jugador, armas y enemigos.

### FEATURE 04.1 — Pipeline de animación
- Definir rigs humanoides y genéricos.
- Definir Avatars, clips, capas, máscaras y Blend Trees.
- Definir convenciones de importación y retargeting.
- Evaluar Animation Rigging para IK y ajustes procedurales.

### FEATURE 04.2 — Primera persona
- Definir si se utilizarán brazos/manos separados o cuerpo completo.
- Reposo, locomoción, ataque, bloqueo y lanzamiento de hechizos.
- Sujeción y posicionamiento de armas.
- Transiciones entre armas.
- Integración con cámara y feedback.

### FEATURE 04.3 — Animación de enemigos
- Locomoción, reposo, ataques, impactos, stagger y muerte.
- Sincronización con estados de IA y combate.

### FEATURE 04.4 — Sincronización gameplay/animación
- Definir ventanas de ataque e impacto.
- Sincronizar VFX y audio.
- Controlar cancelaciones e interrupciones.
- La animación representa la acción, pero las reglas del combate siguen bajo autoridad del gameplay.

**Entregable:** pipeline validado con una animación de ataque del jugador y un enemigo animado.

---

## 7. EPIC 05 — Entity & Enemy Framework

**Objetivo:** crear enemigos configurables y jefes sobre componentes compartidos.

### FEATURE 05.1 — Entidad
- Componer atributos, salud, daño, estados y muerte.
- Definir eventos relevantes del ciclo de vida.
- Evitar una jerarquía rígida con una clase específica por enemigo.

### FEATURE 05.2 — IA
- Integrar AI Navigation cuando corresponda.
- Detección del jugador y selección de objetivo.
- Estados de patrulla/espera, persecución, ataque, recuperación y pérdida del objetivo.
- Validar navegación y comportamiento en diferentes salas.

### FEATURE 05.3 — Arquetipos de enemigos
- Configurar atributos, apariencia, capacidades, ataques y recompensas.
- Crear variantes mediante datos y composición.
- Primera implementación: uno o dos enemigos básicos.

### FEATURE 05.4 — Comportamientos de combate
- Ataques melee, a distancia y mágicos.
- Bloqueo, esquiva y habilidades especiales según necesidad.
- Integrar estados, animaciones y efectos.

### FEATURE 05.5 — Jefes
- Fases y transiciones.
- Patrones y ataques especiales.
- Invocación de adds.
- Condiciones de derrota y recompensas.
- Reutilizar salud, daño, animación y entidad común.

### FEATURE 05.6 — Encuentros y spawning
- Puntos de spawn y grupos de enemigos.
- Cantidades, configuraciones y reglas de aparición.
- Gestión de entidades activas.
- Detectar finalización del encuentro.
- Gestionar oleadas y aparición de jefes.

**Entregable:** encuentro completo con un enemigo funcional y un sistema de aparición configurable.

---

## 8. EPIC 06 — Procedural Room & Campaign Framework

**Objetivo:** generar campañas reproducibles con salas 3D prefabricadas y conexiones válidas.

### Decisión arquitectónica clave

Separar dos problemas:

1. **Grafo lógico de campaña:** nodos, rutas, tipos de sala y progresión.
2. **Representación física:** prefabs de habitaciones, conectores, puertas y navegación.

La campaña debe poder generarse y validarse lógicamente antes de instanciar todo el contenido 3D.

### FEATURE 06.1 — Datos de sala
- Identificador, categoría, descripción y dificultad.
- Plantilla visual, encuentros y tablas de recompensa.
- Restricciones de aparición y conexiones permitidas.

### FEATURE 06.2 — Plantillas modulares
- Crear habitaciones prefabricadas de distintos tamaños.
- Definir entradas, salidas y conectores.
- Definir puntos de spawn, zonas de combate y zonas de navegación.
- Construir primero con ProBuilder y sustituir/vestir con assets después.

### FEATURE 06.3 — Conexiones físicas
- Validar compatibilidad y orientación de conectores.
- Validar colisiones entre salas.
- Gestionar puertas, bloqueos y transiciones.
- Validar accesibilidad del recorrido.

### FEATURE 06.4 — Estado de sala
- No visitada, disponible, activa, completada y bloqueada.
- Gestionar entrada, salida y persistencia durante la run.

### FEATURE 06.5 — Integración de encuentros
- Asociar configuraciones de encuentros a salas.
- Generar enemigos y activar encuentros.
- Bloquear/desbloquear salidas.
- Generar recompensas al completar.

### FEATURE 06.6 — Grafo procedural de campaña
- Definir nodos, conexiones, etapas y ramificaciones.
- Establecer reglas de generación y restricciones.
- Garantizar rutas válidas hacia el jefe.
- Evitar nodos inaccesibles o conexiones inválidas.

### FEATURE 06.7 — Asignación de salas
- Asociar nodos lógicos a categorías de salas.
- Seleccionar plantillas compatibles.
- Seleccionar encuentros y recompensas.
- Validar que la representación física respete el grafo.

### FEATURE 06.8 — Seed y reproducibilidad
- Generar y registrar seed de campaña.
- Separar flujos aleatorios por subsistema.
- Poder reproducir una generación exacta.
- Crear herramientas para probar muchas seeds y registrar fallos.

### FEATURE 06.9 — Navegación
- Validar NavMesh por plantilla.
- Gestionar navegación en salas instanciadas.
- Resolver enlaces entre salas cuando corresponda.
- Probar agentes en diferentes configuraciones.

### FEATURE 06.10 — Mapa de campaña
- Mostrar nodos y conexiones.
- Diferenciar tipos de sala y estados.
- Mostrar descripciones y pistas de posibles recompensas/enemigos.
- Permitir seleccionar rutas disponibles.
- No revelar información que el diseño quiera mantener oculta.

**Herramientas a evaluar:** Dungeon Architect y DunGen. No comprar ni adoptar hasta realizar una prueba de concepto con las necesidades reales del proyecto.

**Entregable:** mapa ramificado reproducible y salas 3D conectadas que pueden completarse.

---

## 9. EPIC 07 — Roguelike Run & Campaign Management

**Objetivo:** gestionar el ciclo de vida de una run y el reinicio al morir.

### FEATURE 07.1 — Ciclo de vida de run
- Crear run e inicializar seed.
- Inicializar personaje, atributos, inventario y campaña.
- Registrar progreso temporal.
- Gestionar victoria, muerte y finalización.
- Reiniciar campaña al comenzar una nueva run.

### FEATURE 07.2 — Progresión de campaña
- Gestionar nodos disponibles y visitados.
- Gestionar etapas, jefes y condiciones de avance.
- Gestionar finalización.

### FEATURE 07.3 — Persistencia durante la run
- Registrar salud, recursos, atributos modificados, inventario, habilidades y mejoras.
- Registrar progreso del mapa y recompensas obtenidas.
- Distinguir estado temporal de run de guardado permanente.

### FEATURE 07.4 — Meta-progresión (decisión pendiente)
- Evaluar desbloqueos permanentes, arquetipos, armas, escuelas, enemigos y salas.
- No implementar hasta confirmar que el diseño incluye progresión entre runs.

**Entregable:** ciclo completo de iniciar, progresar, ganar/perder y reiniciar una run.

---

## 10. EPIC 08 — Items, Rewards & Upgrades

**Objetivo:** generar variedad y sinergias durante las runs.

### FEATURE 08.1 — Objetos
- Definir datos, categorías, rareza, propiedades y efectos.
- Definir condiciones de obtención y uso.
- Integrar con inventario y equipamiento.

### FEATURE 08.2 — Recompensas
- Definir fuentes y tipos de recompensa.
- Crear tablas, probabilidades y rarezas.
- Configurar recompensas garantizadas y aleatorias.
- Definir recompensas de élites, jefes y salas.

### FEATURE 08.3 — Mejoras
- Definir efectos, requisitos, incompatibilidades y límites.
- Integrar con atributos, armas y habilidades.
- Definir reglas de acumulación.

### FEATURE 08.4 — Modificadores y sinergias
- Definir operaciones, prioridades, acumulación y duración.
- Soportar modificadores reactivos a eventos.
- Ejemplos: curación al matar, quemadura al impactar, maná al infligir daño.
- Evitar reglas de acumulación ambiguas.

### FEATURE 08.5 — Loot
- Tablas por enemigo, sala y jefe.
- Reglas de exclusión y probabilidades.
- Integración con seed y generación reproducible.

**Entregable:** recompensas y mejoras configurables que modifican el gameplay sin cambiar el núcleo de los sistemas.

---

## 11. EPIC 09 — Magic Effects & Summoning

**Objetivo:** añadir comportamientos mágicos especializados reutilizando combate, daño, estados y entidades.

### FEATURE 09.1 — Efectos elementales
- Quemadura, congelación, electrocución y efectos de tierra según diseño.
- Resistencias e interacciones elementales.

### FEATURE 09.2 — Magia oscura
- Maldiciones, debilitamientos, reducción de atributos y corrupción.

### FEATURE 09.3 — Necromancia
- Invocación y gestión de aliados.
- Duración, límites, órdenes/comportamientos y muerte de invocaciones.
- Integración con entidades y combate.

### FEATURE 09.4 — Vampirismo
- Robo de vida, conversión de daño en curación y consumo de salud.
- Integración con atributos, daño y modificadores.

**Entregable:** una habilidad especializada de cada familia que demuestre que el framework admite comportamientos distintos.

---

## 12. EPIC 10 — UI & Player Information

### FEATURE 10.1 — HUD
- Vida, maná y recursos.
- Habilidades, cooldowns y estados.
- Feedback de daño.

### FEATURE 10.2 — Información de enemigos
- Barras de vida, nombre opcional, indicadores de élite.
- Barras y fases de jefes.
- Indicadores de estados.

### FEATURE 10.3 — Inventario y equipamiento
- Visualizar objetos, armas y mejoras.
- Mostrar descripciones, efectos y comparaciones.

### FEATURE 10.4 — Mapa
- Nodos, conexiones, estados y selección.
- Descripciones y pistas de recompensas/peligros.

### FEATURE 10.5 — Selección de recompensas
- Mostrar opciones, rareza y efectos.
- Permitir selección y aplicar recompensa.

**Entregable:** interfaz suficiente para jugar y entender el estado de la run.

---

## 13. EPIC 11 — Audio, VFX & Presentation

### FEATURE 11.1 — Audio
- Sistema de reproducción y categorías.
- Audio de armas, enemigos, magia, ambiente y música.
- Mezcladores, volumen y audio espacial.

### FEATURE 11.2 — VFX
- Impactos, armas, magia, estados, muerte e invocaciones.
- Integración con pooling cuando sea útil.

### FEATURE 11.3 — Escenarios
- Iluminación, materiales, post-processing y ambiente.
- Decoración modular y variantes visuales.
- Validar consistencia artística entre assets externos.

### FEATURE 11.4 — Feedback de cámara
- Retroceso, impacto, transiciones y feedback de habilidades.
- Evaluar Cinemachine según necesidades concretas.

**Entregable:** presentación consistente sin acoplar efectos a las reglas de gameplay.

---

## 14. EPIC 12 — Game Flow, Save & Settings

### FEATURE 12.1 — Flujo de juego
- Menú, inicialización, gameplay, pausa, derrota y victoria.
- Reinicio de run y transiciones.

### FEATURE 12.2 — Guardado permanente
- Definir datos persistentes.
- Guardar configuración y desbloqueos si existen.
- Validar datos y gestionar versiones.
- No confundir guardado permanente con estado temporal de una run.

### FEATURE 12.3 — Ajustes
- Gráficos, audio, sensibilidad, controles e interfaz.
- Persistencia de preferencias.

---

## 15. EPIC 13 — Vertical Slice

**Objetivo:** integrar un recorrido pequeño pero completo antes de expandir el contenido.

### FEATURE 13.1 — Primera campaña jugable
- Crear run y generar mapa.
- Mostrar mapa y seleccionar nodo.
- Cargar sala y generar encuentro.
- Combatir, completar encuentro y recibir recompensa.
- Aplicar mejora y continuar.
- Llegar al jefe.
- Resolver victoria o muerte y reinicio.

### FEATURE 13.2 — Primer conjunto de contenido
Objetivo inicial orientativo, ajustable según coste y complejidad:

| Contenido | Cantidad inicial |
|---|---:|
| Arma melee | 1 |
| Arma a distancia | 1 |
| Hechizo | 1 |
| Enemigos normales | 2 |
| Enemigo élite | 1 |
| Jefe | 1 |
| Mejoras | 5 |
| Consumibles | 2 |
| Sala de combate | 2 |
| Sala de recompensa | 1 |
| Arena de jefe | 1 |

El primer prototipo puede ser mucho más pequeño: una espada, un enemigo y una sala.

### FEATURE 13.3 — Validación de integración
- Validar flujo completo de campaña.
- Probar múltiples seeds.
- Validar combate, progresión y reinicio.
- Detectar referencias inválidas y errores de carga.
- Medir rendimiento y memoria.
- Ejecutar pruebas de regresión.

**Entregable:** una pequeña campaña que puede jugarse de principio a fin.

---

## 16. EPIC 14 — Asset & Content Pipeline

### FEATURE 14.1 — Adquisición
- Definir estilo artístico y presupuesto.
- Evaluar calidad, compatibilidad y licencias.
- Mantener inventario y procedencia de recursos.

### FEATURE 14.2 — Integración de personajes
- Validar escala, orientación, rigs, materiales y animaciones.
- Adaptar prefabs e integrar con Entity Framework.

### FEATURE 14.3 — Integración de escenarios
- Incorporar módulos, decoraciones y materiales.
- Validar colisiones, navegación e iluminación.
- Integrar con Room Framework.

### FEATURE 14.4 — Integración de armas
- Ajustar pivotes, escala y puntos de sujeción.
- Integrar con animaciones y prefabs.

### FEATURE 14.5 — Optimización
- Revisar polígonos, materiales, texturas, LOD, colliders, sombras y memoria.
- Medir en escenarios representativos.

**Entregable:** proceso repetible para incorporar assets sin romper prefabs, animaciones o rendimiento.

---

## 17. Metodología de desarrollo

### 17.1 — Vertical Slice Development
Construir pequeños recorridos jugables que integren varias capas. No desarrollar todos los sistemas de forma aislada hasta el final.

### 17.2 — Data-Driven Development
Usar ScriptableObjects para definiciones de contenido cuando sea apropiado: armas, habilidades, enemigos, salas, recompensas y arquetipos. Los datos configuran; el código ejecuta reglas.

### 17.3 — Modular Development
Mantener responsabilidades separadas. Ejemplos:
- Health no gestiona inventario.
- Weapon no genera campañas.
- Campaign Manager no calcula daño.
- UI no es la autoridad de las reglas de gameplay.

Usar interfaces, referencias explícitas y eventos con criterio; no convertir todo en un sistema global de eventos.

### 17.4 — Documentación y revisión
Cada feature debería tener:
- Propósito y alcance.
- Diseño técnico y dependencias.
- Tareas de implementación.
- Criterios de aceptación.
- Plan de pruebas.
- Informe de implementación.
- Revisión y resultado de validación.

No hace falta crear documentos separados para cada punto si una especificación breve puede contenerlos.

---

## 18. Orden recomendado de ejecución

El orden es una guía de dependencias, no una secuencia rígida. Algunas tareas pueden avanzar en paralelo si sus contratos están definidos.

1. **Project Foundation:** estructura, pruebas, convenciones y pipeline de assets.
2. **Player Framework:** controlador, atributos, salud, recursos, daño, estados e interacción.
3. **Primer combate:** acciones, espada, impactos y animación.
4. **Primer enemigo:** entidad, IA, ataques, animación y muerte.
5. **Room & Encounter:** salas prefabricadas, conexiones y encuentros.
6. **Campaign Generation:** grafo, seeds, ramificaciones y mapa.
7. **Roguelike Framework:** run, inventario, recompensas y mejoras.
8. **Magic:** primera habilidad y efectos especializados.
9. **Vertical Slice:** campaña corta completa.
10. **Expansión y pulido:** contenido, balance, VFX, audio y optimización.

### Sistemas de mayor importancia arquitectónica
- Combat & Ability Framework.
- Entity & Attribute Framework.
- Procedural Campaign & Room Framework.

---

## 19. Gestión del roadmap con un agente de IA

Este documento debe actuar como **referencia estratégica**, no como una orden permanente de implementación.

### Jerarquía documental sugerida

| Archivo | Responsabilidad |
|---|---|
| `AGENTS.md` | Reglas permanentes, flujo de trabajo, gobernanza y obligación de consultar documentación relevante |
| `Docs/Project/PROJECT_OVERVIEW.md` | Visión del juego, pilares y decisiones confirmadas |
| `Docs/Project/ROADMAP.md` | Este roadmap maestro, EPIC, FEATURES, tareas y dependencias |
| `Docs/Architecture/` | Decisiones arquitectónicas aprobadas (ADR), contratos y diagramas |
| `Docs/Features/<feature>.md` | Especificación detallada de la feature actualmente autorizada |
| `Docs/Testing/` | Estrategia y procedimientos de pruebas |

### Comportamiento esperado del agente

Antes de planificar o implementar:
1. Identificar la EPIC y FEATURE autorizadas por el usuario.
2. Leer las secciones relevantes del roadmap.
3. Leer `AGENTS.md` y las instrucciones aplicables.
4. Inspeccionar el código y los assets reales relacionados.
5. Identificar dependencias, contratos y decisiones aprobadas.
6. Señalar discrepancias entre documentación y estado real.
7. No asumir que una tarea del roadmap está aprobada por el simple hecho de aparecer en él.

Durante el trabajo:
1. Respetar el alcance autorizado.
2. No ampliar el alcance sin aprobación.
3. No crear frameworks genéricos sin justificar su necesidad.
4. No introducir paquetes o dependencias sin evaluación.
5. Mantener las responsabilidades de los sistemas.
6. Añadir o actualizar pruebas pertinentes.

Al terminar:
1. Ejecutar las verificaciones disponibles.
2. Informar archivos modificados y decisiones tomadas.
3. Informar limitaciones y pruebas no ejecutadas.
4. Actualizar documentación cuando corresponda.
5. No declarar una feature terminada si no cumple sus criterios de aceptación.

### ¿Hace falta una Skill?

No inicialmente. Empezar con instrucciones permanentes concisas en `AGENTS.md` y especificaciones por feature. Una Skill será útil cuando exista un procedimiento repetitivo y estable que el agente deba seguir automáticamente, por ejemplo: preparar una feature, analizar dependencias, generar un plan de implementación y producir un informe de revisión.

### Ejemplo de prompt de trabajo

> Trabaja exclusivamente en EPIC 02, FEATURE 02.4 — Health & Resource Framework.
> Antes de proponer cambios, consulta AGENTS.md, PROJECT_OVERVIEW.md, ROADMAP.md (sección 4) y la documentación de arquitectura relevante. Inspecciona el estado real del repositorio.
> Presenta primero análisis de estado, dependencias, propuesta y tareas. No edites hasta recibir aprobación. Respeta el alcance de la feature y sus criterios de aceptación.

---

## 20. Decisiones pendientes que requieren confirmación del diseñador

No convertir estas hipótesis en decisiones técnicas definitivas sin confirmación:

1. ¿El jugador tendrá cuerpo completo visible o brazos/manos independientes?
2. ¿Cómo se combinarán animaciones y detección de impactos en el combate?
3. ¿Las salas serán prefabricadas conectadas, generadas geométricamente o híbridas? La recomendación inicial es prefabricadas conectadas.
4. ¿Las escuelas mágicas serán categorías temáticas o tendrán mecánicas diferenciadas?
5. ¿Existirá meta-progresión entre runs?
6. ¿Qué pipeline gráfico y versión exacta de Unity se utilizarán?
7. ¿Qué estilo artístico y presupuesto de assets se adoptarán?

---

## 21. Próximo paso recomendado

Antes de convertir este roadmap en tareas de implementación:
1. Auditar el repositorio y la documentación existente.
2. Comparar el estado real con las EPIC 01 y 02.
3. Identificar qué sistemas ya existen y qué decisiones están aprobadas.
4. Ajustar el roadmap a la arquitectura real.
5. Seleccionar una única FEATURE pequeña para implementar como primer incremento vertical.

**Regla final:** el roadmap describe el destino y las dependencias; la especificación de feature define el trabajo autorizado; el repositorio representa la realidad actual. Si los tres discrepan, el agente debe detenerse, informar la discrepancia y pedir una decisión en lugar de inventar una solución.
