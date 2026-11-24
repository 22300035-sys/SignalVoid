using System.Collections.Generic;
using UnityEngine;

namespace SignalVoid
{
    public sealed partial class SignalVoidGame
    {
        readonly Dictionary<string,Sprite> artTiles=new Dictionary<string,Sprite>();
        Sprite Pattern(string kind)
        {
            if(artTiles.TryGetValue(kind,out var existing)) return existing;
            const int size=32;
            var image=new Texture2D(size,size,TextureFormat.RGBA32,false);
            image.filterMode=FilterMode.Point;image.wrapMode=TextureWrapMode.Repeat;
            var pixels=new Color[size*size];
            for(int y=0;y<size;y++) for(int x=0;x<size;x++)
            {
                int noise=(x*17+y*31+x*y*7)%13;
                float shade=.91f+noise*.007f;
                if(kind=="wood")
                {
                    if(y%8==0 || (x+(y/8%2)*16)%32==0) shade=.65f;
                    else if((x*3+y*7)%41==0) shade=.78f;
                }
                else if(kind=="roof")
                {
                    if(y%7==0) shade=.55f;
                    else if((x+(y/7%2)*8)%16==0) shade=.73f;
                }
                else if(kind=="tile") { if(x==0||y==0) shade=.73f; }
                else if(kind=="grass") { if((x*13+y*11)%37==0) shade=1.2f; }
                else if(kind=="wall") { if(y%8==0 || (x+(y/8%2)*8)%16==0) shade=.75f; }
                else if(kind=="grid") { if(x==0||y==0) shade=1.6f; }
                pixels[y*size+x]=new Color(shade,shade,shade,1);
            }
            image.SetPixels(pixels);image.Apply();
            var sprite=Sprite.Create(image,new Rect(0,0,size,size),Vector2.one*.5f,size);
            artTiles.Add(kind,sprite);return sprite;
        }
        void DressWorld()
        {
            foreach(var sr in world.GetComponentsInChildren<SpriteRenderer>())
            {
                string name=sr.gameObject.name;
                if(name=="Ground")
                {
                    bool grass=sr.color.g>.22f;
                    sr.sprite=Pattern(grass?"grass":"tile");
                    sr.color=grass?new Color(.23f,.29f,.34f):new Color(.2f,.23f,.3f);
                }
                else if(name=="Interior floor")
                {
                    bool home=place==Place.HomeGround||place==Place.HomeUpper;
                    sr.sprite=Pattern(home?"wood":place==Place.NullRoom?"grid":"tile");
                    sr.color=home?new Color(.42f,.34f,.34f):place==Place.NullRoom?new Color(.035f,.075f,.12f):new Color(.32f,.35f,.43f);
                }
                else if(name=="Roof") { sr.sprite=Pattern("roof");sr.color=new Color(.34f,.3f,.4f); }
                else if(name=="Lit window")
                {
                    sr.color=new Color(.78f,.73f,.53f);
                    Block("Resplandor de ventana",(Vector2)sr.transform.position,new Vector2(.75f,.8f),new Color(.7f,.67f,.43f,.08f),5);
                    Block("Marco de ventana",(Vector2)sr.transform.position,new Vector2(.025f,.45f),new Color(.15f,.19f,.26f),7);
                }
                else if(name=="Planter")
                {
                    Vector2 at=sr.transform.position;
                    Block("Árbol · sombra",at+new Vector2(.2f,-.2f),new Vector2(1.4f,.6f),new Color(.02f,.035f,.07f,.4f),-82);
                    Block("Árbol · tronco",at+Vector2.up*.3f,new Vector2(.22f,1),new Color(.25f,.2f,.25f),4);
                    Block("Árbol · copa",at+Vector2.up*.9f,new Vector2(1.25f,.9f),new Color(.23f,.38f,.39f),5);
                    Block("Árbol · luz",at+new Vector2(-.15f,1.1f),new Vector2(.8f,.35f),new Color(.32f,.47f,.43f),6);
                }
                bool character=sr.sprite!=null && sr.sprite.texture.width==512;
                if(character)
                    Block(name+" · sombra de pies",(Vector2)sr.transform.position+Vector2.down*.04f,new Vector2(.55f,.15f),new Color(.025f,.035f,.065f,.35f),-83);
                if(!character && sr.GetComponent<BoxCollider2D>()!=null && !name.Contains("boundary") && name!="Planter")
                {
                    var at=(Vector2)sr.transform.position;
                    var size=(Vector2)sr.transform.localScale;
                    if(size.x>.7f)
                        Block(name+" · sombra",at+new Vector2(.14f,-.18f),size+new Vector2(.13f,.12f),new Color(.025f,.035f,.065f,.45f),-83);
                    if(name=="CASA IWAKURA"||name=="ESCUELA"||name=="CYBERIA"||name=="ARCHIVO")
                        sr.sprite=Pattern("wall");
                    if(name=="Sofá")
                    {
                        Block("Cojín",at+new Vector2(-.7f,.05f),new Vector2(.85f,.58f),new Color(.39f,.47f,.5f),6);
                        Block("Cojín",at+new Vector2(.7f,.05f),new Vector2(.85f,.58f),new Color(.39f,.47f,.5f),6);
                    }
                    else if(name.StartsWith("Mesa")||name=="Escritorio"||name=="Armario"||name.StartsWith("Estantería")) sr.sprite=Pattern("wood");
                }
            }
            if(place==Place.Town)
            {
                foreach(var at in new[]{new Vector2(-3.6f,-4),new Vector2(3.5f,4.8f),new Vector2(3.5f,-2.8f)})
                {
                    Block("Farola · poste",at,new Vector2(.09f,1.7f),new Color(.11f,.13f,.21f),4);
                    Block("Farola · lámpara",at+Vector2.up*.85f,new Vector2(.45f,.18f),new Color(.86f,.8f,.61f),5);
                    Block("Farola · halo",at+Vector2.down*.55f,new Vector2(2,1),new Color(.66f,.67f,.55f,.075f),-80);
                }
                Block("Cableado del barrio",new Vector2(0,6.7f),new Vector2(28,.035f),new Color(.025f,.04f,.08f),7);
                Block("Cableado del barrio",new Vector2(0,6.5f),new Vector2(28,.022f),new Color(.03f,.04f,.08f),7);
            }
            else if(place==Place.HomeGround || place==Place.HomeUpper)
            {
                Block("Alfombra · borde",new Vector2(-3,-.3f),new Vector2(5,3),new Color(.25f,.25f,.35f),-90);
                Block("Alfombra · tejido",new Vector2(-3,-.3f),new Vector2(4.75f,2.75f),new Color(.38f,.32f,.43f),-89);
                Block("Ventana · cielo nocturno",new Vector2(-4,4.25f),new Vector2(2,.3f),new Color(.28f,.44f,.62f),1);
                if(place==Place.HomeUpper)
                {
                    Block("NODE · luz del monitor",new Vector2(-1,1.8f),new Vector2(2,1.1f),new Color(.23f,.65f,.74f,.12f),-80);
                    for(int i=0;i<3;i++) Block("Cable del Navi",new Vector2(-.4f+i*.12f,1.8f),new Vector2(.035f,1.6f),new Color(.06f,.1f,.15f),-70);
                }
            }
        }
        void ReleaseArt()
        {
            foreach(var item in artTiles.Values) { if(item!=null) { Release(item.texture);Release(item); } }
            artTiles.Clear();
            if(terminalFont!=null) Release(terminalFont);
        }
    }
}
