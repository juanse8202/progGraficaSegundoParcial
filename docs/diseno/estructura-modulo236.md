# Estructura inicial del módulo 236

Fecha: 9 de diciembre de 2026. Etapa 2: arquitectura y recorrido.

## Qué está implementado

- Escena: `Assets/Scenes/FICCT_Modulo236.unity`, añadida como primera escena de Build Settings; se conservan `Escenario` y `GetStarted_Scene`.
- PB + cuatro niveles superiores, con cuatro laboratorios en el piso 4.
- PB con biblioteca, caja y cuatro espacios de reserva. Pisos 1–3 con seis aulas por nivel (18 aulas). Son cantidades de diseño provisionales, no un inventario real del módulo.
- Numeración provisional: 11–16, 21–26 y 31–36. Los números concretos y su posición deberán cotejarse en el edificio.
- Dos escaleras de doble tramo: oeste principal y este de emergencia. Cada una conecta los cinco niveles y desemboca en el exterior.
- Ventanales, retícula de fachada clara, columnas, equipos de aire simplificados, pavimento exterior rojizo y cartel 236/FICCT inspirados en las fotos.
- Cuatro laboratorios con seis puestos de computadora simplificados cada uno (24 puestos de referencia). Biblioteca con estanterías y caja con mostrador. El mobiliario detallado queda fuera de esta etapa.
- Patio, punto de encuentro, dos accesos exteriores, límites físicos y protección de huecos y descansos.
- Controlador `ControladorPrimeraPersona` existente reutilizado con sus InputActionReference, cámara y CharacterController. No se trasladaron el límite pequeño de la escena anterior ni componentes de salud/fuego.
- Orientación inicial hacia el pasillo central. Ayuda de controles y recuperación con R o tras una caída fuera del escenario.

## Croquis

![Distribución provisional por nivel](croquis-modulo236.png)

## Dimensiones adoptadas, NO medidas reales

| Elemento | Valor del prototipo |
|---|---|
| Bloque central | 48 × 20 m |
| Cajas de escalera | 6 m adicionales por extremo; ancho total aproximado 60 m |
| Altura entre niveles | 3,60 m; cotas de piso 0 / 3,60 / 7,20 / 10,80 / 14,40 m |
| Cubierta | 18 m aproximadamente |
| Losa | 0,24 m |
| Pasillo central | 4 m |
| Aulas provisionales | 16 × 8 m nominales antes de descontar tabiques |
| Laboratorios | 24 × 8 m nominales |
| Puerta interior libre | 2,20 m de ancho, aproximadamente 2,60 m de alto |
| Peldaños | 0,18 m de contrahuella y 0,30 m de huella; 20 por desnivel |
| Tramo de escalera | 2,10 m de ancho |
| Plataforma del punto de encuentro | 10 × 8 m |
| Terreno exterior | 96 × 76 m |

La distribución de escaleras en ambos extremos, la segunda salida y el lugar del punto de encuentro son adaptaciones provisionales para el juego. No describen un plan oficial de evacuación ni certifican dimensiones reglamentarias.

## Organización y edición

- `Assets/Editor/FICCT236Builder.cs`: generador documentado de la estructura; crea geometría editable con ProBuilder. Solo genera si la escena no existe y la escena de origen está guardada. No sobrescribe el trabajo posterior.
- `Assets/FICCT236/Materials`: materiales sencillos y shader de texto con prueba de profundidad para evitar carteles visibles a través de paredes.
- `Assets/Scripts/FICCT/Modulo236Recorrido.cs`: orientación, recuperación y verificación explícita de recorridos.
- `Assets/Scripts/FICCT/FICCTWorldText.cs`: sincroniza el atlas de fuente del texto en el mundo.
- Jerarquía: `FICCT_Modulo236` contiene niveles, cubierta y escaleras. `Exterior` contiene patio, límites, `Salida01_Principal`, `Salida02_Emergencia`, `PuntoEncuentro` y `PuntoInicio`. `Jugador` y `Sol` son raíces separadas.
- Capas utilizadas: Escenario (6) y Jugador (7), configuradas en la integración anterior.
- Controles: WASD, ratón, Shift para correr y R para volver al inicio. Pulsar Stop en Unity finaliza la prueba.

## Validación

La prueba automatizada se inicia explícitamente en Play con `Jugador.GetComponent<Modulo236Recorrido>().IniciarVerificacion()`. No se ejecuta al jugar normalmente.

- Usa el CharacterController real y movimientos cortos con colisión; no teletransporta al jugador entre puntos de un mismo recorrido.
- Ruta A: PB, acceso a una sala por nivel, ascenso por escalera este a los cuatro pisos, descenso por escalera oeste, salida principal y punto de encuentro: 49 puntos.
- Ruta B: arranque de prueba en un laboratorio del cuarto piso, descenso por escalera este, salida de emergencia y punto de encuentro: 20 puntos. La posición inicial de esta prueba sí se establece mediante teletransporte de preparación.
- Comprueba que una pared detiene al CharacterController y que existen superficies de piso en las cinco cotas.
- El archivo `verificacion-recorridos.txt` conserva el resultado del último ensayo completado.
- Guardado y reapertura de la escena: 1.366 GameObjects, 1.220 mallas ProBuilder y ninguna malla vacía o perdida; 805 colliders. Conteo tras colocar las protecciones superiores.
- Inspección visual mediante capturas MCP de fachada, pasillo, laboratorio y escalera. La validación de escena comprueba scripts y prefabs perdidos.

Límites: no se probaron todas las posiciones posibles ni todos los accesos a cada aula mediante control manual de ratón y teclado. Las rutas automáticas cubren ambos núcleos de escaleras y un acceso de sala por nivel, no sustituyen una revisión manual completa. Pendiente: comprobar personalmente sensibilidad, comodidad de giro, lectura de señales y semejanza con el módulo real.

## Siguiente etapa

Validar con Juan las conexiones reales y ajustes de escala; después preparar el NavMesh sobre esta geometría y ensayar un agente desde cada nivel hacia el punto de encuentro. Los 20 NPC, rescates, incendio y resultados se implementarán en etapas posteriores.


Resultado final: ambos recorridos PASS (49/49 y 20/20 puntos), colisión de pared correcta, cinco losas verificadas, protección superior comprobada en la escalera este y recuperación tras caída correcta. Validación MCP de escena: cero incidencias. Consola al terminar: cero errores y cero advertencias. La escena queda guardada y fuera de Play.

