# Módulo 236: biblioteca central, descansos y circulación

Escena: `Assets/Scenes/FICCT_Modulo236.unity`. Registro: 9 de diciembre de 2026.

## Distribución vigente

- Cinco niveles: PB y cuatro pisos superiores. Una escalera lateral, dentro del sector izquierdo de la fachada.
- **PB sin pasillo independiente:** biblioteca grande y única en el centro, espacio abierto con bancas a la izquierda y acceso a la escalera desde ese lado. Se eliminaron los espacios de reserva de PB. Caja permanece en un sector derecho provisional.
- Biblioteca adoptada de 24 × 20 m, con estanterías y seis mesas de estudio con bancas, acceso frontal y accesos laterales amplios. Se comprobó que las estanterías no bloqueen las entradas.
- Pisos superiores con pasillo ampliado de 4 a **6 m provisionales**. Se desplazaron tabiques, marcos, señales y acceso de escalera para mantener el paso libre; las aulas reducen ligeramente su profundidad.
- Pisos 1 y 2: descanso abierto con bancas y mesas en el último sector izquierdo antes de los baños, sustituyendo las aulas provisionales 16 y 26. Quedan cinco aulas de diseño en cada uno; el piso 3 conserva seis. Total provisional: 16 aulas. Piso 4: cuatro laboratorios.
- Al fondo de cada nivel: hombres a la izquierda, depósito de limpieza en el centro y mujeres a la derecha, interpretados al avanzar por el pasillo/área de acceso. No se afirma una medida exacta de los depósitos.
- Pizarras en la pared izquierda al entrar, hacia el fondo; puestos de laboratorio orientados hacia ellas.
- La salida principal sirve al acceso izquierdo de PB. La puerta posterior de la biblioteca se conserva como salida alternativa de juego al patio y punto de encuentro. Su condición real debe confirmarse.

![Distribución vigente](croquis-modulo236.png)

## Medidas adoptadas y límites

Bloque de 48 × 20 m; niveles a 0/3,60/7,20/10,80/14,40 m; losas de 0,24 m. Biblioteca central entre x=-12..12 m; descanso izquierdo x=-24..-12 m, compartiendo el sector frontal con la escalera. Caja a la derecha en posición provisional. Pasillos superiores entre z=-3..3 m.

Escalera: doble tramo, 2,10 m de ancho, 0,18 m de contrahuella y 0,30 m de huella. Descansos y huecos de losa se conservaron. Depósito central entre baños: 1,80 m de ancho nominal, con acceso libre de 1,20 m.

Todas estas dimensiones son estimaciones del modelo, no mediciones del edificio ni un plano oficial de evacuación. La ubicación concreta de caja, el número total de aulas, los accesos y mobiliario requieren cotejo con el módulo real.

## Archivos y controles

- `Assets/Editor/FICCT236Builder.cs`: construcción ProBuilder y correcciones mediante `ApplyConfirmedFacultyLayout` y `ApplyCentralLibraryAndRestAreas`; cada corrección tiene protección contra doble aplicación. El menú no sobrescribe una escena existente.
- `Assets/Scripts/FICCT/Modulo236Recorrido.cs`: orientación, recuperación y pruebas físicas explícitas. WASD, ratón, Shift para correr, R para volver al descanso izquierdo de PB.
- `Assets/Scripts/FICCT/FICCTWorldText.cs`: soporte del atlas para carteles con profundidad.
- Se conservan las escenas anteriores, sin modificar su geometría.

## Verificación

El informe actual está en `verificacion-recorridos.txt`. Las rutas usan el CharacterController real, sin teletransporte entre puntos; solo se prepara la posición inicial de cada prueba.

- Ruta A: descanso de PB, entrada lateral y frontal de biblioteca, ascenso por escalera única, aulas/laboratorio, descansos de pisos 1 y 2, depósitos y baños de pisos superiores, descenso y salida principal al punto de encuentro.
- Ruta B: laboratorio del cuarto piso, descenso, ingreso lateral de biblioteca y salida posterior de PB al patio.
- Sonda de colisión contra el cerramiento de biblioteca y comprobación de soporte en las cinco losas.
- Capturas: biblioteca, descanso PB, descanso piso 1, baños/limpieza y circulación ampliada.

