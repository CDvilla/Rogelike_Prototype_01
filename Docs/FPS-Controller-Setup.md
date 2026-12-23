# Controlador FPS mínimo: configuración y estado

## Estado real comprobado (solo lectura, 2026-11-30; actualización documental 2026-12-22)

> Auditoría original: 2026-11-30 (solo lectura). Actualización 2026-12-22 (cierre FEATURE 01.2, Fase 1 estática): se refleja que el salto ya está implementado en código; no se ejecutó Play Mode nuevo ni compilación.

### Código implementado

- `Assets/Scripts/FpsPlayerController.cs`: `MonoBehaviour` con `[RequireComponent(typeof(CharacterController))]`.
- Entrada: Input System 1.20.1. Acciones creadas en código (`Awake`): `Move` como `2DVector` compuesto sobre `<Keyboard>/w,a,s,d`, `Look` sobre `<Mouse>/delta` y `Jump` sobre `<Keyboard>/space`. No usa `UnityEngine.Input`.
- Movimiento: plano horizontal relativo a `transform.right/forward`, normalizado si magnitud > 1, gravedad `-20f`; `isGrounded` fija `verticalSpeed = -2f` al estar en suelo; `CharacterController.Move` aplica velocidad.
- Salto: implementado (`jumpHeight` serializado, default `1.2`; `Jump` action `<Keyboard>/space` creada en código; se aplica en `ApplyMotion` solo si `isPlaying` y `isGrounded`).
- Mirada: yaw sobre el cuerpo, pitch sobre `viewpoint` clampado a `±maxPitch` (85° por defecto), sensibilidad `0.12`.
- Cursor: bloqueado en `OnEnable`, Escape lo libera, clic izquierdo lo vuelve a bloquear, `OnDisable` lo libera.
- `viewpoint` serializado; si es `null`, busca una cámara hija en `Awake`. Referencia asignada en escena: `Main Camera`.

### Configuración realizada manualmente en Unity (SampleScene)

Escena: `Assets/Scenes/SampleScene.unity`.

Jerarquía raíz (`SceneRoots`):
- `Directional Light`
- `Global Volume`
- `Ground`
- `Player`
  - `Main Camera` (hija de `Player`)

### Relaciones entre GameObjects y componentes

| GameObject | Componentes relevantes | Relación |
|---|---|---|
| `Player` | `Transform`, `CharacterController`, `FpsPlayerController` | Raíz de escena. `FpsPlayerController.viewpoint` → `Main Camera` (fileID `330585546`). |
| `Main Camera` | `Transform`, `Camera`, `AudioListener`, `UniversalAdditionalCameraData` | Hija de `Player` (`m_Father` = Player). Tag `MainCamera`. |
| `Ground` | `Transform`, `MeshFilter` (Plane), `MeshRenderer`, `MeshCollider` | Raíz de escena. Plano con collider de malla (`Mesh 10209`), no convexo. |
| `Directional Light` | `Transform`, `Light`, `UniversalAdditionalLightData` | Raíz de escena. |
| `Global Volume` | `Transform`, `Volume` | Raíz de escena. |

### Configuración de parámetros

**Player / Transform**: posición `(0, 0, 0)`, rotación `(0, 0, 0, 1)`, escala `(1, 1, 1)`.

**Player / CharacterController**:
- `Center`: `(0, 1, 0)`
- `Radius`: `0.4`
- `Height`: `2`
- `Slope Limit`: `45`
- `Step Offset`: `0.3`
- `Skin Width`: `0.02` (valor actual en escena)
- `Min Move Distance`: `0.001`

**Player / FpsPlayerController**:
- `moveSpeed`: `5`
- `gravity`: `-20`
- `jumpHeight`: `1.2` (default del script; `MovementTestScene` lo serializa explícitamente; `SampleScene` no tiene el campo serializado explícitamente pero usa el default del script — ver discrepancia pendiente T3)
- `mouseSensitivity`: `0.12`
- `maxPitch`: `85`
- `viewpoint`: `Main Camera` (asignado)

**Main Camera / Transform local**: posición `(0, 1.6, 0)`, rotación `(0, 0, 0, 1)`, escala `(1, 1, 1)`.

**Ground / Transform**: posición `(0, 0, 0)`, rotación identidad, escala `(1, 1, 1)`. Mesh Plane (`10209`) con `MeshCollider` no convexo.

### Funcionalidades verificadas

- **Validación en Play Mode reportada por el usuario** (no re-ejecutada por este agente; sin Unity Batch Mode en esta fase): movimiento WASD, mirada con ratón, gravedad/colisión con CharacterController, bloqueo/liberación de cursor. Esta entrada refleja el reporte recibido, no una ejecución automatizada.
- **Verificación estática realizada en esta consolidación (2026-11-30)**: existencia y contenido de script/escena/doc, jerarquía, referencias serializadas y parámetros según YAML de escena.
- **Verificación estática adicional (2026-12-22, cierre 01.2)**: el código contiene salto (`jumpHeight`, `jumpAction` con `<Keyboard>/space`, habilitado/deshabilitado/disposed, `jumpPressed` y lógica de salto en `ApplyMotion`); `MovementTestScene.unity` serializa `jumpHeight: 1.2`; `SampleScene.unity` no serializa `jumpHeight` pero usa el default del script. No se ejecutó Play Mode nuevo.

### Funcionalidades todavía no implementadas

- Combate/acciones adicionales.
- Input Actions asset unificado (`Assets/InputSystem_Actions.inputactions` existe pero no está conectado al controlador; el controlador crea acciones en código).
- Pasos, sprint, crouch, head bob, SFX, UI de crosshair.
- Verificación automatizada de compilación/Play Mode (Fase 3 pendiente).

## Discrepancias y correcciones aplicadas

- **Posición de `Player`**: corregida manualmente en la escena a `(0, 0, 0)`, en coincidencia con la checklist de consolidación. La corrección ya está aplicada; no queda pendiente.
- **Documentación anterior obsoleta**: la versión previa describía un montaje hipotético (Floor Cube, tres paredes, Player en `(0,0.1,-4)`, CC height 1.8/center y=0.9/skin 0.08) que no coincide con la escena real actual. Esta versión la reemplaza con el estado real.
- **Cierre 01.2 (2026-12-22, actualización documental)**: se actualizó esta doc para reflejar salto ya implementado y parámetros reales. Persiste discrepancia menor de serialización de `jumpHeight` en `SampleScene.unity` (T3 pendiente: requiere abrir/guardar `SampleScene.unity` en Unity Editor para re-serializar; no ejecutado en Fase 1, no se edita YAML manualmente).
- **`packages-lock.json`** mantiene `com.scenario.unity` por regeneración pendiente de UPM (fuera del alcance de esta consolidación).

## Decisiones y contexto

- Acciones de entrada definidas en código para evitar dependencia de Inspector/asset; `activeInputHandler: 1` (Input System exclusivo).
- No se usan namespaces ni asmdefs nuevos; script en `Assets/Scripts/`.
- No se editan `.meta`/YAML de escena manualmente salvo necesidad explícita; esta consolidación no modificó la escena.
