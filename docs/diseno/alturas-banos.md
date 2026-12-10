# Revision de alturas, camara y banos - 2026-12-10

Escena: Assets/Scenes/FICCT_Modulo236.unity.

## Cambios solicitados

- Altura entre pisos aumentada de 3,60 a 4,00 m. Niveles actuales: 0, 4, 8, 12 y 16 m; cubierta superior a 20 m. Altura libre medida de 3,76 m en los cinco niveles.
- Paredes, ventanas altas, dinteles, franjas, columnas, cubierta y luminarias adaptados. Se mantienen las dimensiones del mobiliario y del jugador.
- Escalera unica reconstruida en el mismo hueco y sentido, con 20 contrahuellas de 0,20 m por nivel, huellas de 0,30 m y descanso intermedio a 2 m.
- Camara del jugador con FOV de 72 grados, antes 60; altura de los ojos sin alterar.
- Diez banos (hombres y mujeres en PB y cuatro pisos). Cada uno tiene meson con tres lavamanos y griferia frente al acceso, espejo horizontal y tres cabinas individuales en el lado opuesto, con puertas abiertas y un inodoro por cabina.
- Total: 30 lavamanos, 30 cabinas y 10 espejos.
- Los espejos tienen reflejo planar en Play. Cada camara de reflejo solo se activa cerca del bano correspondiente y en su mismo piso; evita dibujar otros espejos.
- Los 24 NPC y sus recorridos normales se elevaron al nuevo nivel. Se reconstruyo el NavMesh conservando la distribucion de planta baja.

## Archivos

- Assets/Editor/FICCT236AlturasYBanos.cs: herramientas aditivas de arquitectura. Elevar tiene proteccion para no aplicarse dos veces. No utilizar el constructor historico para regenerar el edificio.
- Assets/Scripts/FICCT/Modulo236Dimensiones.cs: altura compartida por la poblacion, el horneado y las verificaciones.
- Assets/Scripts/FICCT/FICCTEspejoPlano.cs y Assets/FICCT236/Materials/EspejoPlanar.shader: reflejo local, sin dependencias de servicios externos.
- Assets/Scripts/FICCT/Modulo236Verificacion.cs: nueva prueba ProbarBanos y recorridos actualizados a 4 m.
- Assets/Editor/FICCT236EvacuacionBuilder.cs: apariciones y recorridos ajustados a la altura compartida.

Menu adicional: FICCT > Arquitectura > Verificar banos en Play. El test prepara al jugador en el acceso de cada bano y recorre el meson y las tres cabinas usando CharacterController; no teletransporta entre los puntos internos.

## Personajes realistas: consulta, sin sustituir todavia los NPC

Se verifico mediante MCP que Meshy, Tripo y fal aparecen disponibles como proveedores, pero ninguno tiene credenciales configuradas. No se solicito generacion ni se consumieron creditos.

Meshy ofrece API de rigging/animacion; Mixamo ofrece personajes y animaciones con Adobe ID. Para sustituir las capsulas hay que importar modelos humanos con esqueleto y animaciones, conservando NavMeshAgent y los comportamientos existentes. La apariencia final depende de los modelos, texturas y animaciones elegidos; usar una API no garantiza fotorealismo.

Fuentes consultadas:
- https://docs.meshy.ai/en/api/v2/rigging
- https://docs.meshy.ai/en/api/v2/animation
- https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html

## Limites

Las medidas siguen siendo aproximaciones de modelado. No se agrego agua interactiva ni apertura de puertas por tecla. Los espejos muestran el entorno y objetos renderizados, pero el jugador actual no tiene un cuerpo visible que reflejar. Fuera de Play muestran el material base; el reflejo se activa en ejecucion.

Esta revision sustituye la altura anterior de 3,60 m y requiere los informes nuevos de verificacion. Los informes de la etapa 3 inicial siguen como evidencia historica.

## Verificacion de esta revision

- Altura libre por raycast: 3,76 m en los cinco niveles; camara del jugador FOV72.
- CharacterController por los diez banos: 14/14 puntos por bano, incluyendo acceso, meson y tres cabinas; 10/10 PASS.
- NavMesh: agente real desde PB y pisos 1-4 hasta el encuentro; 5/5 PASS.
- Jugador: biblioteca, cinco niveles y salida frontal 69/69; salida oeste 3/3.
- Evacuacion: 24 NPC validos, 23/23 llegaron en 79,5 s de simulacion, uno esperando guia; cero SinRuta y atascados; ambas salidas utilizadas.
- Revision visual del espejo en Play y de los compartimentos. Consola de pruebas sin errores ni advertencias.
- Guardado fuera de Play, sin scripts ni materiales faltantes. Evidencias en verificacion-alturas-banos.txt.

Los verificadores aceleran temporalmente la simulacion; el tiempo no es una medicion de rendimiento. Queda pendiente la revision manual de comodidad a velocidad normal por el usuario.

## Urinarios y reflejo del jugador (2026-12-10)
Se añadieron dos urinarios al fondo de cada baño de hombres (10 en total), con descarga y separador central, sin modificar muros ni las tres cabinas. Se reconstruyó el NavMesh.
El jugador ahora tiene una figura humana sencilla como hijo de su controlador: sigue su posición y giro, sin colliders adicionales. La capa JugadorReflejo (30) queda excluida de la cámara principal e incluida por las cámaras de espejo. El reflejo es del avatar del juego. No se importaron modelos externos ni se cambió la lógica de movimiento.
Verificación en Play: captura del jugador reflejado; recorrido automático completo de los diez baños (14/14 puntos cada uno), con acceso al mesón y las tres cabinas. Pendiente valoración visual del usuario sobre el aspecto del avatar.

Corrección de ubicación: los dos urinarios de cada baño de hombres están sobre la pared blanca x24, a continuación del mesón y espejo (centros z7,7 y9,2). Ya no están en la pared de las ventanas. NavMesh reconstruido; 10/10 zonas frontales libres de colisiones, consola sin errores o advertencias y escena guardada fuera de Play.
