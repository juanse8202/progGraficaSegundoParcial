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

Resultado final: ruta A 132/132 puntos PASS; ruta B 28/28 PASS; pared de biblioteca bloquea correctamente; soporte en las cinco losas. Una biblioteca, cinco depósitos de limpieza y 16 aulas provisionales. Mallas ProBuilder: 1.228, ninguna vacía. Validación de escena sin incidencias; consola final sin errores ni advertencias. Escena guardada y fuera de Play.

