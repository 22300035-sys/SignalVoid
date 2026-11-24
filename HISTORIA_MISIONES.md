# SIGNAL // VOID — Ruta narrativa inicial (Alpha 0.3)

## Base y adaptación

Fuente: `C:/Users/Doria/Downloads/Proyecto_Videojuego_2D_SIGNAL_VOID_F.pdf`, 17 páginas. Páginas 3-5: desaparición, duplicación y seis Layers; 6-9: Aya, Mara, E_M_I y enemigos; 10-15: escenarios, estética y herramientas digitales; 16: tres finales. PDF original intacto.

Por petición del usuario, Lain sustituye a Emi como protagonista y se mantiene la exploración top-down del prototipo, en lugar de la navegación exclusivamente por novela visual prevista en el documento. Aya, Mara, NODE, E_M_I, NULL ROOM y los desenlaces conservan su función narrativa. E_M_I se presenta en esta adaptación como identificador del Experimento de Memoria Integrada. Los diálogos de esta implementación son nuevos: no reproducen guiones del anime. Ren y el archivista son apoyos nuevos para distribuir la investigación.

Los sprites actuales se reutilizan como arte provisional: Alice representa a Aya, Chisa a Mara, Taro a Ren y Hombres de Negro al Observador. No son diseños originales terminados de los personajes del PDF.

## Bucle jugable

1. Hablar con personajes mediante E. Las conversaciones cortas dan contexto y el siguiente destino.
2. Recoger pruebas físicas con E; cada una queda en el cuaderno (J), con su texto y código. No se duplican ni se consumen al probar un código incorrecto.
3. Regresar a casa, subir al final de la escalera con E y usar la computadora de la segunda planta.
4. El mundo deja paso al escritorio de NODE. La única ventana es la terminal ficticia; /help muestra todos los comandos. Esc y /exit devuelven al mapa.
5. Reparar con la evidencia requerida. La reparación elimina los marcadores de corrupción del nodo, se conserva y habilita el siguiente Layer.
6. Decidir a quién creer y recuperar los recuerdos en NULL ROOM antes del desenlace.

## Misiones y pistas (contiene soluciones)

| Layer | Investigación y evento | Acción de avance |
| --- | --- | --- |
| 01 UNKNOWN SENDER | Aya recuerda a Mara, pero la escuela la ha borrado. Fotografía junto al pizarrón. Elegir si proteger el testimonio de Aya. | Hablar con Aya, recoger `photo`, volver a la computadora y ejecutar `/mail`. |
| 02 SECOND PROFILE | Mara envía una fotografía imposible; E_M_I conoce la respuesta antes de escribirla. | `/reply mara confiar` o `/reply mara distancia`; `/repair escuela SCHOOL-404`. La respuesta afecta al final, no bloquea la investigación. |
| 03 NOISE | La voz de Mara aparece antes de conectar el micrófono. Ren conserva la cinta. | Hablar con Ren en el barrio o Cyberia, recoger `tape` en Cyberia y usar `/repair cyberia ECHO-315`. |
| 04 DUPLICATE | Un expediente confirma que E_M_I reconstruye identidades. USER sustituye brevemente al nombre de la protagonista. | Hablar con el archivista, recoger `record`, usar `/repair archivo SYNC-1988`. |
| 05 THE VOID | `/connect null` abre un escenario de red. Un Observador afirma un recuerdo que contradice la fotografía. | Contrastar su historia con la foto y recoger `memory_voice`, `memory_photo` y `memory_name`. Regresar por el punto de desconexión. |
| 06 SIGNAL | Mara reconoce que es un eco; Aya defiende el recuerdo físico y E_M_I reclama su identidad. | Leer `/mail`, consultar `/finish` y elegir un desenlace. La nota `note` de la habitación contiene el reconocimiento MARA-07 para la ruta Recuerdo. |

Objetos y testigos pueden encontrarse antes de su misión. La terminal exige el orden de las reparaciones y las pruebas: saber el código no permite saltar la historia. Los códigos no distinguen mayúsculas/minúsculas. Los identificadores de pistas aparecen en /inventory.

## Comandos