Queda pendiente la revisión manual de proporciones, semejanza y comodidad por el usuario. No se ha probado cada posición posible ni cada aula. NPC, rescates e incendio continúan fuera del alcance de esta etapa.





## Corrección vigente: acceso abierto y bancas perimetrales

- Se eliminaron los dos paños de muro, el dintel y el cartel de portal del acceso a escalera en los cinco niveles. El acceso tiene el ancho del núcleo, aproximadamente 6 m, y no modifica la posición de los peldaños.
- Los paneles opacos de protección se sustituyeron por barandas de postes y travesaños con colisión. Se conservan pasamanos y protección del borde del último piso.
- Descansos de pisos 1 y 2: dos bancas laterales sin respaldo por zona, de 6 m de largo aproximado, asiento a 0,45 m de altura y 0,55 m de fondo. No hay banca transversal frente a las ventanas.
- Cada descanso tiene dos mesas independientes sin bancos acoplados. El centro permanece transitable. La ventana queda libre del cartel grande; señal pequeña en pared lateral.
- El croquis incorpora las bancas laterales y el acceso de escalera abierto. Las dimensiones y acabados siguen siendo provisionales.
- Nuevas capturas: escalera abierta, descanso perimetral y detalle de banca sin respaldo. Los cinco videos nuevos se catalogan en la documentación de referencias, sin publicar los originales.

Implementación reproducible: `ApplyOpenStairsAndPerimeterBenches()` en `FICCT236Builder.cs`, con protección contra aplicar dos veces la misma transformación.

Verificación de esta revisión: rutas 132/132 y 28/28 puntos PASS; prueba de colisión de pared y cinco losas PASS. La baranda abierta del último nivel impide avanzar al hueco. Comprobación de escena: cero muros de portal de escalera, cero respaldos en los descansos superiores, cuatro bancas laterales largas y cero materiales nulos. Escena guardada y fuera de Play. Consola: cero errores y una advertencia de reconexión del propio MCP ('WebSocket is not initialised'); las consultas y pruebas finalizaron correctamente.

El verificador habilita temporalmente la ejecución en segundo plano durante la prueba y restaura el valor previo al terminar. Esto permite comprobar recorridos mientras Codex está en primer plano sin cambiar el comportamiento normal del juego.

## Corrección 2026-12-09: descanso abierto en esquina de planta baja

El usuario confirma que la esquina izquierda, mirando la fachada desde el punto de encuentro frontal, corresponde a un descanso abierto solo en planta baja. Se retiraron los muros laterales de esa esquina y el cierre frontal del sector x=-24 a -12; se mantuvieron las columnas, la franja superior y los cuatro pisos superiores. La geometría y las medidas siguen siendo provisionales.

La biblioteca tiene seis mesas cuadradas claras y 24 sillas azules individuales, sustituyendo el mobiliario con bancas acopladas. Esta cantidad es una propuesta de mobiliario, no un conteo real confirmado.

Verificación mediante MCP: captura exterior de la esquina abierta; SphereCast frontal de radio 0,30 m en x=-14 y -15 libre; 16 muros laterales superiores conservados; escena guardada, fuera de Play; consola sin errores ni advertencias en la consulta final. No se volvió a ejecutar el recorrido completo de cinco niveles en esta revisión.

Pendientes de la revisión arquitectónica anterior: cerrar los accesos laterales y posterior de la biblioteca para dejar únicamente el frontal, resolver la segunda salida sin atravesar la biblioteca y precisar la ubicación/orientación de la escalera. El usuario confirma que la biblioteca está a la derecha de las escaleras mirando desde el frente. Estos pendientes no se presentan como implementados.

Implementación reproducible: ApplySquareLibraryTablesAndBlueChairs() y ApplyOpenGroundFloorRestCorner() en Assets/Editor/FICCT236Builder.cs. Imagen: docs/diseno/ficct236-esquina-pb-abierta.png.


