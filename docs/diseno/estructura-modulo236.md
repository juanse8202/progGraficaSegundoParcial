# Módulo 236: estructura corregida

Fecha: 9 de diciembre de 2026. Escena: `Assets/Scenes/FICCT_Modulo236.unity`.

## Distribución actual

- Cinco niveles: PB y cuatro pisos superiores. Biblioteca única y caja en PB; seis aulas provisionales por nivel en pisos 1–3; cuatro laboratorios en el piso 4.
- Una sola escalera en la parte frontal izquierda: ocupa x=-24..-18 m, z=-9..-2 m. Su entrada x=-21, z=-2 m queda alineada con las puertas de las aulas. El pasillo x=-24..18, z=-2..2 m queda libre.
- Se abrieron huecos reales en las losas de pisos 1–4 para el núcleo de escalera. Se conservan descansos, barandas y protección del hueco del último nivel.
- Baños al fondo, x=18..24 m: hombres en el lado +Z (izquierda al avanzar por el pasillo), mujeres en el lado -Z (derecha). Un par por nivel: diez espacios en total. Medidas, equipamiento y posición exacta son aproximados.
- Una única Biblioteca en PB junto a Caja; otros espacios de PB siguen rotulados como reserva, no como bibliotecas adicionales.
- Pizarras en la pared izquierda al entrar, hacia el fondo; se reorientaron las mesas, sillas y pantallas de los cuatro laboratorios para mirar hacia ellas.
- Salida 01 principal en el extremo izquierdo de PB. Salida 02 posterior en PB, pasando por un espacio de reserva: adaptación del juego para el requisito de dos salidas. Ambas llevan al patio y al punto de encuentro; no existe una segunda escalera.

![Croquis corregido](croquis-modulo236.png)

## Medidas provisionales

El edificio principal mide 48 × 20 m. Altura entre niveles: 3,60 m; pisos en y=0/3,60/7,20/10,80/14,40 m. Losa de 0,24 m; pasillo de 4 m; puerta típica de aula de 2,20 m de ancho libre. Escalera de dos tramos, 2,10 m de ancho, veinte peldaños de 0,18 × 0,30 m por desnivel. El terreno mide 96 × 76 m y el punto de encuentro 10 × 8 m.

La incorporación de escalera y baños redujo las aulas y laboratorios contiguos: sus medidas ya no son uniformes. El número de aulas, su numeración completa, las dimensiones, la distribución de caja/biblioteca y las salidas necesitan cotejo con un plano o mediciones. Este modelo no es un plan oficial de evacuación.

## Archivos y controles

- `Assets/Editor/FICCT236Builder.cs`: generador ProBuilder; la corrección confirmada se aplica mediante `ApplyConfirmedFacultyLayout`. Se rechaza aplicarla dos veces y se evita sobrescribir una escena existente desde el menú de construcción.
- `Assets/Scripts/FICCT/Modulo236Recorrido.cs`: controles auxiliares, recuperación y comprobación física de rutas. La verificación se inicia explícitamente mediante `IniciarVerificacion()` en Play; no se ejecuta al jugar normalmente.
- `Assets/Scripts/FICCT/FICCTWorldText.cs` y material WorldText: carteles con profundidad y atlas dinámico de fuente.
- WASD: caminar; ratón: mirar; Shift: correr; R: volver al inicio. Se conserva el controlador de primera persona original.
- Se conservaron las escenas `Escenario` y `GetStarted_Scene`.

## Verificación de la corrección

- Ruta A: PB, ascenso por la escalera única, sala por piso y baños de hombres/mujeres en los pisos superiores, descenso y salida principal al punto de encuentro: **109/109 puntos PASS**.
- Ruta B: laboratorio del piso 4, descenso por la misma escalera y salida posterior de PB al punto de encuentro: **28/28 puntos PASS**.
- Se usa el CharacterController real y pequeños movimientos con colisión. Solo se teletransporta para preparar cada prueba, nunca para superar un tramo de la ruta.
- Pared de pasillo bloquea el movimiento y hay soporte en las cinco losas: PASS.
- Conteo final: una escalera, una biblioteca, diez baños, 28 pizarras; 1.291 GameObjects, 1.111 mallas ProBuilder, ninguna malla vacía y 674 colliders.
- Informe vigente: `verificacion-recorridos.txt`. Las capturas de esta carpeta corresponden a la distribución corregida; sustituyen las anteriores con dos escaleras.

Queda pendiente la revisión manual del usuario sobre semejanza, proporciones, comodidad de giro y exactitud de los recorridos. Las pruebas automáticas no recorren cada aula ni todas las posiciones posibles.

## Siguiente etapa

Confirmar los ajustes arquitectónicos con el usuario y después preparar NavMesh y un agente de prueba. Aún no se implementan población, rescates, propagación ni resultados.

Consola de la revisión final: cero errores; una advertencia de reconexión de MCP for Unity ('WebSocket is not initialised') tras recargar scripts. Las consultas MCP y la validación de escena completaron correctamente.

