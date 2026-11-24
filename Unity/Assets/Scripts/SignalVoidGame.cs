using System;
using System.Collections.Generic;
using UnityEngine;

namespace SignalVoid
{
    // All world coordinates are in tiles. Original art is sliced at runtime, never altered.
    public sealed partial class SignalVoidGame : MonoBehaviour
    {
        sealed class Target
        {
            public string name; public Vector2 position; public Action action;
            public bool automatic; public float radius;
            public Target(string n, Vector2 p, Action a, bool automatic=false, float radius=1.55f)
            { name=n; position=p; action=a; this.automatic=automatic; this.radius=radius; }
        }
        enum Place { Town, HomeGround, HomeUpper, School, Cyberia, Archive, NullRoom }
        readonly List<Rect> walls = new List<Rect>();
        readonly List<Target> targets = new List<Target>();
        readonly Dictionary<string, Sprite[]> sheets = new Dictionary<string, Sprite[]>();
        readonly HashSet<Place> visited = new HashSet<Place>();
        readonly Queue<string> dialogue = new Queue<string>();
        Transform world, player;
        SpriteRenderer actor;
        Camera view;
        Sprite pixel;
        Font font;
        string line="", speaker="", zone="Barrio residencial";
        bool title=true, paused, inside;
        Place place;
        Vector2 townReturn = new Vector2(0,-3);
        float travelReadyAt;
        Vector2 movement;
        int direction, frame;
        float animationTime;
        GUIStyle text, heading, small;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (FindFirstObjectByType<SignalVoidGame>() == null)
                new GameObject("Signal Void — runtime").AddComponent<SignalVoidGame>();
        }
        void Awake()
        {
            Application.targetFrameRate=60;
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var texture=new Texture2D(1,1); texture.SetPixel(0,0,Color.white); texture.Apply();
            pixel=Sprite.Create(texture,new Rect(0,0,1,1),Vector2.one*.5f,1);
            var cameraObject=new GameObject("Follow camera"); view=cameraObject.AddComponent<Camera>();
            view.orthographic=true; view.orthographicSize=5.6f; view.backgroundColor=new Color(.035f,.05f,.09f);
            view.clearFlags=CameraClearFlags.SolidColor;
            view.transform.position=new Vector3(0,0,-10);
            InitializeStory();
            BuildZone(story.Layer>1?Place.HomeUpper:Place.Town,story.Layer>1?new Vector2(0,-2):new Vector2(0,-3));
        }
        Sprite[] Sheet(string name)
        {
            if(sheets.TryGetValue(name,out var sprites)) return sprites;
            var texture=Resources.Load<Texture2D>("Characters/"+name);
            if(texture==null) throw new InvalidOperationException("Missing original sprite sheet: "+name);
            texture.filterMode=FilterMode.Point;
            sprites=new Sprite[16];
            for(int row=0;row<4;row++) for(int col=0;col<4;col++)
                sprites[row*4+col]=Sprite.Create(texture,new Rect(col*128,(3-row)*128,128,128),new Vector2(.5f,.12f),96);
            sheets.Add(name,sprites); return sprites;
        }
        GameObject Block(string name, Vector2 at, Vector2 size, Color color, int order=0, bool solid=false)
        {
            var go=new GameObject(name); go.transform.SetParent(world); go.transform.position=at;
            go.transform.localScale=new Vector3(size.x,size.y,1);
            var sr=go.AddComponent<SpriteRenderer>(); sr.sprite=pixel; sr.color=color; sr.sortingOrder=order;
            if(solid) { go.AddComponent<BoxCollider2D>(); walls.Add(new Rect(at-size*.5f,size)); }
            return go;
        }
        GameObject Label(string value, Vector2 at, float size=.14f)
        {
            var go=new GameObject(value); go.transform.SetParent(world); go.transform.position=new Vector3(at.x,at.y,-.1f);
            var tm=go.AddComponent<TextMesh>(); tm.text=value; tm.font=font; tm.fontSize=48; tm.characterSize=size*.8f;
            tm.anchor=TextAnchor.MiddleCenter; tm.color=new Color(.64f,.9f,.95f);
            var renderer=go.GetComponent<MeshRenderer>(); renderer.material=font.material; renderer.sortingOrder=30;
            return go;
        }
        void Building(string name, Vector2 at, Vector2 size)
        {
            Block(name,at,size,new Color(.13f,.19f,.28f),4,true);
            Block("Roof",at+Vector2.up*size.y*.33f,new Vector2(size.x+.2f,size.y*.4f),new Color(.22f,.29f,.4f),5);
            for(float x=-size.x*.32f;x<size.x*.4f;x+=.9f)
                Block("Lit window",at+new Vector2(x,0),new Vector2(.35f,.45f),new Color(.49f,.73f,.74f),6);
            Block("Door",at+Vector2.down*(size.y*.5f-.25f),new Vector2(.65f,.5f),new Color(.06f,.08f,.14f),6);
            Label(name,at+Vector2.up*(size.y*.5f+.4f));
        }
        void Npc(string name,string sheet,Vector2 at,Action talk)
        {
            var go=new GameObject(name); go.transform.SetParent(world); go.transform.position=at;
            var sr=go.AddComponent<SpriteRenderer>(); sr.sprite=Sheet(sheet)[0]; sr.sortingOrder=10-Mathf.RoundToInt(at.y*10);
            walls.Add(new Rect(at-new Vector2(.22f,.1f),new Vector2(.44f,.3f)));
            var collider=go.AddComponent<BoxCollider2D>(); collider.size=new Vector2(.44f,.3f); collider.offset=new Vector2(0,.05f);
            targets.Add(new Target(name,at,talk)); Label(name,at+Vector2.up*1.45f,.11f);
        }
        static void Release(UnityEngine.Object value)
        {
            if(Application.isPlaying) Destroy(value); else DestroyImmediate(value);
        }
        static void RemoveWorld(GameObject value)
        {
            value.SetActive(false);
            Release(value);
        }
        void BuildZone(Place destination, Vector2 spawn)
        {
            if(world!=null) RemoveWorld(world.gameObject);
            walls.Clear(); targets.Clear(); place=destination; inside=place!=Place.Town;
            zone=place==Place.Town?"Barrio residencial":place==Place.HomeGround?"Casa Iwakura · Planta baja":
                place==Place.HomeUpper?"Casa Iwakura · Segunda planta":place==Place.School?"Escuela":place==Place.Cyberia?"Cyberia":place==Place.Archive?"Archivo":"NODE · NULL ROOM";
            if(inside && place!=Place.HomeUpper && place!=Place.NullRoom) visited.Add(place);
            world=new GameObject(zone).transform;
            if(place==Place.Town) BuildTown();
            else
            {
                RoomFloor(place==Place.HomeGround || place==Place.HomeUpper ? new Color(.36f,.27f,.23f) : new Color(.14f,.2f,.27f));
                if(place==Place.HomeGround) BuildHomeGround();
                else if(place==Place.HomeUpper) BuildHomeUpper();
                else if(place==Place.School) BuildSchool();
                else if(place==Place.Cyberia) BuildCyberia();
                else if(place==Place.Archive) BuildArchive();
                else BuildNullRoom();
                if(place!=Place.HomeUpper && place!=Place.NullRoom)
                    TravelPoint("Volver al barrio",new Vector2(0,-3.5f),()=>BuildZone(Place.Town,townReturn));
                Border(8,5);
            }
            DressWorld();
            AddNarrativeObjects();
            var p=new GameObject("Lain"); p.transform.SetParent(world); player=p.transform;
            player.position=spawn;
            actor=p.AddComponent<SpriteRenderer>(); actor.sprite=Sheet("Lain_Iwakura")[0];
            var feet=p.AddComponent<BoxCollider2D>(); feet.size=new Vector2(.36f,.28f); feet.offset=new Vector2(0,.05f);
            direction=0; frame=0; movement=Vector2.zero; animationTime=0;
            // Spawn outside transport pads, and debounce travel after changing rooms.
            travelReadyAt=Time.unscaledTime+.7f;
            Follow(true);
        }
        void BuildTown()
        {
            for(int y=-9;y<=9;y++) for(int x=-14;x<=14;x++)
            {
                bool road=Mathf.Abs(x)<=2 || Mathf.Abs(y)<=1;
                float v=((x+y)&1)==0?.015f:0;
                Block("Ground",new Vector2(x,y),Vector2.one,road?new Color(.16f+v,.2f+v,.27f+v):new Color(.12f+v,.23f+v,.23f+v),-100);
            }
            for(int y=-8;y<9;y+=2) Block("Road marking",new Vector2(0,y),new Vector2(.08f,.7f),new Color(.54f,.57f,.48f),-90);
            Building("CASA IWAKURA",new Vector2(-7,5),new Vector2(5,3));
            Building("ESCUELA",new Vector2(7,5),new Vector2(5,3));
            Building("CYBERIA",new Vector2(8,-5),new Vector2(5,3));
            Building("ARCHIVO",new Vector2(-8,-5),new Vector2(4,3));
            for(int x=-12;x<=12;x+=3)
            {
                Block("Planter",new Vector2(x,8),new Vector2(.8f,.8f),new Color(.12f,.38f,.3f),3,true);
                Block("Planter",new Vector2(x,-8),new Vector2(.8f,.8f),new Color(.12f,.38f,.3f),3,true);
            }
            Npc("Aya","Alice_Mizuki",new Vector2(-3,2),()=>TalkTo("aya","Aya"));
            Npc("Ren","Taro_Cyberia",new Vector2(5,2),()=>TalkTo("ren","Ren"));
            Destination("Casa",new Vector2(-11,0),Place.HomeGround);
            Destination("Escuela",new Vector2(11,0),Place.School);
            Destination("Cyberia",new Vector2(2,-7),Place.Cyberia);
            Destination("Archivo",new Vector2(-2,7),Place.Archive);
            Border(15,10);
        }
        void Destination(string name,Vector2 at,Place destination)
        {
            TravelPoint("Viajar a "+name,at,()=>
            {
                townReturn=at+Vector2.down*1.4f;
                BuildZone(destination,new Vector2(0,-2));
            });
        }
        void TravelPoint(string name,Vector2 at,Action travel)
        {
            var c=new Color(.3f,.8f,.86f);
            Block(name+" · punto",at,new Vector2(1.15f,.85f),new Color(.08f,.32f,.4f),-70);
            Block("Marca de viaje",at,new Vector2(.65f,.08f),c,-65);
            Block("Marca de viaje",at,new Vector2(.08f,.55f),c,-65);
            Label(name,at+Vector2.up*.9f,.1f);
            targets.Add(new Target(name,at,travel,true,.6f));
        }
        void RoomFloor(Color color)
        {
            for(int y=-4;y<=4;y++) for(int x=-7;x<=7;x++)
                Block("Interior floor",new Vector2(x,y),Vector2.one,color*(((x+y)&1)==0?1f:1.08f),-100);
        }
        void Furniture(string name,Vector2 at,Vector2 size,Color color)
        {
            Block(name,at,size,color,4,true);
        }
        void Staircase(bool upstairs)
        {
            var at=new Vector2(5,1.5f);
            Block("Escalera · base",at,new Vector2(1.8f,3.2f),new Color(.16f,.12f,.13f),-20);
            for(int step=0;step<9;step++)
                Block("Escalón "+(step+1),new Vector2(5,.15f+step*.32f),new Vector2(1.45f,.24f),new Color(.58f-step*.025f,.45f-step*.02f,.32f-step*.015f),-15);
            Furniture("Barandal izquierdo",new Vector2(4.12f,1.5f),new Vector2(.12f,3.2f),new Color(.3f,.2f,.16f));
            Furniture("Barandal derecho",new Vector2(5.88f,1.5f),new Vector2(.12f,3.2f),new Color(.3f,.2f,.16f));
            var end=new Vector2(5,2.85f);
            var label=upstairs?"Bajar a planta baja":"Subir a segunda planta";
            Block("Punto de interacción · escalera",end,new Vector2(.6f,.12f),Color.cyan,-10);
            Label(label+" [E]",end+Vector2.up*.65f,.095f);
            targets.Add(new Target(label,end,()=>BuildZone(upstairs?Place.HomeGround:Place.HomeUpper,new Vector2(5,.05f)),false,.8f));
        }
        void BuildHomeGround()
        {
            Label("SALA",new Vector2(-4,3.8f));
            Furniture("Sofá",new Vector2(-4,1.7f),new Vector2(3,1),new Color(.27f,.4f,.4f));
            Furniture("Mesa de sala",new Vector2(-4,-.1f),new Vector2(1.6f,.8f),new Color(.5f,.34f,.24f));
            Furniture("Cocina",new Vector2(.5f,3.5f),new Vector2(3,1),new Color(.65f,.65f,.57f));
            Furniture("Mesa comedor",new Vector2(.5f,.8f),new Vector2(1.7f,1),new Color(.5f,.34f,.24f));
            targets.Add(new Target("Examinar la casa",new Vector2(-4,-1.2f),()=>Say("Lain","Estoy en casa. La sala y la cocina están abajo.","Mi habitación está en la segunda planta. La escalera está a la derecha.")));
            Label("Examinar [E]",new Vector2(-4,-1.4f),.1f);
            Npc("Mika","Mika_Iwakura",new Vector2(-6,-2),()=>TalkTo("mika","Mika"));
            Staircase(false);
        }
        void BuildHomeUpper()
        {
            Label("HABITACIÓN DE LAIN",new Vector2(-3,3.8f));
            Furniture("Cama de Lain",new Vector2(-5,2.2f),new Vector2(2,2.3f),new Color(.39f,.47f,.65f));
            Block("Almohada",new Vector2(-5,2.9f),new Vector2(1.6f,.45f),new Color(.8f,.84f,.84f),5);
            Furniture("Escritorio",new Vector2(-1,2.8f),new Vector2(2,1),new Color(.4f,.27f,.21f));
            Block("Pantalla",new Vector2(-1,3),new Vector2(.65f,.45f),new Color(.24f,.75f,.78f),6);
            targets.Add(new Target("Usar computadora · NODE",new Vector2(-1,1.7f),OpenComputer));
            Furniture("Armario",new Vector2(-5,-2.5f),new Vector2(2.5f,1),new Color(.38f,.25f,.2f));
            Furniture("Separación del descanso",new Vector2(2,2),new Vector2(.2f,3.5f),new Color(.23f,.19f,.2f));
            Staircase(true);
        }
        void BuildSchool()
        {
            Label("ESCUELA · AULA",new Vector2(0,3.8f));
            Furniture("Pizarrón",new Vector2(0,3),new Vector2(4.5f,.6f),new Color(.12f,.33f,.27f));
            for(int row=0;row<2;row++) for(int col=0;col<3;col++)
                Furniture("Pupitre",new Vector2(-4+col*3,1-row*2),new Vector2(1.3f,.65f),new Color(.54f,.4f,.27f));
            targets.Add(new Target("Leer el pizarrón",new Vector2(0,2.1f),()=>Say("Lain","El horario de clases está escrito en el pizarrón. El aula está en silencio.")));
        }
        void BuildCyberia()
        {
            Label("CYBERIA",new Vector2(0,3.8f));
            Furniture("Barra",new Vector2(-4,2),new Vector2(4,1),new Color(.3f,.2f,.4f));
            Furniture("Cabina de música",new Vector2(4,2.8f),new Vector2(2.5f,1),new Color(.25f,.3f,.48f));
            Block("Pista",new Vector2(1,-.5f),new Vector2(4,2.5f),new Color(.22f,.14f,.31f),-80);
            Npc("Ren","Taro_Cyberia",new Vector2(-3,0),()=>TalkTo("ren","Ren"));
        }
        void BuildArchive()
        {
            Label("ARCHIVO",new Vector2(0,3.8f));
            for(int col=0;col<3;col++)
                Furniture("Estantería",new Vector2(-5+col*4,2.5f),new Vector2(2.2f,1.3f),new Color(.35f,.27f,.23f));
            targets.Add(new Target("Consultar archivo",new Vector2(-1,1.2f),()=>Say("Registro","E_M_I: Experimento de Memoria Integrada. El expediente original está a la derecha.")));
            Label("Consultar [E]",new Vector2(-1,1.2f),.1f);
        }
        void Border(float x,float y)
        {
            Color c=new Color(.07f,.12f,.18f);
            Block("North boundary",new Vector2(0,y),new Vector2(x*2+1,1),c,0,true);
            Block("South boundary",new Vector2(0,-y),new Vector2(x*2+1,1),c,0,true);
            Block("West boundary",new Vector2(-x,0),new Vector2(1,y*2),c,0,true);
            Block("East boundary",new Vector2(x,0),new Vector2(1,y*2),c,0,true);
        }
        void Say(string who,params string[] lines)
        {
            speaker=who; dialogue.Clear(); foreach(var s in lines) dialogue.Enqueue(s); Advance();
        }
        void Advance() { line=dialogue.Count>0?dialogue.Dequeue():""; }
        Target Nearest()
        {
            Target best=null; float distance=float.MaxValue;
            foreach(var t in targets) { float d=Vector2.Distance(player.position,t.position); if(!t.automatic && d<t.radius && d<distance) { best=t; distance=d; } }
            return best;
        }
        bool CanStand(Vector2 at)
        {
            Rect feet=new Rect(at+new Vector2(-.18f,-.09f),new Vector2(.36f,.28f));
            foreach(var wall in walls) if(wall.Overlaps(feet)) return false;
            return true;
        }
        void Update()
        {
            if(computer) { if(Input.GetKeyDown(KeyCode.Escape)) computer=false; return; }
            if(!title && Input.GetKeyDown(KeyCode.J)) journalOpen=!journalOpen;
            if(journalOpen) { if(Input.GetKeyDown(KeyCode.Escape)) journalOpen=false; return; }
            if(pendingChoice!="" && line=="") return;
            bool confirm=Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.Return);
            if(title) { if(confirm) BeginStory(); return; }
            if(Input.GetKeyDown(KeyCode.Escape)) { if(line!="") { line=""; dialogue.Clear(); } else paused=!paused; }
            if(paused) return;
            TickNarrative();
            if(line!="") { if(confirm) Advance(); return; }
            if(Time.unscaledTime>=travelReadyAt)
            {
                foreach(var target in targets)
                    if(target.automatic && Vector2.Distance(player.position,target.position)<target.radius)
                    { target.action(); return; }
            }
            if(confirm) { var target=Nearest(); if(target!=null) { target.action(); return; } }
            float x=(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0);
            float y=(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow)?1:0)-(Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow)?1:0);
            movement=new Vector2(x,y).normalized;
            if(movement.sqrMagnitude>0)
            {
                direction=Mathf.Abs(x)>Mathf.Abs(y)?(x<0?1:2):(y>0?3:0);
                animationTime+=Time.deltaTime; frame=(int)(animationTime*5)%4;
                Vector2 delta=movement*3.2f*Mathf.Min(Time.deltaTime,.05f);
                Vector2 pos=player.position;
                if(CanStand(pos+new Vector2(delta.x,0))) pos.x+=delta.x;
                if(CanStand(pos+new Vector2(0,delta.y))) pos.y+=delta.y;
                player.position=pos;
            }
            else { frame=0; animationTime=0; }
            actor.sprite=Sheet("Lain_Iwakura")[direction*4+frame];
            actor.sortingOrder=10-Mathf.RoundToInt(player.position.y*10);
        }
        void LateUpdate() { if(player!=null) Follow(false); }
        void Follow(bool snap)
        {
            float halfWidth=view.orthographicSize*view.aspect;
            float limitX=inside?8:15, limitY=inside?5:10;
            Vector3 goal=new Vector3(Mathf.Clamp(player.position.x,-Mathf.Max(0,limitX-halfWidth),Mathf.Max(0,limitX-halfWidth)),Mathf.Clamp(player.position.y,-Mathf.Max(0,limitY-view.orthographicSize),Mathf.Max(0,limitY-view.orthographicSize)),-10);
            view.transform.position=snap?goal:Vector3.Lerp(view.transform.position,goal,1-Mathf.Exp(-8*Time.deltaTime));
        }
        void OnGUI()
        {
            if(text==null)
            {
                text=new GUIStyle(GUI.skin.label){font=font,fontSize=22,wordWrap=true}; text.normal.textColor=new Color(.8f,.94f,.96f);
                heading=new GUIStyle(text){fontSize=38}; small=new GUIStyle(text){fontSize=17};
            }
            GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(Screen.width/1280f,Screen.height/720f,1));
            if(computer) { DrawDesktop(); return; }
            if(journalOpen) { DrawJournal(); return; }
            if(title)
            {
                GUI.Box(new Rect(260,130,760,450),""); GUI.Label(new Rect(340,185,650,65),"SIGNAL // VOID",heading);
                GUI.Label(new Rect(340,265,610,100),"Una ciudad en silencio. Una señal que conoce tu nombre.\nAlpha 0.3 · Misterio, memoria y NODE",text);
                if(GUI.Button(new Rect(440,400,400,55),story.data.items.Count>0?"Continuar · Enter":"Jugar · Enter")) BeginStory();
                GUI.Label(new Rect(340,490,640,65),"WASD / flechas: caminar   ·   E: interactuar\nEspacio / Enter: diálogo   ·   Esc: pausa",small); return;
            }
            DrawCorruption();
            GUI.Box(new Rect(16,16,850,128),""); GUI.Label(new Rect(30,24,820,28),zone+" / LAYER 0"+story.Layer+" · "+story.LayerName,text);
            GUI.Label(new Rect(30,60,820,73),story.Objective(),small);
            GUI.Label(new Rect(890,20,375,60),"WASD / flechas · E interactuar\nJ pistas / misión · Esc pausa",small);
            if(line!="")
            {
                GUI.Box(new Rect(70,495,1140,200),""); GUI.Label(new Rect(100,511,1060,32),speaker,text);
                GUI.Label(new Rect(100,551,1060,90),line,text); GUI.Label(new Rect(860,654,320,28),"E / Espacio / Enter →",small);
            }
            else if(pendingChoice!="") DrawChoice();
            else if(!paused)
            {
                var target=Nearest(); if(target!=null) { GUI.Box(new Rect(390,642,500,48),""); GUI.Label(new Rect(410,651,470,35),"[E] "+target.name,text); }
            }
            if(paused)
            {
                GUI.Box(new Rect(420,200,440,320),""); GUI.Label(new Rect(475,220,340,55),"PAUSA",heading);
                if(GUI.Button(new Rect(470,295,340,45),"Continuar")) paused=false;
                if(GUI.Button(new Rect(470,355,340,45),"Reiniciar aventura")) { ResetStory(); visited.Clear(); townReturn=new Vector2(0,-3); paused=false; line=""; dialogue.Clear(); BuildZone(Place.Town,townReturn); title=true; }
                if(GUI.Button(new Rect(470,415,340,45),"Salir")) Application.Quit();
            }
        }
        void OnDestroy()
        {
            SaveStory();
            ReleaseArt();
            if(world!=null) RemoveWorld(world.gameObject);
            foreach(var frames in sheets.Values) foreach(var sprite in frames) Release(sprite);
            if(pixel!=null) { Release(pixel.texture); Release(pixel); }
            if(view!=null) Release(view.gameObject);
        }
    }
}