## Distribución vigente: paso frontal, biblioteca y escalera retranqueada

Esta revisión sustituye la distribución anterior de la esquina izquierda. Confirmación del usuario: el acceso a la biblioteca es únicamente frontal, desde el paso cubierto entre columnas; las bancas ocupan el sector delantero y la escalera queda más adentro, por el sector que antes ocupaban las bancas. La biblioteca está a la derecha del acceso a la escalera mirando la fachada.

Implementación: biblioteca x=-12..12, frente retranqueado a z=-6,5; paso cubierto z=-10..-6,5 (3,5 m estimados), una apertura frontal de 2,4 m en x=4. Laterales cerrados y antigua apertura posterior sellada. Mesas frontales desplazadas detrás del nuevo frente. Bancas PB al frente; tercera banca lateral deja paso libre. Las columnas y los cuatro niveles superiores se conservan.

Escalera única izquierda ahora en z=2..9, con acceso desde la zona abierta. Se trasladaron los huecos de las cuatro losas y se intercambiaron las aulas/laboratorios occidentales afectados para evitar intersecciones. Pizarras y mobiliario de esas salas conservan la orientación hacia la izquierda al entrar. No se confirmó una medida exacta ni la posición horizontal definitiva del núcleo; sigue siendo una aproximación visual para revisión manual.

Salida alternativa del prototipo en el frente del descanso x=-18, z=-11, separada del acceso lateral abierto x=-24,z=0. Ambas comparten la única escalera; no se presentan como dos rutas verticales independientes ni como ubicaciones reales verificadas. El punto de encuentro permanece delante de la fachada.

Verificación mediante MCP y CharacterController real: ruta A 133/133 PASS (biblioteca por frente, cinco niveles, descansos, limpieza y baños, descenso y patio); ruta B 25/25 PASS (laboratorio, misma escalera, salida frontal alternativa y patio). Colisión de pared PASS, soporte de losas 5/5, baranda superior PASS. Casts: frente de biblioteca libre, lados izquierdo/derecho y posterior cerrados. Ocho pizarras de salas intercambiadas quedan a la izquierda al entrar. Cero materiales nulos en la inspección; consola final sin errores ni advertencias. Escena guardada fuera de Play. No sustituye una revisión manual de proporciones y todas las aulas.

Croquis vigente de planta baja: `croquis-pb-portico-modulo236.png`. Los croquis e imágenes anteriores son históricos y no reflejan la nueva posición de la escalera. Capturas vigentes: `ficct236-portico-biblioteca-escalera.png`, `ficct236-pasaje-frontal-biblioteca.png` y `ficct236-descanso-delante-escalera-fondo.png`. Método reproducible: `ApplyFrontPorticoAndRecessedStairs()` en `FICCT236Builder.cs`.

## Estado actual tras las correcciones de planta baja (2026-12-09)

Esta sección sustituye las posiciones y pruebas históricas descritas arriba. La fuente vigente es la escena guardada `Assets/Scenes/FICCT_Modulo236.unity`; los croquis y capturas anteriores son históricos.

