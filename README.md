# Simulacro de incendio FICCT · Módulo 236

## Entrega final lista para descargar

**[Descargar la entrega final en GitHub Releases](https://github.com/juanse8202/progGraficaSegundoParcial/releases/tag/entrega-final-2026-12-12)**

La versión final completa se distribuye mediante los adjuntos de Releases, sin consumir presupuesto Git LFS. El código visible en la rama `main` corresponde a las etapas anteriores; **el proyecto actualizado y su historial completo están dentro del ZIP del proyecto adjunto**. No usar los “Source code (zip)” / “Source code (tar.gz)” automáticos para obtener la versión final.

| Archivo | Contenido |
|---|---|
| [FICCT236_Windows.zip](https://github.com/juanse8202/progGraficaSegundoParcial/releases/download/entrega-final-2026-12-12/FICCT236_Windows.zip) | Juego Windows x64 completo; extraer todo y abrir FICCT236.exe |
| [Presentacion_FICCT236.mp4](https://github.com/juanse8202/progGraficaSegundoParcial/releases/download/entrega-final-2026-12-12/Presentacion_FICCT236.mp4) | Video de 2:52, con audio y partida completa |
| [Proyecto_Unity_Con_Historial.zip](https://github.com/juanse8202/progGraficaSegundoParcial/releases/download/entrega-final-2026-12-12/Proyecto_Unity_Con_Historial.zip) | Proyecto e historial Git en un bundle sin Git LFS |
| [Documentacion_Presentacion.zip](https://github.com/juanse8202/progGraficaSegundoParcial/releases/download/entrega-final-2026-12-12/Documentacion_Presentacion.zip) | README, informe, evidencias, guion e índice |
| [SHA256SUMS.txt](https://github.com/juanse8202/progGraficaSegundoParcial/releases/download/entrega-final-2026-12-12/SHA256SUMS.txt) | Integridad de los archivos |

## Ejecutar el juego

Descomprimir **todo** FICCT236_Windows.zip en una carpeta nueva y abrir FICCT236.exe. Conservar FICCT236_Data, MonoBleedingEdge, UnityPlayer.dll y los demás archivos. No basta con copiar el exe solo.

No requiere Unity, cuenta Avatar SDK ni nuevas generaciones para jugar. El ejecutable es Windows de 64 bits; no se incluye una aplicación macOS. F11 / Alt+Enter alternan pantalla completa y ventana.

## Restaurar el proyecto y su historial sin Git LFS

1. Extraer Proyecto_Unity_Con_Historial.zip.
2. Con Git instalado, ejecutar RESTAURAR_PROYECTO.cmd; también puede usarse:

```sh
git clone Proyecto_FICCT236.bundle Proyecto_Unity
```

3. Abrir Proyecto_Unity con Unity **6000.6.12f1**.
4. Abrir la escena:

```text
Assets/AvatarGeneration/Scenes/UniversitySimulationStage45_Estudiantes.unity
```

El bundle contiene todos los archivos y commits; no es un puntero ni requiere conexión para restaurarse. No se necesita Git LFS ni cuenta GitHub. El commit portable es `26163c9ebb7b1da5d2851311d42a8dbf4f2af299`. Se contrastaron la escena por SHA-256 y 107 scripts con la versión final grabada.

## Controles

| Control | Acción |
|---|---|
| Enter | Comenzar |
| WASD / ratón | Mover / mirar |
| Shift / Ctrl | Correr / agacharse |
| E | Recoger extintor, pulsador, puertas, interruptor y ayuda |
| Clic izquierdo | Descargar extintor |
| R | Reiniciar |
| F8 | Prueba de alarma; no completa la misión del pulsador |
| F10 | Población y opción de luz roja sin parpadeo |
| F11 / Alt+Enter | Pantalla completa / ventana |
| Esc | Salir del ejecutable |

## Rescates y cuatro misiones

| Persona | Ubicación inicial | Porcentaje |
|---|---|---:|
| Ing. Peinado | Centros de carrera del piso 3 | 40% |
| Encargado de laboratorio | Oficinas detrás del ascensor del piso 4 | 30% |
| Estudiante 1 | Lugar indicado por el juego | 10% |
| Estudiante 2 | Lugar indicado por el juego | 10% |
| Estudiante 3 | Lugar indicado por el juego | 5% |
| Estudiante desorientado | Descanso del piso 2 | 5% |

Las ubicaciones iniciales se conservan. Tras ayudar con E, el grupo acompaña al jugador de un aula a la siguiente. Mientras revisa un aula o laboratorio, los rescatados esperan en posiciones separadas fuera de su puerta y retoman automáticamente el seguimiento al salir; no hace falta volver a pulsar E.

El porcentaje se acredita al llegar cada persona al punto de encuentro. Las cuatro misiones son: activar el pulsador, completar los seis rescates/100%, guía a salvo y llegada del jugador con vida. La salida oeste se bloquea durante la emergencia; usar la salida frontal alternativa.

Límite: 8 minutos desde la alarma; ideal: 3 minutos. Seguridad inicial 100, -20 al entrar en humo y -10 por llegada exitosa después del ideal. Seguridad y porcentaje de rescates son distintos.

## Implementación en el proyecto adjunto

| Requisito | Archivos principales |
|---|---|
| Edificio, aulas, escaleras y patio | Escena final y Assets/Editor/FICCT236*.cs |
| 30 estudiantes, perfiles y navegación | PoblacionUniversitaria236.cs, NPCModulo236.cs |
| Seis rescates ponderados y misiones | RescatableModulo236.cs, Modulo236Misiones.cs |
| Espera exterior y seguimiento entre aulas | EsperaFueraAula236.cs |
| Colisión de avatares y evasión del jugador | ColisionAvatar236.cs, ColisionJugadorAvatares236.cs |
| Puertas interactivas y carving | PuertaAula236.cs |
| Fuego, humo, postura y extintor | Modulo236Emergencia.cs, FocoIncendioModulo236.cs, ExposicionModulo236.cs, ExtintorModulo236.cs, HumoRuta236.cs |
| Señalización y luminarias rojas intermitentes | IluminacionEmergenciaModulo236.cs, SenalEmergenciaModulo236.cs y Assets/FICCT236/Shaders |
| Tiempo, puntaje, bienvenida y pantalla completa | TutorialCompleto236.cs |
| Primer avatar personal y dos cargos locales | AvatarPlayerAutoLoad.cs, RescatableModulo236.cs |
| Mochilas mates y estudiantes sin gafas | MochilaUniversitaria236.cs, AsignadorLocal45.cs |
| 49 Mac con manzana y escritorio decorativo macOS | FICCT236MacOSAppearance.cs y Assets/FICCT236/AulaMac3 |

Los scripts están en Assets/Scripts/FICCT, Assets/FICCT236/PuertasEstudiantes, Assets/AvatarGeneration/PopulationStage* y Assets/Editor.

## Video y verificación

El video termina con **6/6 personas a salvo, 100% de rescates, guía a salvo y 4/4 misiones**. Es una demostración automatizada de una partida real con movimiento mediante CharacterController, colisiones e interacciones del juego, sin marcar objetivos artificialmente. Reproducción **1.41×**, indicada en pantalla, para ajustar la partida completa a **2:52**. Conserva el audio original.

La documentación distingue pruebas actuales e históricas. Se conservaron las licencias de las muestras. Los 30 estudiantes reutilizan cinco bases humanas oficiales; no se afirma que sean 30 rostros únicos. Las dos personas del personal y el avatar protagonista están incluidos para uso local. No se generan avatares al jugar.
