using System.Collections;
using System.IO;
using UnityEngine;

namespace SignalVoid
{
    public sealed partial class SignalVoidGame
    {
        // Opt-in visual smoke run in a separate executable. It never reads or writes player saves.
        void Start()
        {
            if(ReviewSession) StartCoroutine(ReviewFrames());
        }
        IEnumerator ReviewFrames()
        {
            string output=Path.Combine(Directory.GetParent(Application.dataPath).FullName,"RuntimeReview");
            Directory.CreateDirectory(output);
            title=false;quietUntil=float.MaxValue;
            BuildZone(Place.HomeUpper,new Vector2(0,-2));
            yield return new WaitForSeconds(.5f);
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(output,"room-runtime.png"));
            OpenComputer();terminalInput="/help";ExecuteTerminal();terminalScroll=Vector2.zero;
            yield return new WaitForSeconds(.5f);
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(output,"desktop-runtime.png"));
            computer=false;journalOpen=true;
            yield return new WaitForSeconds(.5f);
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(output,"journal-runtime.png"));
            yield return new WaitForSeconds(.5f);
            bool complete=Rendered(Path.Combine(output,"room-runtime.png"))&&Rendered(Path.Combine(output,"desktop-runtime.png"))&&Rendered(Path.Combine(output,"journal-runtime.png"));
            Debug.Log(complete?"SIGNAL_VOID_RUNTIME_REVIEW_OK":"SIGNAL_VOID_RUNTIME_REVIEW_FAILED");
            Application.Quit(complete?0:1);
        }
        static bool Rendered(string path)
        {
            if(!File.Exists(path)) return false;
            var image=new Texture2D(2,2);
            try
            {
                if(!image.LoadImage(File.ReadAllBytes(path))) return false;
                float low=1,high=0;
                for(int y=0;y<image.height;y+=16) for(int x=0;x<image.width;x+=16)
                {
                    var color=image.GetPixel(x,y).grayscale;
                    low=Mathf.Min(low,color);high=Mathf.Max(high,color);
                }
                return high-low>.2f;
            }
            finally { Destroy(image); }
        }
    }
}
