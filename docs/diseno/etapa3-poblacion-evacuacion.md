# Etapa 3: poblacion, navegacion y evacuacion

Escena: `Assets/Scenes/FICCT_Modulo236.unity`.
Registro: 9 de diciembre de 2026 (America/La_Paz).
Base arquitectonica: commit `422b6d4b85139e311abefe56dfe1b09f09e752b9`, subido a main antes de iniciar esta etapa.

## Alcance implementado

- NavMesh persistente para PB, cuatro pisos superiores, escalera unica, salidas oeste/frontal y patio hasta el punto de encuentro.
- 24 NPC: PB 6 (biblioteca 4, sala docente 1, Centro Interno 1), primer piso 5, segundo piso 5, tercer piso 4 y cuarto piso 4, uno en cada laboratorio. En los pisos 1 y 2 se incluyen aulas y descansos.
- Doce NPC caminan por recorridos sencillos y doce permanecen quietos/estudiando antes de la alarma. Los recorridos de aulas incluyen el pasillo cuando la ruta es valida.
- Alarma provisional F8, claramente rotulada como herramienta de prueba. No se activa automaticamente a los cinco segundos ni inicia fuego, humo o misiones.
- Velocidades normales 0,8 a 1,28 m/s; evacuacion 1,4 a 2,2 m/s; demoras escalonadas y 24 destinos separados dentro del punto de encuentro.
- Dos recorridos de salida mediante destinos intermedios: oeste (-26,0,0) y frontal (-18,0,-11). No son dos escaleras independientes.
- NPC_16, amarillo y rotulado ESPERA GUIA, permanece en el descanso del segundo piso despues de la alarma. No se implementa todavia el rescate.
- Deteccion de ruta invalida/atasco, hasta tres reintentos espaciados y estado terminal SinRuta sin emitir excepciones repetidas.
- Ninguna modificacion geometrica: se conservan el edificio, su escalera, bancas, biblioteca y ambientes actuales.

## Enunciado y supuestos

Se leyo el archivo local `D:/8vo semestre/Electiva/ProgGrafica/Enunciado Segundo Parcial - Simulacro de incendio FICCT.pdf`. Exige al menos 20 personas con NavMesh, actividad previa, evacuacion, velocidades/rutas diferentes y una persona desorientada o quieta hasta recibir guia. Se adopta la segunda variante. La interaccion de guia y las tres personas atrapadas/heridas corresponden a rescates posteriores.

Las cantidades por ambiente, velocidades, puntos de espera y destinos separados son decisiones del prototipo; no representan aforos o mediciones reales. Los NPC reutilizan la apariencia esquematica de capsula del ejemplo de clase y no tienen animaciones de estudio o personajes humanos detallados. Quieto/estudiando es un estado funcional.

## Dependencias y reutilizacion

AI Navigation 2.0.16 e Input System 1.20.1 ya estaban instalados; no se agregaron paquetes.
Se contrasto `PersonaEvacuando.cs` con el original en `../EvacuacionesClase/EvacuacionesClase/Assets/Scripts/Emergencia/`: eran iguales. Se reutilizaron `Assets/Prefabs/Persona.prefab`, el NavMeshAgent y el rebote de su cuerpo. El metodo publico Evacuar y los campos serializados originales se mantienen compatibles con la escena antigua.

PersonaEvacuando ahora valida agente activo, pertenencia al NavMesh, coordenadas finitas, muestra cercana y ruta completa antes de solicitar SetDestination. Se retiro el using de Visual Scripting que no se utilizaba. GestorEmergencia no se conecta a esta escena porque su alarma automatica a los cinco segundos impediria la fase normal de prueba. Los sistemas de fuego, humo y luces existentes no se activan en esta etapa.

## Archivos

| Archivo | Responsabilidad |
|---|---|
| Assets/Editor/FICCT236EvacuacionBuilder.cs | Horneado reproducible, validacion de apariciones, poblacion y menus de prueba; no regenera arquitectura |
| Assets/Scripts/Emergencia/PersonaEvacuando.cs | Motor validado y movimiento visual reutilizado de clase |
| Assets/Scripts/FICCT/NPCModulo236.cs | Actividad normal, evacuacion, espera de guia, llegada y fallos controlados |
| Assets/Scripts/FICCT/Modulo236Evacuacion.cs | Alarma F8, evento de extension y contadores |
| Assets/Scripts/FICCT/Modulo236Verificacion.cs | Desplazamiento real de agente por piso y recorrido con CharacterController |
| Assets/Scripts/FICCT/Modulo236PruebasPoblacion.cs | Actividad, alarma, evacuacion conjunta y destinos invalidos |
| Assets/FICCT236/Navigation/Modulo236_NavMesh.asset | Datos horneados cargados por NavMeshSurface |
| docs/diseno/verificacion-etapa3.txt | Evidencias textuales de las pruebas ejecutadas |

Los collider de los cuerpos de NPC se configuran como triggers: la evasion entre NPC la resuelve NavMeshAgent. No son barreras fisicas para el jugador.

## Horneado y controles

