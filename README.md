# Simulacro FICCT - Modulo 236

Proyecto Unity 6000.6.12f1. Escena de trabajo: `Assets/Scenes/FICCT_Modulo236.unity`.

## Ejecutar el prototipo

Abrir esa escena y entrar en Play. Se conserva la arquitectura corregida de cinco niveles, una escalera, biblioteca, caja, sala docente y Centro Interno. Hay 24 NPC originales con actividad normal y tres personas rescatables adicionales en los pisos 1, 2 y 3 (27 personas en total).

| Control | Accion |
|---|---|
| WASD / raton | Caminar / mirar |
| Shift | Correr |
| R | Reiniciar todo el simulacro |
| F8 | Activar emergencia de prueba: alarma, fuego y evacuacion |
| Detener y volver a Play | Reiniciar la simulacion y las actividades |

Al activar F8 suena la alarma, aparecen los focos iniciales y comienza la evacuacion. La salida oeste se bloquea a los 18 s y los NPC afectados se redirigen a la salida frontal. El NPC amarillo del segundo piso espera guia y ahora se puede ayudar con E. F8 continua rotulado como herramienta de prueba.

## Estado de los requisitos

| Requisito | Estado / ubicacion |
|---|---|
| Ambiente FICCT, cinco niveles, escalera y patio | Escena FICCT_Modulo236; medidas aproximadas |
| NavMesh, 24 personas y actividad previa | Modulo236_NavMesh.asset, NPCModulo236.cs |
| Alarma, distintas velocidades y rutas | Modulo236Evacuacion.cs; tecla F8 |
| Persona desorientada | NPC_16, segundo piso; guia con E mediante RescatableModulo236 |
| Tratamiento de rutas invalidas y atascos | PersonaEvacuando.cs y NPCModulo236.cs |
| Fuego/humo, extintor y bloqueo dinamico | Etapa 4: Modulo236Emergencia, FocoIncendioModulo236, ExtintorModulo236 y ExposicionModulo236 |
| Tres rescates, guia y pulsador | RescatableModulo236, InteraccionJugadorModulo236 y Modulo236Misiones |
| Resultados y reinicio completo | Modulo236Misiones |
| Shader Graph de emergencia y corte de luces | Pendiente |
| Build ejecutable y video de entrega | Pendiente |

Los scripts heredados de emergencia se conservan, pero no se presentan como una implementacion integrada de los requisitos pendientes en esta escena.

## Documentacion y pruebas

- [Distribucion arquitectonica](docs/diseno/estructura-modulo236.md): consultar sus ultimas revisiones.
- [Referencias y decisiones](docs/referencias/modulo-236.md).
- [Etapa 3: implementacion, supuestos, controles y limites](docs/diseno/etapa3-poblacion-evacuacion.md).
- [Resultados ejecutados](docs/diseno/verificacion-etapa3.txt).

Menus de Editor en **FICCT > Etapa 3**: hornear NavMesh, probar agente desde cada piso, crear poblacion si no existe, probar poblacion/alarma y probar jugador. Para pruebas en Play, usar una sesion nueva y ejecutar cada prueba por separado.

Tras cambios geometricos, reconstruir mediante el menu de etapa 3 para conservar el perfil de agente probado. No regenerar el edificio con los constructores arquitectonicos historicos: no reproducen todas las correcciones de la escena.

No se utilizan Git LFS ni capturas o respaldos temporales como dependencias de la escena.

## Revision de alturas y banos

La altura entre pisos es ahora4m, con3.76m libres y camaraFOV72. Los banos incluyen mesones con lavamanos, espejos en Play y tres cabinas individuales. Ver [detalle y pruebas actualizadas](docs/diseno/alturas-banos.md).

## Etapa 4: emergencia jugable

E recoge el extintor junto a la escalera de PB; clic izquierdo descarga (15 s de carga,
4 m de alcance). Ctrl izquierdo permite agacharse: el humo causa menos dano.
Los fuegos pequenos se apagan; los grandes obligan a evacuar. Desde la etapa 5,
R reinicia toda la escena tanto durante el juego como en los resultados.

La sirena es un audio original sintetizado; el fuego reutiliza los recursos de clase.
No requiere servicios externos. Se verificaron cinco niveles, jugador, extintor,
bloqueo real con carve y 23/23 evacuados, con una persona esperando guia.
La revision auditiva y la partida manual a velocidad normal siguen pendientes.

Detalle y supuestos: [etapa 4](docs/diseno/etapa4-emergencia.md).
Resultados: [verificacion](docs/diseno/verificacion-etapa4.txt).

## Etapa 5: rescates, pulsador y resultados

Mira un objetivo a menos de2.6m y pulsa E: recoger extintor, activar pulsador
o ayudar a una persona. Una pulsacion realiza una sola accion y no atraviesa
paredes. El pulsador rojo esta en PB junto a la puerta del Centro Interno.
F8 sigue siendo una prueba y no completa la mision del pulsador.

Ayuda a las tres personas naranjas de aulas de los pisos1,2,3 y a la persona
amarilla del descanso del piso2. Te siguen por NavMesh; solo cuentan a salvo
cuando llegan a sus puestos dentro del punto de encuentro.

Exito: activar pulsador, salvar3/3, guiar a la persona desorientada y llegar
con vida al encuentro. Llegar antes con objetivos pendientes permite continuar.
Sin vida se obtiene fracaso. Los resultados muestran tiempo desde la primera
alarma, rescates, guia y misiones. R o el boton reinician todo el simulacro.
No existe un limite de tiempo arbitrario.

Detalle: [etapa5](docs/diseno/etapa5-rescates-misiones.md).
Pruebas: [verificacion](docs/diseno/verificacion-etapa5.txt).
La etapa 6 incorpora Shader Graph, corte de luces e iluminacion de emergencia.
Quedan pendientes partida manual integral, build y video de entrega. MetaPerson no se utiliza.

## Etapa 6: senalizacion e iluminacion de emergencia

El Shader Graph editable esta en `Assets/FICCT236/Shaders/SenalEmergencia.shadergraph`,
con material `Assets/FICCT236/Materials/SenalEmergencia.mat` (URP Unlit).
Las 39 caras de senal son verdes en normal, ambar con pulso suave de 1 Hz durante
la alarma y rojas con X / SALIDA BLOQUEADA donde se cierra la salida oeste.
La salida frontal hacia el patio permanece indicada. El texto no parpadea.

La alarma apaga 63 luces normales y activa 45 luces de reserva sin sombras.
Se conservan las 5 luces del fuego y el sol. El ambiente reducido permite
percibir el corte y recorrer el edificio. R, el boton y una nueva sesion de
Play restauran luces, paneles y senales sin modificar materiales compartidos.

Ver [diseno e inventario](docs/diseno/etapa6-senalizacion-iluminacion.md) y
[pruebas realizadas](docs/diseno/verificacion-etapa6.txt). Aprobaron navegacion
desde 5 niveles, evacuados 23/23, extintor/dano y rescates 3/3 + guia 1/1, resultados
y reinicio. Se inspeccionaron vistas de 5 niveles, escalera, salidas y patio.

Para entregar: partida manual completa 1x, revision auditiva y de rendimiento,
build Windows/macOS, verificar un clon limpio y video de 2-3 minutos. MetaPerson
y reproduccion en el televisor no forman parte de esta etapa.
