# Etapa 6: senalizacion e iluminacion de emergencia

Escena: `Assets/Scenes/FICCT_Modulo236.unity`. Verificado el 10 de diciembre de 2026 con Unity 6000.6.12f1, URP 17.6.0 y unityMCP.

## Requisito y alcance

El enunciado del segundo parcial requiere material Shader Graph con cambio de color o parpadeo en estados normal, emergencia y ruta bloqueada, y corte de luces normales conservando iluminacion de emergencia. Se implementa sobre las etapas 4 y 5, sin otra alarma, sin otro bloqueo y sin regenerar el edificio.

No se alteran arquitectura, escaleras, accesos, mobiliario, poblacion, posicion inicial del jugador ni datos de NavMesh. Los modelos decorativos nuevos son ProBuilder, sin Collider, en capa Ignore Raycast; no pertenecen a la capa navegable usada por el NavMesh. El respaldo local previo queda en `Assets/FICCT236/Backups`, excluido de Git.

## Shader Graph editable

- Graph real: `Assets/FICCT236/Shaders/SenalEmergencia.shadergraph`.
- Material: `Assets/FICCT236/Materials/SenalEmergencia.mat`.
- Target Universal Unlit, opaco. Funciona sin luces normales y no necesita shader escrito a mano.
- Propiedades expuestas: `_Normal`, `_Alerta`, `_Rojo`, `_Emergencia`, `_Bloqueada`, `_Pulso`.
- Dos nodos Lerp seleccionan verde/ambar/rojo; Multiply modula el brillo. Los nodos estan separados para facilitar su revision.
- `FICCT236ShaderGraphBuilder` conserva la creacion mediante las API del paquete instalado; no sobrescribe un graph existente.

`SenalEmergenciaModulo236` aplica valores por Renderer con MaterialPropertyBlock; no modifica materiales compartidos. Normal: verde estable. Emergencia: ambar con pulso sinusoidal de 1 Hz entre 80% y 100% de brillo. Bloqueada: rojo, texto X SALIDA BLOQUEADA y alternativa frontal. El texto blanco permanece estable y legible; el significado no depende solo del color. Son decisiones visuales del prototipo, no una certificacion de senalizacion reglamentaria.

## Ubicaciones y orientacion

Hay 39 caras de senal: seis por piso superior, cinco accesos de escalera, cuatro descansos intermedios y seis indicaciones en PB/patio. Los pasillos superiores tienen caras para ambos sentidos: hacia el oeste indican continuar a la unica escalera; en el sentido contrario indican regresar. Los descansos indican continuar bajando, sin inventar una salida intermedia.

La biblioteca tiene una indicacion sobre su unica puerta frontal al paso cubierto. La salida oeste y el aviso de alternativa cambian a bloqueada cuando `Modulo236Emergencia.rutaBloqueada` es verdadero. La salida frontal, el patio y el encuentro continuan indicados. El aviso del patio apunta hacia el punto existente delante de la fachada. Se revisaron capturas desde altura de ojos en los cinco niveles y la escalera, ademas de las salidas y el patio.

## Inventario y corte de luces

Inventario previo, guardado antes de cambiar la escena:

| Clase | Cantidad | Comportamiento |
|---|---:|---|
| Normales existentes | 63 | Se apagan durante la emergencia |
| Reserva nuevas | 45 | Nueve por nivel, encendidas solo durante emergencia |
| Fuego existentes | 5 | El controlador de fuego conserva su control |
| Independientes | 1 | Sol, conservado para el exterior |

Las 45 luces puntuales de reserva no proyectan sombras; rango 7 m, intensidad 2.1 y tono frio. Cubren corredor, ambos tramos de escalera y alas interiores. Las carcasas identifican las luminarias de reserva. Se apagan tambien visualmente los 63 paneles normales mediante PropertyBlock. No se cambian sus materiales originales.

No hay lightmaps horneados. El ambiente original Flat se reduce durante la emergencia a RGB(.13,.16,.20), conservando el sol, y se restaura exactamente al salir del estado. El cambio se aprecia en las capturas de comparacion sin dejar el recorrido negro. La cantidad de luces evita sombras adicionales costosas; su rendimiento en el equipo de entrega requiere medicion con el build final.

## Integracion y reinicio

`IluminacionEmergenciaModulo236` consulta el estado ya existente en LateUpdate. No activa alarmas, no modifica misiones y no cambia rutas. `EmergenciaActiva` y `EmergenciaControlada` mantienen el modo de reserva hasta reiniciar; no se declara controlada una emergencia por apagar solo un foco pequeno. Al finalizar la partida conserva la iluminacion de emergencia aunque el controlador jugable de emergencia quede deshabilitado.

R y el boton de resultados cargan la escena completa por la implementacion existente de etapa 5. Awake captura la iluminacion normal y arranca con reserva apagada. OnDisable restaura ambiente, luces, paneles y senales; nueva sesion de Play tambien parte en normal. No se cambian prefabs ni materiales compartidos durante el juego.

## Verificacion y pendientes

Ver `verificacion-etapa6.txt`: pruebas personalizadas en Play mediante MCP, inspeccion de capturas y automatizacion de R/boton. No son Unity Test Framework ni una partida manual integral. Las pruebas de rescates y emergencia usan preparacion automatica y aceleracion temporal controlada.

Pendiente para la entrega: partida completa manual a velocidad normal, revision auditiva, rendimiento y legibilidad en el equipo objetivo, build Windows o macOS segun entrega y video de 2 a 3 minutos. Verificar antes de entregar que un clon limpio abra la escena y contenga todas sus dependencias. MetaPerson y video del televisor permanecen fuera de esta etapa.

## Publicacion

La copia de publicacion parte de origin/main en `1f50af4466e8ac4c141f6095a4b951db9b1b1f14`. Solo incorpora recursos de etapa 6, la escena y documentacion. Se conservan sin publicacion incidental el commit local de MetaPerson, sus modificaciones y el script local de apertura automatica. No se usa LFS ni push forzado.
