# Etapa 4: emergencia, fuego, humo y extintor

Escena: `Assets/Scenes/FICCT_Modulo236.unity`. Fecha: 2026-12-10.

## Requisitos y alcance

Se contrasto el enunciado local del segundo parcial. Se implementan fuego pequeno apagable por raycast/particulas, fuego grande no apagable, propagacion temporizada, dano por humo menor al agacharse y bloqueo con NavMeshObstacle/carve. La interaccion de rescate con E, la mision adicional, resultados, Shader Graph y corte de luces siguen pendientes. F8 sigue identificado como herramienta de prueba, no se presenta como pulsador/mision definitiva.

El edificio no se regenera ni se altera su distribucion. Se conservan cinco niveles de 4 m, biblioteca, escalera unica, mobiliario, banos, espejos, 24 NPC y punto de encuentro. El bloqueo es un objeto temporal de emergencia, no una pared nueva de la arquitectura.

## Funcionamiento

- `Modulo236Emergencia`: estados Normal, EmergenciaActiva y EmergenciaControlada. Escucha el evento de la evacuacion existente. La alarma repetida no duplica la activacion. Solo declara controlada la emergencia cuando todos los focos previstos se han activado y ninguno sigue encendido. En este escenario los fuegos grandes permanecen activos, por lo que apagar un foco pequeno no finaliza la emergencia.
- Cinco focos precolocados, sin instanciacion ilimitada: pequeno en PB (6,0,-4) y grande en piso 2 (9,8,-8) al activar; pequeno en piso 1 (4,4,-7.5) a 12 s; pequeno en piso 3 (-7,12,-7) a 28 s; grande en piso 4 (14,16,7) a 40 s. El crecimiento visual llega a un maximo de 25% en 35 s.
- Focos grandes: resistencia al extintor. Focos pequenos: resistencia 80, descarga 32 unidades/s. Apagarlos retira particulas, humo, luz, sonido, dano y su obstaculo de navegacion.
- Humo local: radio inicial 2.8 m, hasta 3.8 m con crecimiento, dentro del mismo nivel; comprueba obstruccion por muros. Dano 10/s de pie y 3/s agachado. Fuego cercano: 20/s. Se toma el mayor dano entre focos, sin multiplicarlo por colliders o solapamientos.
- La salida oeste se bloquea a los 18 s mediante barrera visible y NavMeshObstacle con carving. Los NPC que aun necesitan esa salida reciben como destino intermedio la salida frontal. NavMeshAgent vuelve a calcular; las rutas invalidas conservan los tres reintentos acotados existentes. El NPC desorientado sigue esperando guia.
- El extintor se recoge en PB junto a la escalera, en (-17.8,1,1.4), a menos de 2.3 m y sin una pared en medio. Tiene 15 s de descarga, alcance de raycast 4 m y particulas. Los muros interceptan el rayo. El consumo ocurre incluso al apuntar mal o a un fuego grande. Sin carga no hay descarga adicional.
- Agacharse reduce el CharacterController de 1.8 a 1.1 m y baja la camara a 0.92 m. No permite levantarse si hay techo/obstaculo sobre la cabeza.
- SaludJugador conserva la API del ejemplo y admite HUD opcional y dano externo validado. Sin vida desactiva el movimiento; R recarga la escena. En condiciones normales R conserva su funcion anterior de volver al inicio.

Las posiciones, tiempos, radios y consumo son decisiones configurables del prototipo; el enunciado no fija esos valores. Humo local y particulas son una aproximacion de juego, no simulacion fisica de fluidos.

## Controles

| Control | Accion |
|---|---|
| F8 | Activar emergencia de prueba y evacuacion |
| E cerca del extintor | Recogerlo |
| Boton izquierdo del raton | Descargar apuntando a fuego pequeno |
| Ctrl izquierdo | Mantenerse agachado |
| WASD, raton, Shift | Movimiento existente |
| R | Volver al inicio; sin vida reinicia la escena |

## Recursos y reutilizacion

- `Assets/Prefabs/Fuego.prefab`, sus particulas/materiales URP y `Assets/Audio/Fuego.wav`: recursos ya incluidos en el proyecto/base de clase; se conservan sus referencias y procedencia, sin atribuirles una licencia nueva.
- `Fuego.cs`: extension compatible para apagar efectos y delegar el dano al controlador local.
- `SaludJugador.cs`: reutilizado con validacion de dano y referencias visuales opcionales; la escena historica conserva sus campos serializados.
- `NPCModulo236.cs`, `PersonaEvacuando.cs` y `Modulo236Evacuacion.cs`: reutilizados; se agrega un metodo acotado para redirigir la salida cuando se activa el bloqueo.
- `AlarmaSimulacro.wav`: sirena sintetizada para este proyecto, mono 22050 Hz, 2 s en bucle; recurso original sin descarga de audio externo. Se genera a partir de senos con variacion de frecuencia y fundidos en los extremos.
- Extintor y barrera: mallas ProBuilder y materiales propios. La descarga usa un material blanco propio derivado del material de particulas de humo ya existente.
- No se agregan paquetes ni dependencias de servicios externos. MetaPerson no se usa en esta etapa.

## Verificacion

Consultar `verificacion-etapa4.txt` para resultados ejecutados mediante MCP, limites y revision manual. Las pruebas personalizadas en Play no son pruebas del Unity Test Framework.

La comprobacion de que AudioSource tenga clip y este reproduciendo no confirma que se haya escuchado la alarma en los altavoces del usuario. Esa revision auditiva y la comodidad de controles a velocidad normal requieren revision manual.

## Conservacion de Git

Se preservan el commit local de MetaPerson y las modificaciones existentes en su ejemplo. No forman parte de la publicacion de esta etapa. El inicio automatico del Editor, que ya estaba pendiente antes de comenzar, tambien se conserva separadamente.
