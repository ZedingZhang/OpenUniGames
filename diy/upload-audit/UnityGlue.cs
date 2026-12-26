// Local-only stand-ins. No socket, DNS, player, codec or cloud service is involved.
using OpenCampus.DIY;
using Newtonsoft.Json;

namespace OpenCampus.DIY
{
    static class LocalRecords { public static string Root => throw new Exception("No access to player files"); }
    static class DiyGlbLoader
    {
        public static bool TryValidateAvatar(byte[] glb, out AvatarImportReport report, int maxTriangles = 65000) =>
            AvatarGeometry.TryValidate(glb, out report, maxTriangles);
    }
}

namespace UnityEngine
{
    public class Object
    {
        public static void Destroy(Object o) { if (o is Texture2D) Texture2D.Active--; }
        public static void DestroyImmediate(Object o) => Destroy(o);
    }
    public class GameObject : Object {}
    public class Transform : Object {}
    public class UnityException : Exception {}
    public static class Application { public static bool isPlaying => false; }
    public static class Debug { public static void LogWarning(string text) => throw new Exception("Unexpected log"); }
    public class TextAsset { public string text; }
    public static class Resources
    {
        public static T Load<T>(string path) => path == "DiyPeerSyncZh" ? default : throw new Exception("Unexpected resource request " + path);
    }
    public static class JsonUtility
    {
        public static T FromJson<T>(string input)
        {
            try { return JsonConvert.DeserializeObject<T>(input); }
            catch (JsonException e) { throw new ArgumentException(e.Message); }
        }
        public static string ToJson(object input, bool prettyPrint = false) => JsonConvert.SerializeObject(input);
    }
    public static class Mathf
    {
        public static int Clamp(int x,int a,int b) => Math.Clamp(x,a,b);
        public static float Clamp(float x,float a,float b) => Math.Clamp(x,a,b);
        public static int CeilToInt(float x) => (int)MathF.Ceiling(x);
        public static int RoundToInt(float x) => (int)MathF.Round(x);
        public static int Max(int a,int b) => Math.Max(a,b);
        public static float Max(float a,float b) => Math.Max(a,b);
        public static float Min(float a,float b) => Math.Min(a,b);
        public static float Pow(float a,float b) => MathF.Pow(a,b);
    }
    public struct Vector3
    {
        public float x,y,z;
        public static Vector3 one => new Vector3 { x=1, y=1, z=1 };
    }
    public enum TextureFormat { RGBA32 }
    public class Texture2D : Object
    {
        public int width, height;
        public static int Active;
        public byte[] Bytes;
        public Texture2D(int w,int h,TextureFormat f,bool m) { Active++; }
    }
    public static class ImageConversion
    {
        public static bool LoadImage(Texture2D t, byte[] bytes)
        {
            if (!HunyuanUploadReview.Dimensions(bytes, bytes[0] == 137, out t.width, out t.height)) return false;
            t.Bytes = bytes;
            return true;
        }
        public static byte[] EncodeToPNG(Texture2D t) => t.Bytes;
        public static byte[] EncodeToJPG(Texture2D t,int q) => t.Bytes;
    }
}

namespace UnityEngine.Networking
{
    public class UploadHandlerRaw(byte[] data) { public byte[] Data = data; }
    public class DownloadHandlerBuffer { public byte[] data; public string text; }
    public class UnityWebRequestAsyncOperation { public bool isDone => true; }
    public class UnityWebRequest(string url, string method) : IDisposable
    {
        public enum Result { Success, Failed }
        public const string kHttpVerbPOST = "POST";
        public string Url = url, Method = method, error;
        public long responseCode = 200;
        public int timeout, redirectLimit = -1;
        public Result result;
        public UploadHandlerRaw uploadHandler;
        public DownloadHandlerBuffer downloadHandler = new();
        public Dictionary<string,string> Headers = new();
        public static readonly List<UnityWebRequest> Sent = new();
        public static Action<UnityWebRequest> Reply;
        public static UnityWebRequest Get(string u) => new(u,"GET");
        public void SetRequestHeader(string k,string v) => Headers[k]=v;
        public void Abort() {}
        public void Dispose() {}
        public UnityWebRequestAsyncOperation SendWebRequest()
        {
            Sent.Add(this);
            if (Reply == null) throw new Exception("Unexpected attempt to contact a server");
            Reply(this);
            return new();
        }
    }
}