En Edit, usar **FICCT > Etapa 3 > 1 Construir NavMesh actual** despues de cambiar superficies. La herramienta recoge PhysicsColliders de la capa Escenario (6), con radio 0,28 m, altura 1,8 m, escalon 0,23 m, pendiente 40 grados, voxel 0,05 m y region minima 0,5 m2. El horneado inicial recogio 1119 fuentes. No se necesitaron enlaces artificiales para salvar huecos.

Usar este menu para conservar los parametros de construccion: el boton Bake generico de NavMeshSurface utiliza los valores globales del proyecto, que pueden diferir del perfil probado. Los datos actuales estan guardados y no requieren reconstruccion al iniciar Play.

El menu 3 crea la poblacion solo si no existe y si hay rutas completas desde todos los niveles; rechaza sobrescribir una poblacion existente. La secuencia de esta implementacion fue hornear, probar un agente desde los cinco niveles y despues poblar.

En Play:
- WASD y raton: caminar y mirar; Shift: correr; R: volver al inicio del jugador.
- F8: activar la alarma provisional una sola vez; repetir F8 no reinicia la evacuacion.
- Detener y volver a Play reinicia las actividades y deja la alarma inactiva.
- Menus 2, 4 y 5: pruebas de navegacion individual, poblacion/alarma y jugador, respectivamente. Ejecutarlas por separado. La prueba de poblacion debe comenzar en un Play nuevo, sin alarma previa.

Los verificadores aceleran temporalmente el tiempo a 6x y habilitan ejecucion en segundo plano; restauran ambos valores al finalizar. Los tiempos registrados son de simulacion, no mediciones de rendimiento en tiempo real.

## Resultados automaticos ejecutados mediante MCP

1. Antes de poblar, rutas completas y agente real desde PB y pisos 1-4 hasta el encuentro: 5/5 PASS. Recorridos de 24,3 / 69,9 / 78,6 / 92,5 / 117,8 m; tiempos 7,3 / 20,3 / 23,1 / 27,2 / 34,7 s.
2. Jugador con CharacterController, sin teletransportes entre puntos del recorrido: biblioteca, subida/bajada de cinco niveles y salida frontal 69/69 puntos PASS; salida oeste 3/3 PASS. Teletransporte solo para preparar/restaurar la posicion inicial de cada prueba.
3. Poblacion: 24/24 apariciones validas; tras 12 s de fase normal se observaron 12 desplazados y 12 perfiles quietos/estudiando. Las 24 personas recibieron la alarma.
4. Evacuacion conjunta final: 23/23 previstos llegaron en 87,6 s; NPC_16 esperando guia; 0 SinRuta y 0 atascados. Se usaron ambas salidas: 12 oeste y 11 frontal.
5. Alarma repetida idempotente; destino fuera del NavMesh, coordenadas NaN con agente activo y solicitudes a agente deshabilitado rechazados: PASS.
6. Sonda adicional temporal con salida imposible: alcanzo SinRuta tras exactamente tres reintentos espaciados, sin bucle de solicitudes; se elimino al terminar.
7. Se repitio el recorrido del jugador con la poblacion presente y volvio a pasar 69/69 y 3/3.
8. Se guardo y recargo la escena: conservaron los 24 NPC, alarma inactiva y rutas completas 5/5. Sin scripts ni materiales faltantes. Las pruebas terminaron sin errores ni advertencias; tras la ultima recarga de scripts la consulta final mostro cero errores y dos advertencias de reconexion WebSocket del plugin MCP, no de los scripts de evacuacion. Fuera de Play al entregar.

Son verificaciones automaticas personalizadas en Play mediante MCP, no pruebas del Unity Test Framework. Una primera corrida obtuvo 22/23 por rechazo de asignacion directa con SetPath; se corrigio el motor para solicitar SetDestination despues de validar la ruta y se repitio desde un Play nuevo con resultado 23/23. Los fallos transitorios de compilacion durante la integracion se resolvieron antes de las pruebas finales.

## Revision visual y pendientes manuales

Se inspecciono una captura del punto de encuentro con las 23 capsulas distribuidas. Las capturas y respaldos locales no se incluyen automaticamente en Git.

Pendiente de revision humana: comodidad y apariencia a velocidad 1x, legibilidad del rotulo del NPC desorientado desde distintas vistas, duracion de la evacuacion con el jugador interfiriendo voluntariamente y ajustes esteticos de las capsulas. La prueba del jugador cubre el recorrido definido, no todas las posiciones del edificio.

Fuera de esta etapa: guia/rescates con E, tres heridos/atrapados, misiones completas, incendio, humo, extintor, bloqueo dinamico con carve, senalizacion Shader Graph, corte de luces, pantalla de resultados, build y video de entrega. La infraestructura de reintentos no sustituye la futura implementacion de bloqueo dinamico.

## Actualizacion 2026-12-10: altura y banos

Altura entre pisos actual: 4m (antes3.6); altura libre3.76m, camaraFOV72. Cada bano tiene meson con tres lavamanos, espejo y tres cabinas individuales enfrentadas. Se adapto la escalera y se repitieron las pruebas de navegacion, jugador y evacuacion con resultado aprobado. Ver docs/diseno/alturas-banos.md y docs/diseno/verificacion-alturas-banos.txt desde la raiz del repositorio. Los informes con dimensiones anteriores quedan como registro historico.
