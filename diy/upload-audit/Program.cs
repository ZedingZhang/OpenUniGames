using System.Text;
using Newtonsoft.Json.Linq;
using OpenCampus.DIY;
using UnityEngine;
using Net = UnityEngine.Networking.UnityWebRequest;

string root = Path.Combine(Path.GetTempPath(), "UploadAudit_" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(root);
var cfg = DiyConfig.ParseAndValidate(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "config.json")));
byte[] sample = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "sample.glb"));
var validator = new DiyValidator(cfg, root);
var settings = new HunyuanEndpointSettings();
var req = new HunyuanGenerateRequest();
var client = new Hunyuan3DRuntimeClient(cfg,settings,validator);
int passed = 0, negative = 0;
string imagePath = Path.Combine(root, "private-reference.png");
byte[] png = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAQAAAADCAIAAAA7ljmRAAAAFElEQVR42mOcnhnIAANMDEgAhQMAMZcBV/Diu6UAAAAASUVORK5CYII=");
byte[] jpg = Convert.FromBase64String("/9j/4AAQSkZJRgABAQAAAQABAAD/2wBDAAgGBgcGBQgHBwcJCQgKDBQNDAsLDBkSEw8UHRofHh0aHBwgJC4nICIsIxwcKDcpLDAxNDQ0Hyc5PTgyPC4zNDL/2wBDAQkJCQwLDBgNDRgyIRwhMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjL/wAARCAADAAQDASIAAhEBAxEB/8QAFQABAQAAAAAAAAAAAAAAAAAAAAT/xAAUEAEAAAAAAAAAAAAAAAAAAAAA/8QAFAEBAAAAAAAAAAAAAAAAAAAABf/EABQRAQAAAAAAAAAAAAAAAAAAAAD/2gAMAwEAAhEDEQA/AIwBpZ//2Q==");
void Check(bool ok, string title)
{
    if (!ok) throw new Exception("FAILED " + title);
    Console.WriteLine("PASS " + title);
    passed++;
}
void Setup()
{
    Net.Reply = null;
    Net.Sent.Clear();
    settings.baseUrl = "https://api.invalid/demo";
    settings.apiKey = "offline-sentinel";
    settings.submitPath = "/submit";
    settings.queryPath = "/poll";
    req.kind = DiyPackageKind.Avatar;
    req.slug = "offline_test";
    req.prompt = "small 3D paper student";
    req.displayName = "Test";
    req.localImagePath = "";
    req.targetHeightMeters = .875f;
}
Task<bool> Yes(HunyuanUploadReview r, CancellationToken ct) => Task.FromResult(true);
async Task Blocked(string name, Func<HunyuanUploadReview,CancellationToken,Task<bool>> confirm, CancellationToken token = default)
{
    var outcome = await client.GenerateAndPackageAsync(req, null, token, confirm);
    Check(!outcome.Succeeded && Net.Sent.Count == 0 && Texture2D.Active == 0, name + " / 0 sends");
    negative++;
    Setup();
}
void Fake(byte[] download)
{
    Net.Reply = http => {
        if (http.redirectLimit != 0) throw new Exception("Auto-follow enabled");
        if (http.Url == "https://api.invalid/demo/submit")
            http.downloadHandler.text = "{\"Response\":{\"JobId\":\"job-7\"}}";
        else if (http.Url == "https://api.invalid/demo/poll")
            http.downloadHandler.text = "{\"Status\":\"DONE\",\"ResultFile3Ds\":[{\"Type\":\"GLB\",\"Url\":\"https://cdn.invalid/file?sig=example\"}]}";
        else if (http.Url == "https://cdn.invalid/file?sig=example")
            http.downloadHandler.data = download;
        else throw new Exception("Unexpected destination");
    };
}
string Body(int i) => Encoding.UTF8.GetString(Net.Sent[i].uploadHandler.Data);
try
{
    Setup();
    File.WriteAllBytes(imagePath, png);
    await Blocked("absent callback (text)", null);
    req.localImagePath = imagePath;
    await Blocked("absent callback (image)", null);
    foreach (string bad in new string[] { null, "", "   ", "Bearer  ", "no\nheaders", "unsafe\r", "a\tb" })
    {
        settings.apiKey = bad;
        await Blocked("missing or malformed credential " + negative, Yes);
    }
    foreach (string url in new [] { "", "http://remote.invalid", "https://u:p@remote.invalid", "https://test.invalid?token=1", "https://test.invalid#fragment", "file:///no", "https://test.invalid\\folder" })
    {
        settings.baseUrl = url;
        await Blocked("invalid origin " + negative, Yes);
    }
    foreach (string path in new [] { "//invalid", "/foo\\bar", "/../x", "/x?key", "https://invalid", "/a#b" })
    {
        settings.queryPath = path;
        await Blocked("invalid gateway path " + negative, Yes);
    }
    req.prompt = "";
    await Blocked("missing prompt and image", Yes);
    req.slug = "../x";
    await Blocked("invalid package", Yes);
    await Blocked("cancel token before review", Yes, new CancellationToken(true));
    var cancelled = new CancellationTokenSource();
    await Blocked("cancel token during review", (review,ct) => { cancelled.Cancel(); return Task.FromResult(true); }, cancelled.Token);
    foreach (string path in new [] { "relative.png", @"\\computer.invalid\photo.png", "//computer.invalid/photo.png", "https://server.invalid/face.png", imagePath + ".exe", imagePath + ".png" })
    {
        req.localImagePath = path;
        await Blocked("unavailable or nonlocal image " + negative, Yes);
    }
    foreach (byte[] bytes in new [] { new byte[0], new byte[77], png[..15], jpg })
    {
        req.localImagePath = imagePath;
        File.WriteAllBytes(imagePath, bytes);
        await Blocked("bad image " + negative, Yes);
    }
    byte[] huge = (byte[])png.Clone();
    huge[18]=0x7f;
    File.WriteAllBytes(imagePath, huge);
    req.localImagePath = imagePath;
    await Blocked("oversize dimensions", Yes);
    File.WriteAllBytes(imagePath, png);
    req.localImagePath = imagePath;
    await Blocked("rejected photo", (r,t) => Task.FromResult(false));
    await Blocked("rejected text", (r,t) => Task.FromResult(false));
    Check(HunyuanUploadReview.Dimensions(jpg, false, out int w,out int h) && w==4 && h==3, "JPEG header walk");
    Check(HunyuanUploadReview.Dimensions(png, true, out w,out h) && w==4 && h==3, "PNG dimension check");
    var rng = new Random(12345);
    for (int i=0;i<5000;i++)
    {
        byte[] seq = new byte[rng.Next(3,512)];
        rng.NextBytes(seq);
        seq[0]=0xff;seq[1]=0xd8;seq[2]=0xff;
        HunyuanUploadReview.Dimensions(seq, false, out _,out _);
    }
    Check(true,"5,000 truncated/random JPEG marker walks");
    req.localImagePath = imagePath;
    var decision = new TaskCompletionSource<bool>();
    HunyuanUploadReview preview = null;
    Task<HunyuanGenerateOutcome> waiting = client.GenerateAndPackageAsync(settings,req,validator,null,default,
        (review,ct) => { preview=review; return decision.Task; });
    Check(!waiting.IsCompleted && Net.Sent.Count == 0 && preview.Gateway=="https://api.invalid" &&
        preview.Prompt == req.prompt && preview.ImageBytes==png.Length && preview.Preview.width==4 &&
        preview.ImageName=="private-reference.png", "no network while awaiting reviewed payload");
    File.WriteAllBytes(imagePath,jpg);
    settings.baseUrl="https://unreviewed.invalid";
    settings.apiKey="changed";
    req.slug="new_slug";
    req.kind=DiyPackageKind.Prop;
    req.prompt="changed";
    req.targetHeightMeters = .45f;
    Fake(sample);
    decision.SetResult(true);
    var ok = await waiting;
    Check(ok.Succeeded && ok.Report.isValid && ok.Report.kind==DiyPackageKind.Avatar && ok.Report.packageSlug=="offline_test" &&
        ok.Report.actor.targetHeight==.875f && Net.Sent.Count==3 && preview.Preview==null && Texture2D.Active==0,
        "valid avatar, request frozen through confirmation / " + (ok.Succeeded?"installed":ok.StatusMessage));
    Check(Net.Sent.Take(2).All(x => x.Method=="POST" && x.Headers["Authorization"]=="offline-sentinel") &&
        Net.Sent.Last().Method=="GET" && !Net.Sent.Last().Headers.ContainsKey("Authorization"), "gateway-only credential, anonymous artifact fetch");
    var body = JObject.Parse(Body(0));
    Check((string)body["Prompt"]=="small 3D paper student" && (string)body["ImageBase64"]==Convert.ToBase64String(png) &&
        !Body(0).Contains("reference") && !Body(0).Contains("sentinel"), "only reviewed prompt and image, no file path or key in body");
    Check(!Body(1).Contains("Base64") && !Body(1).Contains("student") && Body(1).Contains("job-7"), "poll carries job id only");
    string manifest = File.ReadAllText(ok.Report.manifestPath);
    Check(!manifest.Contains("reference") && !manifest.Contains("sentinel") && !manifest.Contains("student") &&
        !manifest.Contains("Base64") && !manifest.Contains("consent") && File.ReadAllBytes(ok.Report.glbAbsolutePath).SequenceEqual(sample),
        "no consent flag, prompt, key or image in package");
    Check(ok.Report.localOnly, "generated upload has a local-only manifest");
    using (var host = new DiyPeerSyncService(validator,cfg))
    using (var guest = new DiyPeerSyncService(new DiyValidator(cfg,Path.Combine(root,"guest")),cfg))
    {
        Check(!host.TryBuildOffer(req.kind,"offline_test",out _,out _,out _) &&
              !host.TryBuildOffer(DiyPackageKind.Avatar,"offline_test",out var blocked,out var m0,out var b0) &&
              blocked==null && m0==null && b0==null && host.RefreshRegisteredOffers().Count==0,
              "private package excluded from catalog and direct LAN offers");
        string shared = manifest.Replace("\"localOnly\": true,", "");
        File.WriteAllText(ok.Report.manifestPath, shared);
        Check(host.TryBuildOffer(DiyPackageKind.Avatar,"offline_test",out var offer,out _,out _),
              "legacy manifest still shareable");
        host.StartHostServer(System.Net.IPAddress.Loopback, port:0);
        var addr=new System.Net.IPEndPoint(System.Net.IPAddress.Loopback,host.ListeningPort);
        var result=await guest.RequestAndInstallPackageAsync(addr, DiyPackageKind.Avatar,"offline_test",offer.sha256Hex,CancellationToken.None);
        Check(result.Succeeded,"legacy package loopback roundtrip");
        File.WriteAllText(ok.Report.manifestPath,manifest);
        using var otherGuest = new DiyPeerSyncService(new DiyValidator(cfg,Path.Combine(root,"guest2")),cfg);
        var denied=await otherGuest.RequestAndInstallPackageAsync(addr, DiyPackageKind.Avatar,"offline_test",offer.sha256Hex,CancellationToken.None);
        Check(!denied.Succeeded && !Directory.Exists(Path.Combine(root,"guest2","PeerCache","Avatars","offline_test")),
              "revoked cached offer blocked across loopback");
    }
    Setup();
    await Blocked("duplicate slug", Yes);
    Check(File.ReadAllText(ok.Report.manifestPath)==manifest,"existing package unchanged");
    req.slug="second";
    await Blocked("no reuse after prior success", null);
    req.slug="invalid_output";
    byte[] malformed = new byte[32];
    Array.Copy(sample, malformed, 12);
    BitConverter.GetBytes(32).CopyTo(malformed,8);
    Fake(malformed);
    var fail = await client.GenerateAndPackageAsync(req, null, default, Yes);
    Check(!fail.Succeeded && Net.Sent.Count==3 && !Directory.Exists(Path.Combine(root,"Avatars",req.slug)) &&
        Directory.GetDirectories(root,".generation-*").Length==0 && validator.ScanAll().ValidCount==1,
        "invalid topology blocked, no staging directory or catalog entry");
    Setup(); req.slug="limited";
    Net.Reply = h => { h.responseCode=429; h.downloadHandler.text="{\"Error\":{\"Code\":\"RequestLimitExceeded\",\"Message\":\"offline-sentinel\"}}"; };
    fail=await client.GenerateAndPackageAsync(req, null, default, Yes);
    Check(!fail.Succeeded && !fail.StatusMessage.Contains("sentinel") && Net.Sent.Count==1, "rate-limited submit never replayed or echoed");
    Setup(); req.slug="redirect";
    Net.Reply = h => { h.responseCode=307; h.downloadHandler.text="{\"JobId\":\"job-7\"}"; };
    fail=await client.GenerateAndPackageAsync(req,null,default,Yes);
    Check(!fail.Succeeded && Net.Sent.Count==1 && Net.Sent[0].redirectLimit==0, "redirect declined");
    Setup(); req.slug="only_text";
    Fake(sample);
    ok = await client.GenerateAndPackageAsync(req,null,default, (r,t) => Task.FromResult(r.Preview==null && r.ImageBytes==0));
    Check(ok.Succeeded && Net.Sent.Count==3 && !Body(0).Contains("ImageBase64"), "text-only explicit opt-in");
    Console.WriteLine($"PASS {passed} checks, {negative} blocked before transport. Gateway and codec mocked, LAN tested over loopback.");
}
finally
{
    if (Path.GetDirectoryName(root) == Path.TrimEndingDirectorySeparator(Path.GetTempPath()) &&
        Path.GetFileName(root).StartsWith("UploadAudit_",StringComparison.Ordinal))
        Directory.Delete(root, true);
}