- Se conservan PB más cuatro pisos superiores, cuatro laboratorios y una sola escalera. La escalera compacta en U ocupa aproximadamente x=-18..-12, z=2..9; el primer tramo sube por la izquierda desde el acceso y el siguiente por la derecha. Se adaptaron huecos de losa y salas adyacentes.
- Sala docente al oeste de la escalera, con puerta lateral junto a su arranque, dos sofás, TV y mobiliario. Ampliación local de 1 m hacia x=-25, con piso, techo y cerramiento propios; no es una ampliación de todos los niveles.
- Caja ocupa una franja separada del lado occidental de la biblioteca. Dos ventanillas de 0,90 m de ancho sobre x=-12, centradas en z=-3,90 y -1,65; acceso de personal junto a la esquina del paso cubierto, z=-5,65.
- Centro Interno de Ingeniería de Sistemas independiente, con entrada sobre x=-12, z=1,90. Ancho interior aproximado de 3 m y prolongación hacia el fondo existente z=10; reemplaza la propuesta inicial de 3 x 4 m. Tiene sofá, TV ampliado, aire acondicionado, heladera y puesto de atención en la entrada con computadora, silla e impresora representada como Epson.
- La biblioteca conserva una sola entrada frontal desde el paso cubierto; no se abrieron accesos públicos laterales a ella. Caja y Centro Interno cuentan con divisiones propias; se reubicaron los estantes afectados.
- Tres bancas sin respaldo, de cuatro listones de madera y bastidores metálicos, en filas paralelas hacia la esquina de PB. Largo actual: 4 m, extendido solo hacia el exterior. Centros de grupo: x=-22,75/-20,90/-19,05, z=-5,95; orientación Y=90 grados. Separación entre ejes: 1,85 m tras el último ajuste de +40 cm.
- El punto de encuentro sigue delante de la fachada.

### Comprobaciones y límites de esta revisión

Se inspeccionaron capturas mediante MCP. Tras invertir la escalera pasaron 112 comprobaciones de apoyo y espacio libre con cápsulas/rayos en los cuatro enlaces de piso; los peldaños esperados se excluyeron de la clasificación de obstáculos. También pasaron comprobaciones puntuales de accesos de caja, Centro Interno, sala docente y circulación del mobiliario. La última consulta de consola no mostró errores y la escena se guardó fuera de Play.

Estas comprobaciones no equivalen a un recorrido completo nuevo con el CharacterController ni a pruebas de NavMesh. Los informes anteriores de rutas completas corresponden a geometría previa: deberán repetirse sobre la distribución actual antes de poblar el edificio. NavMesh, NPC y evacuación siguen pendientes de la etapa 3. Las dimensiones son decisiones de modelado basadas en las correcciones del usuario, no medidas certificadas.

Los cambios recientes se aplicaron directamente a la escena mediante MCP y ProBuilder. Los métodos históricos de `FICCT236Builder.cs` no reproducen esta revisión: no regenerar el edificio con ellos sin incorporar primero estas modificaciones. Los respaldos y capturas de trabajo se conservan localmente y se excluyen de Git.

## Etapa 3 implementada: navegacion, poblacion y evacuacion

Las notas anteriores que indicaban NavMesh y NPC pendientes son historicas. La escena actual incluye un NavMesh persistente, 24 NPC, actividad normal, alarma provisional F8, 23 evacuados y una persona desorientada esperando guia. Se conservaron las correcciones arquitectonicas; no se modifico geometria para resolver la navegacion.

Detalle, supuestos, menus y limites: consultar docs/diseno/etapa3-poblacion-evacuacion.md desde la raiz del repositorio. Evidencias: docs/diseno/verificacion-etapa3.txt. No se implementaron aun rescates, incendio ni resultados.

## Actualizacion 2026-12-10: altura y banos

Altura entre pisos actual: 4m (antes3.6); altura libre3.76m, camaraFOV72. Cada bano tiene meson con tres lavamanos, espejo y tres cabinas individuales enfrentadas. Se adapto la escalera y se repitieron las pruebas de navegacion, jugador y evacuacion con resultado aprobado. Ver docs/diseno/alturas-banos.md y docs/diseno/verificacion-alturas-banos.txt desde la raiz del repositorio. Los informes con dimensiones anteriores quedan como registro historico.

### Descansos con mesas para tareas (2026-12-10)
En los descansos de los pisos 1 y 2 se sustituyeron las mesas sueltas por dos mesas longitudinales contra las paredes laterales, cada una con su banca. Una banca independiente ocupa el centro para descanso. Se conservaron letreros, luces y muros. NavMesh reconstruido; 20 comprobaciones de paso sin obstáculos y 24/24 rutas completas. Prueba en Play: 23/23 evacuados en 78,8 s, una persona desorientada esperando guía, cero rutas inválidas o atascos. Consola sin errores ni advertencias al terminar; escena guardada fuera de Play.
