# Simulacro FICCT - Modulo 236

Proyecto Unity 6000.6.12f1. Escena de trabajo: `Assets/Scenes/FICCT_Modulo236.unity`.

## Ejecutar el prototipo

Abrir esa escena y entrar en Play. Se conserva la arquitectura corregida de cinco niveles, una escalera, biblioteca, caja, sala docente y Centro Interno. Hay 24 NPC; inicialmente algunos caminan y otros permanecen quietos/estudiando.

| Control | Accion |
|---|---|
| WASD / raton | Caminar / mirar |
| Shift | Correr |
| R | Volver al inicio del jugador, sin reiniciar los NPC |
| F8 | Activar emergencia de prueba: alarma, fuego y evacuacion |
| Detener y volver a Play | Reiniciar la simulacion y las actividades |

Al activar F8 suena la alarma, aparecen los focos iniciales y comienza la evacuacion. La salida oeste se bloquea a los 18 s y los NPC afectados se redirigen a la salida frontal. El NPC amarillo del segundo piso sigue esperando guia; el rescate se implementara despues. F8 continua rotulado como herramienta de prueba.

## Estado de los requisitos

| Requisito | Estado / ubicacion |
|---|---|
| Ambiente FICCT, cinco niveles, escalera y patio | Escena FICCT_Modulo236; medidas aproximadas |
| NavMesh, 24 personas y actividad previa | Modulo236_NavMesh.asset, NPCModulo236.cs |
| Alarma, distintas velocidades y rutas | Modulo236Evacuacion.cs; tecla F8 |
| Persona desorientada | NPC_16, segundo piso; EsperandoGuia |
| Tratamiento de rutas invalidas y atascos | PersonaEvacuando.cs y NPCModulo236.cs |
| Fuego/humo, extintor y bloqueo dinamico | Etapa 4: Modulo236Emergencia, FocoIncendioModulo236, ExtintorModulo236 y ExposicionModulo236 |
| Rescates y misiones | Pendiente de etapas posteriores |
| Shader Graph de emergencia, corte de luces y resultados | Pendiente |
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
Los fuegos pequenos se apagan; los grandes obligan a evacuar. R reinicia la escena
si el jugador pierde toda su vida. En condiciones normales conserva volver al inicio.

La sirena es un audio original sintetizado; el fuego reutiliza los recursos de clase.
No requiere servicios externos. Se verificaron cinco niveles, jugador, extintor,
bloqueo real con carve y 23/23 evacuados, con una persona esperando guia.
La revision auditiva y la partida manual a velocidad normal siguen pendientes.

Detalle y supuestos: [etapa 4](docs/diseno/etapa4-emergencia.md).
Resultados: [verificacion](docs/diseno/verificacion-etapa4.txt).
