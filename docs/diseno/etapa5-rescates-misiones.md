# Etapa 5: rescates, misiones y resultados

Escena: `Assets/Scenes/FICCT_Modulo236.unity`. Fecha: 2026-12-10.

## Requisitos y decisiones

Se reviso el enunciado local del segundo parcial: tres personas heridas/atrapadas que sigan al jugador tras E, una mision adicional y resultados con tiempo, personas salvadas, misiones, exito/fracaso y reinicio. Se adopta activar el pulsador como mision adicional. La espera del NPC desorientado de la etapa 3 ahora se completa con guia.

Se mantienen los 24 NPC originales y se agregan tres personas que necesitan ayuda en aulas de los pisos 1, 2 y 3, posiciones aproximadas (-3,4,-4.5), (-3,8,-4.5), (-3,12,-4.5). Se verifican NavMesh, espacio libre y ruta completa antes de instalarlas. Su color naranja y rotulo las distinguen; representan personas heridas que necesitan acompanamiento, sin animaciones medicas ni sistema de tratamiento. El NPC amarillo original permanece en el descanso del piso 2. Poblacion total: 27, sin sustituir personas por MetaPerson.

## Interaccion unica

`InteraccionJugadorModulo236` realiza un raycast de 2.6 m desde la camara contra Escenario e Interactuable. Solo el primer impacto decide la accion. Un muro o un foco interpuesto impide seleccionar un objeto detras. `ObjetivoInteraccionModulo236` describe y ejecuta una sola accion: recoger extintor, pulsar alarma o ayudar a una persona. La lectura independiente de E del extintor queda desactivada en esta escena; su API anterior se conserva para otros escenarios y pruebas.

El pulsador esta en PB sobre la pared del Centro Interno, junto a su entrada, aproximadamente (-12.24,1.4,0.35). Utiliza el evento de alarma existente. Si F8 ya activo la emergencia, pulsarlo completa la mision sin repetir la alarma. F8 por si solo nunca completa la mision del pulsador.

## Seguimiento y llegada

`RescatableModulo236` usa el NavMeshAgent y el motor validado PersonaEvacuando. La guia del NPC amarillo toma el control de su agente, conservando el NPC original; al llegar actualiza su estado de llegada. Las tres personas nuevas quedan fuera del grupo de 24 evacuados autonomos.

Estados: esperando ayuda, siguiendo, esperando ruta y a salvo. Se usan destinos de seguimiento separados y validacion de ruta completa; no se emplean Warp ni teletransportes de seguidores. La cercania al jugador no detiene el seguimiento si hay un muro entre ambos. Tras tres reintentos espaciados sin ruta, se detienen y muestran un aviso; E permite recuperarlos cuando el jugador vuelve a un paso accesible. Las interacciones repetidas no crean agentes ni duplican contadores. Los NPC autonomos conservan sus tres reintentos; se concede un margen de 2 s al estado transitorio de camino invalidado durante carving, antes de consumir un reintento.

Solo cuentan como salvadas cuando llegan a un puesto propio dentro del punto de encuentro. El area operativa es x[-6,6], z[-26,-20], alrededor del nivel de PB. Los cuatro puestos se separan del grupo autonomo: (-4.5,-25), (4.5,-25), (-4.5,-21.5), (4.5,-21.5). Son decisiones del prototipo basadas en el patio actual. Una persona sin recibir ayuda no se cuenta por estar cerca del punto.

## Objetivos y resultados

`Modulo236Misiones` cuenta cuatro objetivos:

1. Activar el pulsador.
2. Llevar a las tres personas adicionales al punto de encuentro.
3. Guiar al NPC desorientado hasta el punto.
4. Llegar con vida al encuentro.

El cronometro comienza con la primera alarma, tanto por pulsador como por F8, y se congela al finalizar. No existe un limite de tiempo arbitrario. El exito requiere cumplir los cuatro objetivos. Llegar antes con objetivos incompletos permite continuar y consultar lo pendiente. Perder toda la vida termina con fracaso. Las personas heridas y la persona guiada tienen contadores separados.

Al finalizar se detienen los agentes y controles, se pausa la actividad de emergencia y se libera el cursor. Una unica pantalla muestra tiempo, rescatadas, guia, misiones y razon del resultado. Los valores finales de misiones y tiempo quedan congelados. El HUD anterior se oculta para evitar superposiciones.

El boton Reiniciar y R cargan de nuevo la escena completa: salud, postura, extintor, incendio, bloqueo, NPC, seguidores, misiones y reloj. En esta escena R reemplaza la antigua funcion de volver al punto inicial. Se conserva el comportamiento historico de los scripts cuando no hay gestor de misiones. La interfaz de resultados tambien admite el evento de teclado de Unity para R, ademas del Input System.

## Controles e interfaz

| Control | Accion |
|---|---|
| E | Interactuar con el objeto/persona seleccionado |
| F8 | Activar alarma de prueba, sin completar mision del pulsador |
| Clic izquierdo | Descargar extintor equipado |
| Ctrl izquierdo | Agacharse |
| WASD / raton / Shift | Recorrer, mirar y correr |
| R o boton de resultados | Reiniciar todo el simulacro |

El HUD centralizado se escala con la resolucion y muestra objetivos, salud, carga, exposicion al humo y seleccion actual. Los HUD independientes de etapas anteriores se desactivan solo en esta escena.

## Verificacion y limites

Ver `verificacion-etapa5.txt`. Se distinguen pruebas personalizadas en Play mediante MCP, automatizacion puntual de la interfaz y revision visual. Las pruebas preparan posiciones del jugador mediante teletransporte para aislar interacciones; el descenso de prueba con CharacterController es continuo y los seguidores se desplazan siempre con NavMesh. No representan una partida manual completa ni una medicion de rendimiento.

Se preservan la etapa 4, el edificio y sus cinco niveles. Siguen pendientes Shader Graph, corte de luces e iluminacion de emergencia, build, video final y partida manual integral. MetaPerson y video del televisor quedan fuera de esta etapa. El commit local de MetaPerson, sus modificaciones y la apertura automatica del Editor se conservan sin publicarlos incidentalmente.
