using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SignalVoid.Editor
{
    public static class NavigationValidation
    {
        const BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
        static object Read(object value,string name) { return value.GetType().GetField(name,Hidden|BindingFlags.Public).GetValue(value); }
        static void Require(bool condition,string description)
        {
            if(!condition) throw new Exception("Navigation validation failed: "+description);
            Debug.Log("NAVIGATION_PASS "+description);
        }
        [MenuItem("Signal Void/Validate navigation")]
        public static void Validate()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Stop Play Mode before validating navigation.");
            var host=new GameObject("Navigation validation fixture");
            try
            {
                var game=host.AddComponent<SignalVoidGame>();
                var type=game.GetType();
                type.GetMethod("Awake",Hidden).Invoke(game,null);
                var placeType=type.GetNestedType("Place",BindingFlags.NonPublic);
                var build=type.GetMethod("BuildZone",Hidden);
                var stand=type.GetMethod("CanStand",Hidden);
                foreach(var name in new[]{"Town","HomeGround","HomeUpper","School","Cyberia","Archive","NullRoom"})
                {
                    var spawn=name=="Town"?new Vector2(0,-3):name=="HomeUpper"?new Vector2(5,.05f):new Vector2(0,-2);
                    build.Invoke(game,new[]{Enum.Parse(placeType,name),(object)spawn});
                    Require((bool)stand.Invoke(game,new object[]{spawn}),name+": spawn is clear");
                    var seen=new HashSet<Vector2Int>();
                    var queue=new Queue<Vector2Int>();
                    var start=new Vector2Int(Mathf.RoundToInt(spawn.x*4),Mathf.RoundToInt(spawn.y*4));
                    seen.Add(start); queue.Enqueue(start);
                    int maxX=name=="Town"?58:30,maxY=name=="Town"?38:18;
                    while(queue.Count>0)
                    {
                        var point=queue.Dequeue();
                        foreach(var offset in new[]{Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right})
                        {
                            var next=point+offset;
                            if(Mathf.Abs(next.x)>maxX || Mathf.Abs(next.y)>maxY || seen.Contains(next)) continue;
                            if(!(bool)stand.Invoke(game,new object[]{(Vector2)next*.25f})) continue;
                            seen.Add(next); queue.Enqueue(next);
                        }
                    }
                    foreach(var target in (IList)Read(game,"targets"))
                    {
                        var at=(Vector2)Read(target,"position");
                        var radius=(float)Read(target,"radius");
                        bool reachable=false;
                        foreach(var point in seen) if(Vector2.Distance((Vector2)point*.25f,at)<radius) { reachable=true; break; }
                        Require(reachable,name+": reachable "+Read(target,"name"));
                        if((bool)Read(target,"automatic")) Require(Vector2.Distance(spawn,at)>radius,name+": no automatic return at spawn");
                    }
                    CapturePreview((Camera)Read(game,"view"),name);
                }
                foreach(var destination in new[]{"Casa","Escuela","Cyberia","Archivo"})
                {
                    build.Invoke(game,new[]{Enum.Parse(placeType,"Town"),(object)new Vector2(0,-3)});
                    Interact(game,"Viajar a "+destination);
                    var expected=destination=="Casa"?"HomeGround":destination=="Escuela"?"School":destination=="Archivo"?"Archive":destination;
                    Require(Read(game,"place").ToString()==expected,"Transport to "+destination);
                    if(destination=="Casa")
                    {
                        Interact(game,"Subir a segunda planta");
                        Require(Read(game,"place").ToString()=="HomeUpper","Stairs load second floor");
                        Interact(game,"Bajar a planta baja");
                        Require(Read(game,"place").ToString()=="HomeGround","Stairs return to ground floor");
                    }
                    Interact(game,"Volver al barrio");
                    Require(Read(game,"place").ToString()=="Town","Return from "+destination);
                    var player=(Transform)Read(game,"player");
                    Require(Vector2.Distance(player.position,(Vector2)Read(game,"townReturn"))<.01f,"Return position preserved for "+destination);
                }
                var progress=new StoryProgress();
                progress.Meet("aya");progress.ChooseAya(true);progress.Collect("photo");progress.Run("/mail");progress.Run("/reply mara confiar");
                progress.Run("/repair escuela SCHOOL-404");progress.Meet("ren");progress.Collect("tape");progress.Run("/repair cyberia ECHO-315");
                progress.Meet("archivist");progress.Collect("record");progress.Run("/repair archivo SYNC-1988");progress.Collect("note");
                type.GetField("story",Hidden).SetValue(game,progress);
                build.Invoke(game,new[]{Enum.Parse(placeType,"HomeUpper"),(object)new Vector2(0,-2)});
                Interact(game,"Usar computadora · NODE");
                Require((bool)Read(game,"computer"),"Home computer opens desktop");
                type.GetField("terminalInput",Hidden).SetValue(game,"/connect null");
                type.GetMethod("ExecuteTerminal",Hidden).Invoke(game,null);
                Require(Read(game,"place").ToString()=="NullRoom" && !(bool)Read(game,"computer"),"Terminal opens NULL ROOM and closes desktop");
                progress.VerifyObserver(true);
                Interact(game,"Recoger Fragmento: voz");Interact(game,"Recoger Fragmento: fotografía");Interact(game,"Recoger Fragmento: nombre");
                Require(progress.Memories==3 && progress.Layer==6,"Physical memory pickups unlock Layer 06");
                Interact(game,"Desconectar y volver a la habitación");
                Require(Read(game,"place").ToString()=="HomeUpper","NULL ROOM exit returns to computer room");
                var restored=new StoryProgress(JsonUtility.FromJson<StoryData>(JsonUtility.ToJson(progress.data)));
                Require(restored.Memories==3 && restored.data.trustAya && restored.data.trustMara,"Unity save serialization preserves story and decisions");
                Require(restored.Run("/finish recuerdo").text.Contains("FINAL · RECUERDO"),"Restored story reaches Recuerdo ending");
                Debug.Log("SIGNAL_VOID_NAVIGATION_OK — seven areas, transports, stairs, computer and story route; not a Play Mode input test.");
            }
            finally { UnityEngine.Object.DestroyImmediate(host); }
        }
        static void Interact(object game,string name)
        {
            foreach(var target in (IList)Read(game,"targets"))
                if((string)Read(target,"name")==name) { ((Action)Read(target,"action"))(); return; }
            throw new Exception("Missing navigation target: "+name);
        }
        static void CapturePreview(Camera camera,string name)
        {
            if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            Directory.CreateDirectory("Builds/Preview");
            var target=new RenderTexture(1600,900,24);
            var image=new Texture2D(1600,900,TextureFormat.RGB24,false);
            var previous=RenderTexture.active;
            try
            {
                camera.targetTexture=target;camera.aspect=1600f/900;camera.Render();RenderTexture.active=target;
                image.ReadPixels(new Rect(0,0,1600,900),0,0);image.Apply();
                File.WriteAllBytes("Builds/Preview/"+name+".png",image.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture=null;RenderTexture.active=previous;
                UnityEngine.Object.DestroyImmediate(image);target.Release();UnityEngine.Object.DestroyImmediate(target);
            }
        }
        public static void ValidateAndBuildWindows()
        {
            ProjectSetup.EnsureScene();
            Validate();
            ProjectSetup.BuildWindows();
        }
    }
}
