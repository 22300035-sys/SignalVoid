using System;
using System.Collections.Generic;
using UnityEngine;

namespace SignalVoid
{
    public sealed partial class SignalVoidGame
    {
        const string SaveKey="SignalVoid.Story.v1";
        StoryProgress story=new StoryProgress();
        bool computer,journalOpen;
        string pendingChoice="",terminalInput="",notice="";
        readonly List<string> terminalLines=new List<string>();
        Vector2 terminalScroll,journalScroll;
        float noticeUntil,nextNoise,quietUntil;
        bool focusTerminal;
        GUIStyle terminalStyle,inputStyle;
        Font terminalFont;
        static bool ReviewSession { get { return Array.IndexOf(Environment.GetCommandLineArgs(),"--signalvoid-review")>=0; } }
        sealed class CorruptionMark
        {
            public SpriteRenderer renderer; public string node; public Vector3 home;
        }
        readonly List<CorruptionMark> corruptionMarks=new List<CorruptionMark>();
        void InitializeStory()
        {
            if(Application.isPlaying && !ReviewSession && PlayerPrefs.HasKey(SaveKey))
            {
                try
                {
                    var saved=JsonUtility.FromJson<StoryData>(PlayerPrefs.GetString(SaveKey));
                    if(saved!=null && saved.version==1) story=new StoryProgress(saved);
                }
                catch(ArgumentException) { notice="No se pudo leer el progreso; se inició una sesión nueva.";noticeUntil=Time.unscaledTime+8; }
            }
            nextNoise=Time.time+18;
        }
        void SaveStory()
        {
            if(!Application.isPlaying || ReviewSession || story==null) return;
            PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(story.data));
            PlayerPrefs.Save();
        }
        void ResetStory()
        {
            story=new StoryProgress();pendingChoice="";computer=false;journalOpen=false;
            quietUntil=0;nextNoise=Time.time+18;terminalLines.Clear();notice="";
            if(Application.isPlaying && !ReviewSession) { PlayerPrefs.DeleteKey(SaveKey);PlayerPrefs.Save(); }
        }
        void BeginStory()
        {
            title=false;
            if(story.data.items.Count>0) Say("Lain","Mi investigación sigue guardada. El cuaderno conserva las pistas y las decisiones.",story.Objective());
            else Say("Lain","La ciudad guarda silencio. Una cuenta de Mara me ha enviado un mensaje.","Aya está junto al cruce. Quizá recuerde qué pasó con Mara.");
        }
        void TalkTo(string id,string displayName)
        {
            Say(displayName,story.Meet(id).Split('\n'));
            if(id=="aya" && !story.data.ayaChoice) pendingChoice="aya";
            SaveStory();
        }
        void Choose(bool first)
        {
            var result=pendingChoice=="aya"?story.ChooseAya(first):story.VerifyObserver(first);
            pendingChoice="";Say("Lain",result.Split('\n'));SaveStory();
        }
        void DrawChoice()
        {
            GUI.Box(new Rect(95,485,1090,205),"");
            GUI.Label(new Rect(125,505,1030,48),pendingChoice=="aya"?"Aya: ¿Vas a creerle a la pantalla o a lo que vivimos juntas?":"El Observador: Aya jamás conoció a Mara. ¿Qué prueba tienes?",text);
            string a=pendingChoice=="aya"?"Conservar la fotografía y proteger su testimonio":"Contrastar el recuerdo con la fotografía de Aya";
            string b=pendingChoice=="aya"?"Confiar primero en el registro de NODE":"Aceptar la versión del eco";
            if(GUI.Button(new Rect(125,560,1030,48),a)) Choose(true);
            if(GUI.Button(new Rect(125,620,1030,48),b)) Choose(false);
        }
        void Pickup(string id,Vector2 at)
        {
            if(story.Has(id)) return;
            var go=Block("Pista · "+id,at,new Vector2(.48f,.36f),new Color(.82f,.76f,.56f),3);
            var label=Label(StoryProgress.ItemTitle(id)+" [E]",at+Vector2.up*.65f,.09f);
            Target target=null;
            target=new Target("Recoger "+StoryProgress.ItemTitle(id),at,()=>
            {
                var result=story.Collect(id);
                if(story.Has(id)) { go.SetActive(false);label.SetActive(false);targets.Remove(target); }
                Say("Pista",result.Split('\n'));SaveStory();
            },false,1.15f);
            targets.Add(target);
        }
        void AddNarrativeObjects()
        {
            corruptionMarks.Clear();
            switch(place)
            {
                case Place.Town:
                    MarkCorruption("escuela",new Vector2(7,4));
                    MarkCorruption("cyberia",new Vector2(8,-4));
                    MarkCorruption("archivo",new Vector2(-8,-4));
                    Label("ESTACIÓN / TRAYECTO A CASA",new Vector2(0,6),.085f);
                    break;
                case Place.HomeUpper:
                    Pickup("note",new Vector2(-2.8f,-2.2f));
                    Label("NODE · COMPUTADORA [E]",new Vector2(-1,1.25f),.085f);
                    break;
                case Place.School:
                    Npc("Aya","Alice_Mizuki",new Vector2(-6,-1.5f),()=>TalkTo("aya","Aya"));
                    Pickup("photo",new Vector2(-5,2.5f));
                    MarkCorruption("escuela",new Vector2(0,2.9f));
                    Label(story.data.schoolFixed?"MARA HOSHINO · PRESENTE":"M_R_ / ALUMNA NO ENCONTRADA",new Vector2(0,3.25f),.075f);
                    break;
                case Place.Cyberia:
                    Pickup("tape",new Vector2(4,-.6f));
                    MarkCorruption("cyberia",new Vector2(4,2.8f));break;
                case Place.Archive:
                    Npc("Archivista","Yasuo_Iwakura",new Vector2(-4,-.5f),()=>TalkTo("archivist","Archivista"));
                    Pickup("record",new Vector2(5,-.3f));
                    MarkCorruption("archivo",new Vector2(-1,2.5f));break;
                case Place.NullRoom:
                    Npc("Observador","Hombres_de_Negro",new Vector2(0,.2f),()=>
                    {
                        if(story.data.observerVerified) Say("Observador","Las pruebas físicas siguen contradiciendo mi versión. Recupera los fragmentos.");
                        else { Say("Observador","Aya nunca la conoció. Mara es solo una cuenta vacía.\n¿Por qué confiar en una fotografía?".Split('\n'));pendingChoice="observer"; }
                    });
                    Pickup("memory_voice",new Vector2(-5,2));
                    Pickup("memory_photo",new Vector2(0,3.2f));
                    Pickup("memory_name",new Vector2(5,2));
                    Npc("Mara","Chisa_Yomoda",new Vector2(-5,-1),()=>TalkTo("mara","Mara"));
                    break;
            }
        }
        void BuildNullRoom()
        {
            Label("NULL ROOM / MEMORIA NO VERIFICADA",new Vector2(0,4),.12f);
            for(int i=-6;i<=6;i+=3)
            {
                Block("Ventana de memoria",new Vector2(i,2.7f),new Vector2(2,1.2f),new Color(.05f,.14f,.2f),-40);
                Block("Línea de enlace",new Vector2(i,0),new Vector2(.035f,6),new Color(.1f,.32f,.4f),-70);
            }
            TravelPoint("Desconectar y volver a la habitación",new Vector2(0,-3.5f),()=>BuildZone(Place.HomeUpper,new Vector2(-1,.4f)));
        }
        void OpenComputer()
        {
            computer=true;terminalInput="";focusTerminal=true;pendingChoice="";
            if(terminalLines.Count==0)
            {
                terminalLines.Add("NODE / PERSONAL DESKTOP   [canal personal]");
                terminalLines.Add(story.Layer>=4?"Usuario: USER / Lain   ·   E_M_I: Experimento de Memoria Integrada":"Usuario: Lain   ·   remitente: UNKNOWN   ·   enlace pendiente de verificar");
                terminalLines.Add("Tienes un mensaje de un remitente desaparecido. /mail");
                terminalLines.Add("Escribe /help para ver todos los comandos. Esc o /exit para volver.");
            }
            terminalScroll.y=float.MaxValue;
        }
        void ExecuteTerminal()
        {
            if(string.IsNullOrWhiteSpace(terminalInput)) return;
            string command=terminalInput;terminalInput="";
            var result=story.Run(command);
            if(result.clear) terminalLines.Clear();
            else { terminalLines.Add("lain@node:~$ "+command);terminalLines.Add(result.text); }
            while(terminalLines.Count>90) terminalLines.RemoveAt(0);
            if(result.pulse) quietUntil=Time.time+20;
            if(result.cut) quietUntil=Time.time+35;
            if(result.openNetwork) { computer=false;BuildZone(Place.NullRoom,new Vector2(0,-2)); }
            if(result.exit) computer=false;
            focusTerminal=true;terminalScroll.y=float.MaxValue;SaveStory();
        }
        static void Panel(Rect rect,Color color)
        {
            var previous=GUI.color;GUI.color=color;GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=previous;
        }
        void DrawDesktop()
        {
            Panel(new Rect(0,0,1280,720),new Color(.035f,.055f,.1f));
            for(int y=0;y<720;y+=4) Panel(new Rect(0,y,1280,1),new Color(.08f,.15f,.18f,.23f));
            GUI.Label(new Rect(58,35,850,55),"NODE / PERSONAL DESKTOP",heading);
            GUI.Label(new Rect(60,88,1050,38),"LAYER 0"+story.Layer+" · "+story.LayerName+"   |   MARA HOSHINO / último contacto desconocido",small);
            Panel(new Rect(54,135,1172,520),new Color(.01f,.018f,.025f));
            Panel(new Rect(54,135,1172,42),new Color(.1f,.17f,.23f));
            GUI.Label(new Rect(73,144,900,30),"Terminal NODE · /help · Canal personal",small);
            if(GUI.Button(new Rect(1130,141,85,30),"Cerrar")) computer=false;
            if(terminalStyle==null)
            {
                terminalFont=Font.CreateDynamicFontFromOSFont("Consolas",19);
                terminalStyle=new GUIStyle(text){font=terminalFont!=null?terminalFont:font,fontSize=19,richText=false};
                terminalStyle.normal.textColor=new Color(.56f,.88f,.79f);
                inputStyle=new GUIStyle(GUI.skin.textField){font=terminalStyle.font,fontSize=20,padding=new RectOffset(10,10,8,6)};
            }
            GUILayout.BeginArea(new Rect(73,190,1134,382));
            terminalScroll=GUILayout.BeginScrollView(terminalScroll);
            foreach(var item in terminalLines) GUILayout.Label(item,terminalStyle);
            GUILayout.EndScrollView();GUILayout.EndArea();
            GUI.Label(new Rect(73,597,170,34),"lain@node:~$",terminalStyle);
            GUI.SetNextControlName("node-command");
            terminalInput=GUI.TextField(new Rect(235,589,842,47),terminalInput,160,inputStyle);
            if(focusTerminal && Event.current.type==EventType.Repaint) { GUI.FocusControl("node-command");focusTerminal=false; }
            if(GUI.Button(new Rect(1090,589,113,47),"Ejecutar")) ExecuteTerminal();
            if(Event.current.type==EventType.KeyDown && (Event.current.keyCode==KeyCode.Return || Event.current.keyCode==KeyCode.KeypadEnter))
            { ExecuteTerminal();Event.current.Use(); }
            Panel(new Rect(0,680,1280,40),new Color(.08f,.12f,.17f));
            GUI.Label(new Rect(25,687,1200,28),"NODE   |   terminal   |   progreso guardado   |   Esc: volver a la habitación   |   ¿Quién está al otro lado?",small);
        }
        void DrawJournal()
        {
            Panel(new Rect(65,45,1150,630),new Color(.045f,.07f,.105f));
            GUI.Label(new Rect(95,62,950,55),"PISTAS / CUADERNO DE LAIN",heading);
            if(GUI.Button(new Rect(1090,68,95,38),"Cerrar")) journalOpen=false;
            GUILayout.BeginArea(new Rect(100,135,1080,500));journalScroll=GUILayout.BeginScrollView(journalScroll);
            GUILayout.Label(story.Journal(),text);
            foreach(var id in story.data.items) { GUILayout.Space(15);GUILayout.Label(StoryProgress.ItemTitle(id),text);GUILayout.Label(StoryProgress.ItemText(id),small); }
            GUILayout.EndScrollView();GUILayout.EndArea();
        }
        void MarkCorruption(string node,Vector2 at)
        {
            for(int i=0;i<4;i++)
            {
                var go=Block("Fragmento corrupto · "+node,at+new Vector2((i%2)*.28f-.3f,i*.16f),new Vector2(1.1f,.075f),new Color(.5f,.4f,.85f,.6f),8);
                corruptionMarks.Add(new CorruptionMark{renderer=go.GetComponent<SpriteRenderer>(),node=node,home=go.transform.position});
            }
        }
        bool NodeFixed(string node) { return node=="escuela"?story.data.schoolFixed:node=="cyberia"?story.data.cyberiaFixed:story.data.archiveFixed; }
        void TickNarrative()
        {
            foreach(var mark in corruptionMarks)
            {
                if(mark.renderer==null) continue;
                mark.renderer.enabled=!NodeFixed(mark.node) && quietUntil<Time.time && story.data.ending!="RECUERDO" && story.data.ending!="DESCONEXIÓN";
                mark.renderer.transform.position=mark.home+Vector3.right*(Mathf.Sin(Time.time*2+mark.home.y)*.09f);
            }
            if(Time.time<nextNoise || quietUntil>Time.time || story.data.ending=="RECUERDO" || story.data.ending=="DESCONEXIÓN") return;
            nextNoise=Time.time+24;
            if(story.data.schoolFixed && story.data.cyberiaFixed && story.data.archiveFixed && place!=Place.NullRoom) return;
            string[] events={"NODE: un perfil escribió antes de que pensaras la respuesta.","E_M_I: yo también elegí esa opción.","El reloj del aula y tu reloj difieren en tres minutos.","Una voz repitió tu saludo desde una calle vacía.","MARA: no borres las pruebas. Regresa a tu computadora."};
            notice=events[(Mathf.FloorToInt(Time.time/24))%events.Length];noticeUntil=Time.unscaledTime+5;
        }
        void DrawCorruption()
        {
            if(Time.unscaledTime<noticeUntil)
            {
                Panel(new Rect(180,155,920,48),new Color(.06f,.09f,.15f,.94f));
                GUI.Label(new Rect(195,163,890,35),notice,small);
                // Gentle broken scan-lines, never full-screen flashes or forced controls.
                for(int i=0;i<3;i++) Panel(new Rect(80+i*330,230+i*107,220,2),new Color(.3f,.75f,.8f,.18f));
            }
            if(story.Layer>=4 && story.data.ending=="" && Mathf.Sin(Time.time*.4f)>.9f)
                GUI.Label(new Rect(1050,90,200,35),"USER / L_A_I_N",small);
        }
    }
}
