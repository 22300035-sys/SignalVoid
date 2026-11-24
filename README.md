# Signal Void — Alpha 0.3 para Unity

Proyecto: `Unity/`. Abrir esa carpeta, no `Original/` ni la carpeta superior.

## Historia y NODE

La nueva ruta adapta el PDF original conservando a Lain como protagonista por decisión del usuario. Aya, Mara, E_M_I, NODE, NULL ROOM y los seis Layers estructuran la investigación. Empieza hablando con Aya y recoge la fotografía en la escuela; el HUD indica la misión actual. J abre el cuaderno con pistas y soluciones encontradas.

En la segunda planta de casa, E sobre la computadora abre un escritorio con terminal. Usa `/help` y `/mail`. Las reparaciones exigen testigos, pistas y códigos específicos. Las decisiones de confianza, los cortes de enlace y tres memorias habilitan los desenlaces Desconexión, Fusión o Recuerdo. Las pistas y decisiones se guardan automáticamente. Los comandos son simulados; no actúan sobre Windows.

Consulta `HISTORIA_MISIONES.md` para la ruta, comandos, adaptación del PDF y alcance pendiente. Detén y reinicia Play para cargar la nueva lógica. El ejecutable se actualiza únicamente después de una compilación verificada.

## Explorar y viajar

Abrir `Unity/` con Unity Editor 6000.3.28f1. La escena se genera con `Signal Void > Prepare project`. Presionar Play y después Enter / Jugar. Si ya estabas jugando durante la actualización, detener Play y volver a iniciarlo.

Los antiguos terminales son ahora cuatro puntos de viaje automáticos. No requieren E: caminar hasta el centro de la marca luminosa carga su interior.

| Punto del barrio | Destino |
| --- | --- |
| Oeste: (-11, 0) | Casa Iwakura, planta baja |
| Este: (11, 0) | Escuela, aula |
| Sur: (2, -7) | Cyberia |
| Norte: (-2, 7) | Archivo |

Cada interior tiene una salida al barrio en la parte inferior. Al salir reapareces junto al punto por el que entraste, fuera de su área de activación, para evitar transportes en bucle. El HUD muestra el Layer y la misión narrativa; ya no existe la misión de sincronizar terminales.

La casa tiene dos plantas independientes. Abajo hay sala, comedor, cocina, Mika y un punto «Examinar la casa». A la derecha está la escalera con peldaños y barandales; caminar hasta su extremo superior y pulsar **E** carga la segunda planta. Arriba hay una habitación, cama, armario y escritorio interactivo. El punto «Bajar a planta baja» permite regresar usando E. Cambiar de planta sitúa a Lain al pie de la escalera, sin repetir la interacción automáticamente.

Controles: WASD/flechas para caminar; E para NPC, objetos y escalera; E/Espacio/Enter para diálogos; Esc para cerrar diálogo o pausar. El menú de pausa permite continuar, reiniciar y salir. Reiniciar borra las visitas de la sesión. El progreso narrativo tiene guardado; la posición exacta y el contador de visitas no se conservan.

## Implementación y arte

- Se conservan las ocho hojas originales de personajes, con movimiento top-down, animación por dirección, colisiones de pies y seguimiento de cámara.
- Seis zonas: barrio, planta baja, segunda planta, escuela, Cyberia y archivo. Los cambios de zona reconstruyen el escenario en memoria, sin escenas externas adicionales. NODE incorpora una séptima zona, NULL ROOM.
- Marcadores de viaje sin colisión y con radio de activación; salidas separadas de la aparición y breve protección después de viajar.
- Escalera visible de arte provisional creada con sprites simples; no se recibió un tileset de casa o escalera. El escenario y el mobiliario siguen siendo de prototipo.
- Se guardó copia del código previo en `Backup/Travel-house-*`.

## Conservación y decisiones de migración

Fuente: `C:\Users\Doria\Downloads\SignalVoid-main.zip` (7,831,624 bytes). No se modificó.
`Backup/SignalVoid-main.zip` es una copia completa; `Backup/SHA256.txt` contiene su hash. `Original/SignalVoid-main/` conserva la extracción completa, incluido Dialogic. Se comprobaron rutas de entradas contra el destino antes de extraer; no se sobrescribió ningún proyecto existente.

