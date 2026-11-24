using SignalVoid;
int count=0;
void Check(bool value,string name) { if(!value) throw new Exception("FAIL "+name);count++;Console.WriteLine("PASS "+name); }
StoryProgress Ready(bool aya=true,bool mara=true,int cuts=0)
{
    var s=new StoryProgress();s.Meet("aya");s.ChooseAya(aya);s.Collect("photo");s.Run("/mail");s.Run("/reply mara "+(mara?"confiar":"distancia"));
    s.Run("/repair escuela SCHOOL-404");s.Meet("ren");s.Collect("tape");s.Run("/repair cyberia ECHO-315");s.Meet("archivist");s.Collect("record");s.Run("/repair archivo SYNC-1988");
    s.VerifyObserver(true);s.Collect("note");s.Collect("memory_voice");s.Collect("memory_photo");s.Collect("memory_name");
    for(int i=0;i<cuts;i++)s.Run("/cut");return s;
}
var fresh=new StoryProgress();
Check(fresh.Layer==1,"new story begins at Layer 01");
Check(fresh.Run("/help").text.Contains("/repair")&&fresh.Run("/help").text.Contains("/finish"),"help lists repairs and endings");
Check(!fresh.Run("/connect null").openNetwork,"network locked before investigations");
fresh.Run("/repair escuela SCHOOL-404");Check(!fresh.data.schoolFixed,"correct code alone cannot bypass evidence");
fresh.Run("/finish fusion");Check(fresh.data.ending=="","ending cannot bypass memories");
fresh.Collect("memory_voice");Check(fresh.Memories==0,"memories require archive and observer");
fresh.Meet("aya");fresh.Collect("photo");fresh.Collect("photo");Check(fresh.data.items.Count==1,"duplicate pickups do not duplicate inventory");
fresh.Run("/mail");Check(fresh.Layer==2,"first verified mail opens Layer 02");
fresh.Run("/repair escuela WRONG");Check(!fresh.data.schoolFixed,"wrong code cannot fix school");
fresh.Run("/repair escuela school-404");Check(fresh.Layer==3,"case-insensitive correct code opens Layer 03");
fresh.Run("/repair cyberia ECHO-315");Check(!fresh.data.cyberiaFixed,"Cyberia requires witness and tape");
fresh.Meet("ren");fresh.Collect("tape");fresh.Run("/repair cyberia ECHO-315");Check(fresh.Layer==4,"verified tape opens Layer 04");
fresh.Meet("archivist");fresh.Collect("record");fresh.Run("/repair archivo SYNC-1988");Check(fresh.Layer==5,"archive repair opens Layer 05");
Check(fresh.Run("/connect null").openNetwork,"network opens after all repairs");
fresh.VerifyObserver(false);Check(!fresh.data.observerVerified,"false memory cannot unlock fragments");
fresh.VerifyObserver(true);Check(fresh.data.observerVerified,"physical photo counters false memory");
fresh.Collect("memory_voice");fresh.Collect("memory_photo");fresh.Collect("memory_name");Check(fresh.Layer==6,"three different fragments open Layer 06");
var lostAya=Ready(false,true);lostAya.Run("/finish recuerdo");Check(lostAya.data.ending=="","Recuerdo requires trusting Aya");
var lostMara=Ready(true,false);lostMara.Run("/finish recuerdo");Check(lostMara.data.ending=="","Recuerdo requires trusting Mara");
var cuts=Ready(true,true,2);cuts.Run("/finish recuerdo");Check(cuts.data.ending=="","excessive cuts block Recuerdo");
cuts.Run("/finish desconexion");Check(cuts.data.ending=="DESCONEXIÓN","other ending remains available after cuts");
var memory=Ready();memory.Run("/finish recuerdo");Check(memory.data.ending=="RECUERDO","verified compassionate route reaches Recuerdo");
memory.Run("/finish fusion");Check(memory.data.ending=="RECUERDO","ending cannot be changed without restart");
var fusion=Ready(false,false);fusion.Run("/finish fusion");Check(fusion.data.ending=="FUSIÓN","Fusion route works independently of trust");
var once=new StoryProgress();once.ChooseAya(false);once.ChooseAya(true);Check(!once.data.trustAya,"Aya decision cannot be farmed");
once.Meet("aya");once.Collect("photo");once.Run("/mail");once.Run("/reply mara distancia");once.Run("/reply mara confiar");Check(!once.data.trustMara,"Mara decision cannot be rewritten");
Check(once.Run("powershell.exe").text.Contains("Comando desconocido"),"terminal rejects real system commands");
Check(once.Run(new string('a',161)).text.Contains("160"),"terminal input bounded");
Check(once.Run("/read tape").text.Contains("No has recogido"),"uncollected clues cannot be read");
Check(once.Run("/read photo").text.Contains("SCHOOL-404"),"collected clues retain exact repair code");
Check(once.Run("/exit").exit&&once.Run("/clear").clear,"terminal close and clear signals");
Check(Ready().data.items.Count==7,"full route retains all physical clues and memories");
Console.WriteLine("STORY_TESTS_OK "+count);
