using System;
using System.Collections.Generic;
using System.Linq;

namespace SignalVoid
{
    [Serializable]
    public sealed class StoryData
    {
        public int version=1;
        public List<string> items=new List<string>();
        public bool metAya,metRen,metArchivist,firstMail,ayaChoice,trustAya,maraChoice,trustMara;
        public bool schoolFixed,cyberiaFixed,archiveFixed,observerVerified;
        public int cuts;
        public string ending="";
    }
    public sealed class TerminalResult
    {
        public string text;
        public bool openNetwork,exit,clear,pulse,cut;
        public TerminalResult(string text) { this.text=text; }
    }
    // Pure story state: no operating-system commands, networking or Unity dependencies.
    public sealed class StoryProgress
    {
        public StoryData data;
        public StoryProgress(StoryData saved=null)
        {
            data=saved??new StoryData();
            if(data.items==null) data.items=new List<string>();
            if(data.ending==null) data.ending="";
        }
        public int Memories { get { return new[]{"memory_voice","memory_photo","memory_name"}.Count(Has); } }
        public int Layer { get { return Memories==3?6:data.archiveFixed?5:data.cyberiaFixed?4:data.schoolFixed?3:data.firstMail?2:1; } }
        public string LayerName { get { return new[]{"UNKNOWN SENDER","SECOND PROFILE","NOISE","DUPLICATE","THE VOID","SIGNAL"}[Layer-1]; } }
        public bool Has(string id) { return data.items.Contains(id); }
        public static readonly string[] ItemIds={"photo","tape","record","note","memory_voice","memory_photo","memory_name"};
        public static string ItemTitle(string id)
        {
            switch(id)
            {
                case "photo":return "Fotografía de Aya";
                case "tape":return "Cinta de voz de Mara";
                case "record":return "Registro de sincronización";
                case "note":return "Nota bajo la puerta";
                case "memory_voice":return "Fragmento: voz";
                case "memory_photo":return "Fragmento: fotografía";
                case "memory_name":return "Fragmento: nombre";
                default:return id;
            }
        }
        public static string ItemText(string id)
        {
            switch(id)
            {
                case "photo":return "Aya, Mara y yo frente al aula. El rostro de Mara desaparece al mirar la copia digital. Detrás: ESCUELA / SCHOOL-404. Aya dice que el papel no cambió.";
                case "tape":return "Mara susurra: 'Si mi voz se repite, busca el instante anterior al eco'. Etiqueta: CYBERIA / ECHO-315. La grabación menciona una conversación que todavía no tuve.";
                case "record":return "Experimento de Memoria Integrada: E_M_I. Una identidad se reconstruyó a partir de recuerdos ajenos. Sello del archivo: SYNC-1988. La copia afirma ser la original.";
                case "note":return "'No borres lo que queda de mí. Mara'. Palabra de reconocimiento: MARA-07. La nota huele a lluvia, aunque el pasillo está seco.";
                case "memory_voice":return "Mara riendo en una grabación sin editar. Hay pausas que una copia automática había eliminado.";
                case "memory_photo":return "La fotografía conserva a tres personas. Aya recuerda quién estaba detrás de la cámara.";
                case "memory_name":return "Mara Hoshino. Un nombre no es una cuenta de usuario: alguien lo pronunció antes de que existiera NODE.";
                default:return "No hay una pista con ese identificador. Usa /inventory.";
            }
        }
        public string Collect(string id)
        {
            if(!ItemIds.Contains(id)) return "Objeto desconocido.";
            if(Has(id)) return "Ya conservas esta pista. Puedes releerla con J o /read "+id+".";
            if(id.StartsWith("memory_",StringComparison.Ordinal) && (!data.archiveFixed || !data.observerVerified))
                return "La Cadena de Nodo protege este recuerdo. Habla con el Observador y contrasta su historia con la fotografía de Aya.";
            data.items.Add(id);
            return "PISTA CONSERVADA · "+ItemTitle(id)+"\n"+ItemText(id);
        }
        public string Meet(string who)
        {
            switch(who)
            {
                case "aya":data.metAya=true;return data.schoolFixed?
                    "Mara sí estuvo en nuestra clase. No dejes que un perfil decida qué recuerdos compartimos.\nE_M_I me preguntó por una conversación que solo tuvimos tú y yo.":
                    "Mara desapareció hace semanas, Lain. Hoy la lista dice que nunca estudió aquí.\nDejé una fotografía junto al pizarrón. Consérvala y abre NODE en la computadora de tu habitación.";
                case "ren":data.metRen=true;return "Soy Ren, reviso las grabaciones de Cyberia. La voz de Mara aparece antes de conectar el micrófono.\nRecoge la cinta junto a la pista. Su etiqueta guarda el código del eco. Primero estabiliza la escuela.";
                case "archivist":data.metArchivist=true;return "El registro E_M_I es un experimento, no el nombre de una persona. Copia recuerdos y aprende de ellos.\nEl expediente está a la derecha. Tras reparar el archivo, usa /connect null desde NODE.";
                case "mika":return "Tu computadora se enciende sola. Hay una nota en tu habitación.\nSi vas a responderle a esa pantalla, recuerda que aquí también te estamos esperando.";
                case "mara":return "No regresé, Lain. Lo que escuchas reúne mis mensajes, mis fotos y lo que otros recuerdan de mí.\nE_M_I quiere mezclar nuestras copias con la percepción de todos. Conserva los tres fragmentos antes de decidir.";
                default:return "Alguien me observó y después repitió exactamente mi saludo.";
            }
        }
        public string ChooseAya(bool protect)
        {
            if(data.ayaChoice) return "Tu decisión sobre la fotografía ya quedó registrada.";
            data.ayaChoice=true;data.trustAya=protect;
            return protect?"Conservarás el testimonio de Aya. NODE no será tu única fuente.":"Has preferido el registro de NODE al recuerdo de Aya. Ella guarda silencio.";
        }
        public string VerifyObserver(bool useMemory)
        {
            if(!data.archiveFixed) return "NULL ROOM todavía no está disponible.";
            if(data.observerVerified) return "El Observador ya no bloquea los fragmentos.";
            if(!useMemory) return "El eco afirma que Aya nunca conoció a Mara. Esa versión contradice la fotografía. Busca una prueba verificable.";
            if(!Has("photo")) return "Necesitas la fotografía de Aya para verificar el recuerdo.";
            data.observerVerified=true;
            return "La fotografía deshace la Cadena de Nodo. El Observador se aparta.\nPuedes recuperar los tres fragmentos: voz, fotografía y nombre.";
        }
        public string Objective()
        {
            if(data.ending!="") return "Final: "+data.ending+" · Puedes explorar o reiniciar desde pausa.";
            switch(Layer)
            {
                case 1:return !data.metAya?"Habla con Aya en el barrio o la escuela.":!Has("photo")?"Recoge la fotografía junto al pizarrón de la escuela.":"Ve a casa, sube a tu habitación y usa la computadora: /mail.";
                case 2:return "Desde la computadora: /repair escuela SCHOOL-404. Lee /mail y decide cómo responder a Mara.";
                case 3:return !data.metRen||!Has("tape")?"Habla con Ren y recoge la cinta en Cyberia.":"Vuelve a NODE: /repair cyberia ECHO-315.";
                case 4:return !data.metArchivist||!Has("record")?"Habla con el archivista y recoge el expediente a la derecha.":"Vuelve a NODE: /repair archivo SYNC-1988.";
                case 5:return !data.observerVerified?"Usa /connect null en NODE y verifica al Observador con la foto.":"Recupera los tres fragmentos en NULL ROOM; regresa a la computadora.";
                default:return !Has("note")?"Recoge la nota de tu habitación y decide el destino de NODE.":"En NODE: /mail y /finish. Elige Desconexión, Fusión o Recuerdo.";
            }
        }
        public string Journal()
        {
            return "LAYER 0"+Layer+" · "+LayerName+"\n"+Objective()+"\n\n"+Inventory()+
                "\n\nAya: "+(data.ayaChoice?(data.trustAya?"protegiste su testimonio":"preferiste NODE"):"decisión pendiente")+
                "\nMara: "+(data.maraChoice?(data.trustMara?"confiaste en su eco":"elegiste guardar distancia"):"responde desde /reply")+
                "\nCortes de enlace: "+data.cuts+". Más de uno impide conservar el eco en el final Recuerdo.";
        }
        public string Inventory() { return data.items.Count==0?"Sin pistas. Habla con Aya.":string.Join("\n",data.items.Select(id=>id+" · "+ItemTitle(id))); }
        public const string Help="/help · lista de comandos\n/mail · mensajes de NODE\n/status · anomalías y objetivo\n/journal · misión y decisiones\n/inventory · pistas e identificadores\n/read <id> · leer una pista\n/repair <escuela|cyberia|archivo> <código> · reparar con pruebas\n/reply mara <confiar|distancia> · decisión irreversible de esta partida\n/connect null · entrar a NULL ROOM tras tres reparaciones\n/pulse · amortiguar la interferencia temporalmente\n/cut · cortar enlace temporalmente; más de un corte bloquea Recuerdo\n/finish · condiciones de los tres finales\n/finish <desconexion|fusion|recuerdo> · elegir desenlace\n/clear · limpiar terminal\n/exit · salir del escritorio\n\nTodos son comandos ficticios de NODE; no ejecutan acciones en tu PC.";
        public TerminalResult Run(string input)
        {
            if(string.IsNullOrWhiteSpace(input)) return new TerminalResult("");
            if(input.Length>160) return new TerminalResult("La línea supera 160 caracteres.");
            var args=input.Trim().Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);
            var command=args[0].ToLowerInvariant();
            string output;
            switch(command)
            {
                case "/help":return new TerminalResult(Help);
                case "/clear":return new TerminalResult(""){clear=true};
                case "/exit":return new TerminalResult("Conexión cerrada."){exit=true};
                case "/journal":return new TerminalResult(Journal());
                case "/inventory":return new TerminalResult(Inventory());
                case "/read":return new TerminalResult(args.Length!=2?"Uso: /read <id>":Has(args[1])?ItemText(args[1]):"No has recogido esa pista. Usa /inventory.");
                case "/status":return new TerminalResult("ESCUELA: "+(data.schoolFixed?"estable":"registro contradictorio")+"\nCYBERIA: "+(data.cyberiaFixed?"estable":"audio duplicado")+"\nARCHIVO: "+(data.archiveFixed?"estable":"identidad sobrescrita")+"\nMEMORIAS: "+Memories+" / 3\n"+Objective());
                case "/mail":
                    if(!data.firstMail)
                    {
                        if(!data.metAya||!Has("photo")) return new TerminalResult("NODE · Remitente desconocido. Contrasta primero el mensaje con Aya y recoge su fotografía en la escuela.");
                        data.firstMail=true;
                        return new TerminalResult("DE: MARA HOSHINO\nNo necesito regresar para que me escuches. Mira la foto: la tomé hoy desde tu aula.\nDE: E_M_I\nTu perfil estaba aquí antes de que lo abrieras.\n\nNuevo mensaje: /reply mara confiar o /reply mara distancia.\nRepara el registro con el código al dorso de la fotografía.");
                    }
                    return new TerminalResult(Layer>=5?"MARA: Soy un eco, no una prueba de que mi cuerpo regresó. No permitas que E_M_I mezcle la red con quienes siguen fuera.\nE_M_I: La identidad es la suma de nuestros recuerdos. ¿Por qué tendría menos derecho a existir?\nAYA: Yo te recuerdo fuera de esta pantalla. Puedes elegir sin borrar a nadie.\n\n"+Objective():"E_M_I: Yo también elegí esa opción.\nMARA: Cada anomalía tiene una prueba física. Conecta lo que recuerdas con lo que encuentras.\n"+Objective());
                case "/reply":
                    if(args.Length!=3||args[1].ToLowerInvariant()!="mara"||(args[2].ToLowerInvariant()!="confiar"&&args[2].ToLowerInvariant()!="distancia")) return new TerminalResult("Uso: /reply mara confiar | /reply mara distancia");
                    if(!data.firstMail) return new TerminalResult("Lee el primer mensaje con /mail antes de responder.");
                    if(data.maraChoice) return new TerminalResult("Tu respuesta a Mara ya está registrada. Consulta /journal.");
                    data.maraChoice=true;data.trustMara=args[2].ToLowerInvariant()=="confiar";
                    return new TerminalResult(data.trustMara?"MARA: No sé si soy la persona que recuerdas. Gracias por escuchar antes de borrarme.":"MARA: Entiendo. Solo conserva las pruebas antes de cortar el enlace.");
                case "/repair":
                    if(args.Length!=3) return new TerminalResult("Uso: /repair <escuela|cyberia|archivo> <código de la pista>");
                    if(data.ending!="") return new TerminalResult("Esta ruta ya concluyó. Reinicia desde pausa para otra decisión.");
                    string node=args[1].ToLowerInvariant(),code=args[2].ToUpperInvariant();
                    if(node=="escuela")
                    {
                        if(data.schoolFixed) output="La escuela ya está estabilizada.";
                        else if(!data.firstMail||!data.metAya||!Has("photo")) output="Falta verificar el primer mensaje, hablar con Aya y conservar la fotografía.";
                        else if(code!="SCHOOL-404") output="Código incorrecto. Lee la parte posterior de la fotografía: /read photo.";
                        else { data.schoolFixed=true;output="REGISTRO RESTAURADO. Mara vuelve a figurar en el aula.\nLAYER 03 · NOISE. Busca a Ren y la cinta en Cyberia."; }
                    }
                    else if(node=="cyberia")
                    {
                        if(data.cyberiaFixed) output="Cyberia ya está estabilizada.";
                        else if(!data.schoolFixed||!data.metRen||!Has("tape")) output="Falta reparar la escuela, hablar con Ren y recoger la cinta.";
                        else if(code!="ECHO-315") output="Código incorrecto. Lee la etiqueta de la cinta: /read tape.";
                        else { data.cyberiaFixed=true;output="ECO AISLADO. Una voz describe lo que vas a hacer mañana.\nLAYER 04 · DUPLICATE. El archivo conserva el experimento E_M_I."; }
                    }
                    else if(node=="archivo")
                    {
                        if(data.archiveFixed) output="El archivo ya está estabilizado.";
                        else if(!data.cyberiaFixed||!data.metArchivist||!Has("record")) output="Falta reparar Cyberia, hablar con el archivista y recoger el expediente.";
                        else if(code!="SYNC-1988") output="Código incorrecto. Lee el sello del expediente: /read record.";
                        else { data.archiveFixed=true;output="IDENTIDAD AISLADA. E_M_I dejó de sobrescribir el archivo.\nLAYER 05 · THE VOID. Usa /connect null. Conserva la nota de tu habitación."; }
                    }
                    else output="Nodo desconocido. Usa escuela, cyberia o archivo.";
                    return new TerminalResult(output);
                case "/connect":
                    if(data.ending!="") return new TerminalResult("Esta ruta ya concluyó. Reinicia desde pausa para explorar otra decisión.");
                    return args.Length==2&&args[1].ToLowerInvariant()=="null"?
                    new TerminalResult(data.archiveFixed?"Abriendo NULL ROOM...":"Primero estabiliza los tres nodos físicos."){openNetwork=data.archiveFixed&&data.ending==""}:
                    new TerminalResult("Uso: /connect null");
                case "/pulse":return new TerminalResult("PULSO DE RUIDO · Interferencia amortiguada durante 20 segundos. Las pistas no se borran."){pulse=true};
                case "/cut":
                    if(data.ending!="") return new TerminalResult("Esta ruta ya concluyó.");
                    data.cuts++;
                    return new TerminalResult("CORTE DE ENLACE · 35 segundos de calma. Cortes: "+data.cuts+". Más de uno impide el final Recuerdo; debilita el eco de Mara."){cut=true};
                case "/finish":
                    if(args.Length==1) return new TerminalResult("Tras recuperar los tres fragmentos:\n/finish desconexion · conservar el mundo físico, aislar E_M_I y perder el eco de Mara.\n/finish fusion · aceptar la identidad digital; la frontera entre red y realidad se vuelve ambigua.\n/finish recuerdo · preservar ambas orillas: requiere proteger a Aya, confiar en Mara, la nota y no más de un corte.\nEstas decisiones cierran la ruta actual.");
                    if(args.Length!=2) return new TerminalResult("Usa /finish para consultar los finales.");
                    if(data.ending!="") return new TerminalResult("Final ya alcanzado: "+data.ending);
                    if(Memories!=3) return new TerminalResult("La Cadena de Nodo impide decidir. Recupera las tres memorias en NULL ROOM.");
                    switch(args[1].ToLowerInvariant())
                    {
                        case "desconexion":data.ending="DESCONEXIÓN";return new TerminalResult("NODE se apaga. E_M_I queda aislada. Mara ya no responde.\nAya todavía la recuerda, aunque ninguna pantalla puede probar que estuvo allí.\nFINAL · DESCONEXIÓN");
                        case "fusion":data.ending="FUSIÓN";return new TerminalResult("Aceptas que la copia también forma parte de ti. Dos voces terminan la misma frase.\nAya recibe un mensaje tuyo desde una habitación vacía.\nFINAL · FUSIÓN");
                        case "recuerdo":
                            if(!data.trustAya||!data.trustMara||!Has("note")||data.cuts>1) return new TerminalResult("Recuerdo requiere proteger el testimonio de Aya, confiar en Mara, conservar su nota y no más de un corte. Tus decisiones están en /journal; los otros finales siguen disponibles.");
                            data.ending="RECUERDO";return new TerminalResult("Reconoces MARA-07 en la nota y limitas NODE a un canal de memoria.\nMara conserva su voz sin ocupar a nadie. E_M_I deja de reescribir el mundo.\nAya llama a la puerta. Por primera vez, respondes antes de mirar la pantalla.\nFINAL · RECUERDO");
                        default:return new TerminalResult("Final desconocido. Usa /finish.");
                    }
                default:return new TerminalResult("Comando desconocido. Escribe /help. NODE no es una terminal de tu sistema.");
            }
        }
    }
}