- `/help`, `/mail`, `/status`, `/journal`, `/inventory`, `/read <id>`.
- `/repair escuela SCHOOL-404`, `/repair cyberia ECHO-315`, `/repair archivo SYNC-1988`.
- `/reply mara confiar` o `/reply mara distancia`: una decisión por partida.
- `/connect null`: requiere las tres reparaciones.
- `/pulse`: 20 segundos de interferencia amortiguada, sin alterar recuerdos.
- `/cut`: 35 segundos de calma, pero aumenta cortes de enlace. Más de uno bloquea Recuerdo; la consecuencia se informa antes en /help.
- `/finish`: describe requisitos y consecuencias sin elegir todavía.
- `/finish desconexion`, `/finish fusion`, `/finish recuerdo`: cierran la ruta actual.
- `/clear`, `/exit`.

No se ejecuta ningún proceso, comando de Windows ni petición de red. Los nombres de terminal son mecánicas ficticias. El guardado sí usa PlayerPrefs de Unity para conservar progreso normal del juego; los glitches nunca alteran archivos del usuario.

## Finales y decisiones

Los tres finales requieren los tres fragmentos. Desconexión conserva el mundo físico y pierde el eco de Mara. Fusión acepta la copia y deja ambigua la frontera de la red. Recuerdo exige proteger el testimonio de Aya, confiar en Mara, conservar su nota y no usar más de un corte; mantiene a Mara como eco sin fusionar ambos mundos. Se puede seguir explorando tras el final. Para cambiar decisiones, usar Reiniciar aventura en pausa.

El juego guarda pistas, testigos, reparaciones, decisiones y final al interactuar. Al continuar una investigación avanzada se reaparece en la segunda planta de casa; no se guarda la posición exacta. El progreso de la versión previa no se convierte porque no tenía guardado narrativo.

## Corrupción y gráficos

Marcadores de geometría fragmentada sobre escuela, Cyberia y archivo desaparecen al reparar su nodo. Aproximadamente cada 24 segundos puede aparecer un aviso de perfil duplicado, reloj inconsistente o voz repetida; no sucede en pausa, no elimina pistas ni controles y se suspende temporalmente con las herramientas de NODE. Tras las reparaciones, el barrio se calma; la tensión final se traslada a NULL ROOM y a la identidad USER. Recuerdo y Desconexión detienen las anomalías.

Texturas procedurales de pixel art para suelo, madera, ladrillo y tejados; sombras, árboles por capas, farolas, marcos y luz de ventanas, alfombras, cojines, cables de la computadora y acentos del monitor. Paleta desaturada azul/violeta en mundo físico y oscura/cian en NODE. Son mejoras del arte provisional, no un tileset ilustrado definitivo. Las hojas originales siguen intactas.

## Alcance real

Primera ruta compacta de seis Layers, siete zonas, siete pistas, dos decisiones de confianza, una confrontación de verificación y tres desenlaces. No equivale todavía a las 1-3 horas de narrativa, 10-15 decisiones, retratos con 4-6 expresiones, sonido, escenas ilustradas y confrontaciones cronometradas del alcance completo del PDF. Falta ampliar ramificaciones, escenificar las revelaciones y probar ritmo y legibilidad jugando. Esta versión desarrolla el bucle completo para poder revisarlo y ampliarlo.

## Validación

- `Validation/StoryTests`: pruebas del estado narrativo, secuencia, códigos erróneos, evidencia, decisiones, finales e idempotencia. Usa el mismo StoryProgress del juego.
- `Unity/Assets/Editor/NavigationValidation.cs`: recorrido sobre la geometría real de las siete zonas; viajes, escalera, computadora, acceso a NULL ROOM, recogida de memorias y serialización de guardado.
- `Validation/story-check-process.json`: ruta del log y proyecto aislado del último intento de Unity. El éxito exige `SIGNAL_VOID_NAVIGATION_OK`, `SIGNAL_VOID_BUILD_OK` y salida 0.
- El éxito automatizado no sustituye comprobar controles, terminal, diálogos y arte en Play Mode.

## Evidencia de esta entrega (6 de noviembre de 2026)

32 pruebas narrativas aprobadas; 66 comprobaciones en Unity aprobadas; build Windows con salida 0. Revisión renderizada de habitación, escritorio y cuaderno con capturas no negras y sin excepciones en el log. Los 142 archivos del runtime entregado coinciden por hash con el build comprobado. No se certifica una partida manual completa ni la duración de la propuesta original.