El ZIP contiene ocho PNG de personajes (todos preservados byte por byte), una escena de sprites de Lain, una escena principal y Dialogic. `intro.dtl` está vacío. No contiene el mapa de ciudad mencionado en el chat. Los escenarios y diálogos de esta entrega son nuevos para el prototipo, inspirados en los nombres y concepto disponibles; no se presentan como narrativa recuperada. Los otros cinco personajes quedan importados para uso futuro.

GDScript, escenas Godot y Dialogic se conservan en Original, fuera de Assets. La lógica se reescribió en C#; no se intenta ejecutar Godot dentro de Unity. No se añadieron paquetes de Dialogic ni dependencias externas. La autoría/licencias de las imágenes no venían documentadas más allá del LEEME técnico; no se reasignan derechos.

## Dependencias

- Unity Editor 6.3 LTS (6000.3.28f1), renderizador Built-in; sin URP ni paquetes de Asset Store.
- Entrada clásica de Unity (`activeInputHandler: 0`); si se cambian los ajustes, seleccionar Input Manager (Old) o Both.
- Paquetes declarados: IMGUI, Physics2D, ImageConversion, JsonSerialize, ScreenCapture y Audio. InputLegacy y TextRendering están incluidos en las DLL del Editor y no se declaran como paquetes inexistentes. Audio queda disponible pero no hay sonido implementado.
- TextMesh y fuente integrada LegacyRuntime para rótulos; IMGUI para interfaz. No requiere TextMeshPro.
- Para los chequeos estáticos opcionales: .NET SDK 10.0.100 del workspace, con Roslyn del propio SDK. Esto NO es requisito para jugar ni sustituye Unity.

La inicialización usa RuntimeInitializeOnLoadMethod de Unity: https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/runtimeinitializeonloadmethodattribute

## Validación

El 6 de noviembre de 2026, Unity 6000.3.28f1 compiló Alpha 0.3 y aprobó 66 comprobaciones de navegación y ruta narrativa. Las 32 pruebas de StoryProgress pasaron. El ejecutable se abrió en una sesión de revisión sin guardados para capturar habitación, escritorio y cuaderno; se revisaron las imágenes y el log sin excepciones. La compilación Windows x64 terminó con salida 0. Evidencia: `Validation/story-unity-results.txt`, `story-test-results.txt`, `story-ui-results.txt` y `story-previews/`. El build completo verificado está en `Unity/Builds/Windows/`. Falta una partida manual completa para afinar ritmo, controles y balance; la ruta es una versión compacta, no el alcance completo de duración del PDF.

`Validation/Program.cs` comprueba sintaxis de C#, conservación de los PNG y correspondencia con el ZIP original. No duplica la geometría del mapa ni presenta los recorridos antiguos como evidencia de esta versión.

`Unity/Assets/Editor/NavigationValidation.cs` ejecuta comprobaciones sobre los objetos reales generados por el juego: aparición libre, acceso por cuadrícula a cada interacción y punto de viaje en las siete zonas, ausencia de regreso automático en las apariciones, los cuatro destinos, retorno al barrio y escalera en ambos sentidos. Se ejecuta con `Signal Void > Validate navigation`, fuera de Play Mode. El resultado se identifica con `SIGNAL_VOID_NAVIGATION_OK`.

La compilación y validación batch se intentan en una copia `Validation/Unity-StoryCheck-*` cuando el proyecto principal está abierto. Consultar `Validation/story-check-process.json` y el log de historia indicado allí para conocer el resultado más reciente. El código `SIGNAL_VOID_BUILD_OK` confirma el build; su ausencia no equivale a éxito. Esto no sustituye una prueba visual y de controles en Play Mode.

Para comprobar a mano: recorrer los cuatro puntos; volver al mismo punto del barrio; entrar en casa, examinarla, subir hasta el extremo de la escalera, usar E, recorrer la planta alta y bajar. Revisar pausa, reinicio, muebles, barandales y lectura de rótulos.

## Archivos principales

- `Unity/Assets/Scripts/SignalVoidGame.cs`: mundo, movimiento, cámara, viajes, dos plantas, diálogos e interfaz.
- `Unity/Assets/Editor/ProjectSetup.cs`: importación de PNG, generación de escena y build.
- `Unity/Assets/Editor/NavigationValidation.cs`: recorridos y transiciones sobre geometría real.
- `Unity/Assets/Resources/Characters/`: ocho hojas originales sin modificar.
- `Original/`: fuente Godot intacta. `Backup/`: copias anteriores.
