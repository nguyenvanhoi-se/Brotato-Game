using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEngine.Networking;
#endif

[DisallowMultipleComponent]
public sealed class FruitSlice : MonoBehaviour
{
    #region Inspector and resources
    [Serializable]
    private sealed class Fruit
    {
        public string asset, label;
        [Min(1)] public int points, weight;
        [Min(20)] public float size;
        [Min(.1f)] public float speed;
        public Color juice;

        public Fruit(string asset, string label, int points, int weight, float size, float speed, string color)
        {
            this.asset = asset; this.label = label; this.points = points; this.weight = weight;
            this.size = size; this.speed = speed;
            ColorUtility.TryParseHtmlString(color, out juice);
        }
    }

    [SerializeField, Min(1)] private int goal = 480, countdownSeconds = 3, retryCost = 50;
    [SerializeField, Min(0)] private int trialCoins = 150, comboBonus = 4;
    [SerializeField, Min(1)] private float duration = 20;
    [SerializeField, Min(30)] private float gravity = 540;
    [SerializeField, Min(.1f)] private float earlyInterval = 1.36f, lateInterval = 1.02f, bombDelay = 1.35f;
    [SerializeField, Min(1)] private float lateFruitGravityMultiplier = 1.35f;
    [SerializeField, Min(.05f)] private float comboWindow = .25f, warningSeconds = 5;
    [SerializeField, Min(1)] private float comboDistance = 220;
    [SerializeField, Range(.16f,.40f)] private float splitGap = .27f;
    [SerializeField, Min(20)] private float splitKick = 190;
    [SerializeField, Range(0,1)] private float musicVolume = .20f, sfxVolume = .8f;
    [SerializeField] private Font vietnameseFont;
    [SerializeField] private Fruit[] fruits = {
        new Fruit("apple","Táo",10,24,83,1f,"#ff695e"), new Fruit("orange","Cam",12,22,86,1.02f,"#ffa343"),
        new Fruit("banana","Chuối",14,17,105,.94f,"#ffd96a"), new Fruit("watermelon","Dưa hấu",16,15,99,.95f,"#f64f77"),
        new Fruit("pineapple","Dứa",18,12,116,1.05f,"#efbf54"), new Fruit("strawberry","Dâu tây",20,10,72,1.09f,"#fb6472")
    };

    private const string AssetsRoot = "Minigame/FruitSlice/";
    private const float Width = 900, Height = 530;
    private static readonly Vector2 ReferenceResolution = new Vector2(1920,1080);
    private static readonly Rect Arena = new Rect(48,142,Width,Height);
    private static readonly Color Dark = new Color32(16,25,19,255), Panel = new Color32(24,37,26,255),
        Cream = new Color32(247,237,209,255), Muted = new Color32(174,188,175,255),
        Lime = new Color32(211,243,107,255), Rose = new Color32(255,163,142,255);

    private readonly Dictionary<string,Texture2D> art = new Dictionary<string,Texture2D>();
    private readonly Dictionary<string,HitMask> hitMasks = new Dictionary<string,HitMask>();
    private readonly Dictionary<string,AudioClip> clips = new Dictionary<string,AudioClip>();
    private readonly Dictionary<string,AudioClip> preview = new Dictionary<string,AudioClip>();
    private readonly AudioSource[] voices = new AudioSource[8];
    private AudioSource music, fuse;
    private int voiceIndex;
    private bool soundOn = true;

    private void Awake()
    {
        wallet ??= new TrialWallet(trialCoins);
        if (vietnameseFont == null) vietnameseFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (Camera.main == null)
        {
            var display = new GameObject("FruitSlice Camera");
            display.transform.SetParent(transform,false);
            var camera = display.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Dark;
            camera.cullingMask = 0;
            display.AddComponent<AudioListener>();
        }
        foreach (Fruit fruit in fruits)
        {
            LoadImage(fruit.asset); LoadImage(fruit.asset+"-1"); LoadImage(fruit.asset+"-2");
            LoadHitMask(fruit.asset,false);
        }
        LoadImage("wood-board"); LoadImage("bomb");
        LoadHitMask("bomb",true);
        foreach (string key in new[] {"win","lose","orchard-loop","explosion","fuse","coins","click","count","tick",
            "combo","slice-1","slice-2","slice-3","slice-4","swish-1","swish-2","swish-3","swish-4"})
            clips[key] = Resources.Load<AudioClip>(AssetsRoot+"Audio/"+key);
        music = Source(true); fuse = Source(true);
        fuse.clip = Clip("fuse"); fuse.volume = .20f*sfxVolume;
        for (int i=0; i<voices.Length; i++) voices[i] = Source(false);
#if UNITY_EDITOR
        StartCoroutine(ReadLocalAudio());
#endif
    }

    private void LoadImage(string key) => art[key] = Resources.Load<Texture2D>(AssetsRoot+"Sprites/"+key);

    private void LoadHitMask(string key,bool bomb)
    {
        Texture2D texture = art[key];
        if (texture != null && texture.isReadable) hitMasks[key] = new HitMask(texture,bomb);
    }

    private AudioSource Source(bool loop)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false; source.loop = loop; source.spatialBlend = 0;
        return source;
    }

    private AudioClip Clip(string key) => preview.TryGetValue(key,out AudioClip clip) ? clip : clips[key];

    private void Play(string key,float volume = .65f,float pitch = 1)
    {
        if (!soundOn || Clip(key) is not AudioClip clip) return;
        AudioSource source = voices[voiceIndex++ % voices.Length];
        source.Stop(); source.pitch = pitch; source.volume = volume*sfxVolume;
        source.clip = clip; source.Play();
    }

#if UNITY_EDITOR
    private IEnumerator ReadLocalAudio()
    {
        foreach (string key in new[] {"win","lose","orchard-loop"})
        {
            string path = Path.GetFullPath(Path.Combine(Application.dataPath,"..","demos","fruit-slice","Audio","TiengDong",key+".ogg"));
            if (!File.Exists(path)) continue;
            using var request = UnityWebRequestMultimedia.GetAudioClip(new Uri(path).AbsoluteUri,AudioType.OGGVORBIS);
            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success) continue;
            AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
            if (clip != null) preview[key] = clip;
        }
    }
#endif

    private void OnDestroy()
    {
        if (glow != null) Destroy(glow);
        if (bladeCut != null) Destroy(bladeCut);
        if (cursorBrush != null) Destroy(cursorBrush);
        if (juiceDrop != null) Destroy(juiceDrop);
        foreach (AudioClip clip in preview.Values) Destroy(clip);
    }
    #endregion

    #region Wallet and round
    public interface IWallet
    {
        int Balance { get; }
        // Validate and debit atomically. A repeated transaction ID must not charge twice.
        bool TrySpend(int amount, string transactionId);
    }

    private sealed class TrialWallet : IWallet
    {
        private readonly HashSet<string> receipts = new HashSet<string>();
        public int Balance { get; private set; }
        public TrialWallet(int balance) => Balance = Mathf.Max(0,balance);
        public bool TrySpend(int amount,string id)
        {
            if (receipts.Contains(id)) return true;
            if (amount <= 0 || amount > Balance) return false;
            Balance -= amount;
            receipts.Add(id);
            return true;
        }
    }

    private enum Phase { Ready, Countdown, Playing, Ending, Won, Lost, Abandoned }
    private Phase phase;
    private IWallet wallet;
    private Action<bool> bossResult;

    internal void BeginBossAttempt(Action<bool> completed)
    {
        bossResult = completed;
        StartRound();
    }
    private bool pendingPayment, victory, bombHit, dragging, firstBomb;
    private float clock, elapsed, countdown, nextWave, nextBomb, endAt, flash, shake;
    private float lastCut, lastCutDistance, strokeDistance, comboUntil, lastSwing, lastToss;
    private int score, countBeat, warningBeat, combo;
    private string message = "", comboText = "";
    private Vector2 previous;

    public void SetWallet(IWallet value)
    {
        if (phase == Phase.Ready && value != null) wallet = value;
    }

    private void StartRound(string notice = "")
    {
        phase = Phase.Countdown;
        score = combo = warningBeat = 0; countdown = countBeat = countdownSeconds;
        elapsed = flash = shake = comboUntil = 0;
        lastSwing = lastToss = -10; nextWave = .1f; nextBomb = bombDelay;
        dragging = holding = victory = bombHit = firstBomb = false;
        bodies.Clear(); launches.Clear(); contacts.Clear(); trails.Clear(); effects.Clear(); cuts.Clear(); mouseSamples.Clear();
        KeepMouseSamples();
        message = notice;
        fuse.Stop(); music.Stop(); music.clip = Clip("orchard-loop"); music.volume = musicVolume;
        if (soundOn && music.clip != null) music.Play();
        Play("count",.6f,.95f);
    }

    private void Retry()
    {
        if (phase != Phase.Lost || pendingPayment || wallet.Balance < retryCost) return;
        pendingPayment = true;
        try
        {
            if (wallet.TrySpend(retryCost,Guid.NewGuid().ToString("N")))
            {
                StartRound($"Đã trừ {retryCost} xu");
                Play("coins");
            }
            else message = "Giao dịch bị từ chối.";
            pendingPayment = false;
        }
        catch (Exception)
        {
            message = "Chưa xác nhận được giao dịch.";
        }
    }

    private void Finish(bool won,bool bomb = false)
    {
        if (phase != Phase.Playing) return;
        victory = won; bombHit = bomb; phase = Phase.Ending;
        endAt = clock+(bomb ? .78f : won ? .48f : .34f);
        dragging = false; bodies.Clear(); launches.Clear();
        RestoreInputSettings();
        music.Stop(); fuse.Stop();
        if (won)
        {
            Burst(new Vector2(220,248),Lime,30); Burst(new Vector2(680,248),Lime,30);
            flash = .17f; Play("win",.82f);
        }
        else if (!bomb) Play("lose",.76f);
    }
    #endregion

    #region Toss, collision and input
    private sealed class Body
    {
        public Fruit Fruit;
        public Vector2 Point, Velocity;
        public Vector2 ShownPoint;
        public float Size, Radius, Angle, Spin, Gravity;
        public float ShownAngle;
        public int Lane;
        public bool Used, HasShown;
        public bool Bomb => Fruit == null;
    }

    private sealed class HitMask
    {
        private const int Grid = 48;
        private readonly bool[] solid = new bool[Grid*Grid];

        public HitMask(Texture2D texture,bool bomb)
        {
            Color32[] pixels = texture.GetPixels32();
            var shape = new bool[solid.Length];
            for (int y = 0; y < Grid; y++)
            for (int x = 0; x < Grid; x++)
            {
                float u = (x+.5f)/Grid, v = (y+.5f)/Grid;
                var point = new Vector2(u-.5f,v-.63f);
                if (bomb && point.sqrMagnitude > .36f*.36f) continue;
                int px = Mathf.Min(texture.width-1,(int)(u*texture.width));
                int py = Mathf.Min(texture.height-1,(int)((1-v)*texture.height));
                shape[y*Grid+x] = pixels[py*texture.width+px].a >= 120;
            }
            for (int y = 0; y < Grid; y++)
            for (int x = 0; x < Grid; x++)
            {
                int i = y*Grid+x;
                solid[i] = shape[i] || (!bomb && ((x>0 && shape[i-1]) || (x<Grid-1 && shape[i+1]) ||
                    (y>0 && shape[i-Grid]) || (y<Grid-1 && shape[i+Grid])));
            }
        }

        public float Contact(Vector2 a,Vector2 b)
        {
            Vector2 delta = b-a;
            float near = 0, far = 1;
            if (!ClipAxis(a.x,delta.x,ref near,ref far) || !ClipAxis(a.y,delta.y,ref near,ref far)) return -1;
            int steps = Mathf.Max(1,Mathf.CeilToInt(delta.magnitude*(far-near)*Grid*2));
            for (int i = 0; i <= steps; i++)
            {
                float t = Mathf.Lerp(near,far,(float)i/steps);
                Vector2 point = a+delta*t;
                int x = Mathf.Clamp((int)(point.x*Grid),0,Grid-1);
                int y = Mathf.Clamp((int)(point.y*Grid),0,Grid-1);
                if (solid[y*Grid+x]) return t;
            }
            return -1;
        }
    }

    private static bool ClipAxis(float start,float delta,ref float near,ref float far)
    {
        if (Mathf.Abs(delta)<.00001f) return start >= 0 && start <= 1;
        float a = -start/delta, b = (1-start)/delta;
        near = Mathf.Max(near,Mathf.Min(a,b));
        far = Mathf.Min(far,Mathf.Max(a,b));
        return near <= far;
    }

    private static float Range(float low,float high) => UnityEngine.Random.Range(low,high);
    private readonly List<Body> bodies = new List<Body>();
    private readonly List<(Fruit fruit,int lane,float time)> launches = new List<(Fruit,int,float)>();
    private readonly List<(Body body,float time)> contacts = new List<(Body,float)>();
    private readonly List<int> lanes = new List<int>(5);
    private readonly Queue<(Vector2 position,bool held)> mouseSamples = new Queue<(Vector2,bool)>(24);
    private InputSettings roundInputSettings;

    private void OnEnable() => InputSystem.onEvent += CaptureMouse;

    private void OnDisable()
    {
        InputSystem.onEvent -= CaptureMouse;
        RestoreInputSettings();
        mouseSamples.Clear();
        dragging = holding = false;
    }

    private void KeepMouseSamples()
    {
        if (roundInputSettings != null || InputSystem.settings.disableRedundantEventsMerging ||
            SceneManager.GetActiveScene() != gameObject.scene) return;
        roundInputSettings = InputSystem.settings;
        roundInputSettings.disableRedundantEventsMerging = true;
    }

    private void RestoreInputSettings()
    {
        if (roundInputSettings == null) return;
        roundInputSettings.disableRedundantEventsMerging = false;
        roundInputSettings = null;
    }

    private void CaptureMouse(InputEventPtr inputEvent, InputDevice device)
    {
        if (phase != Phase.Playing || device is not Mouse mouse ||
            (!inputEvent.IsA<StateEvent>() && !inputEvent.IsA<DeltaStateEvent>())) return;
        bool moved = mouse.position.ReadValueFromEvent(inputEvent, out Vector2 point);
        bool clicked = mouse.leftButton.ReadValueFromEvent(inputEvent, out float pressed);
        if (!moved && !clicked) return;
        bool held = clicked ? pressed >= mouse.leftButton.pressPointOrDefault : mouse.leftButton.isPressed;
        if (!held && !mouse.leftButton.isPressed && !dragging) return;
        mouseSamples.Enqueue((moved ? point : mouse.position.ReadValue(),held));
    }

    private Fruit PickFruit()
    {
        int sum = 0;
        foreach (Fruit fruit in fruits) sum += fruit.weight;
        int roll = UnityEngine.Random.Range(0,Mathf.Max(sum,1));
        foreach (Fruit fruit in fruits) if ((roll -= fruit.weight) < 0) return fruit;
        return fruits[0];
    }

    private void Wave()
    {
        float difficulty = Mathf.Clamp01(elapsed/duration);
        int count = difficulty < .70f ? 2 : 3;
        int bombLane = bodies.Find(o => o.Bomb && !o.Used)?.Lane ?? -1;
        foreach (var item in launches) if (item.fruit == null) bombLane = item.lane;
        lanes.Clear();
        for (int i=0; i<5; i++) if (i != bombLane) lanes.Add(i);
        for (int i=0; i<count; i++)
        {
            int index = UnityEngine.Random.Range(0,lanes.Count);
            launches.Add((PickFruit(),lanes[index],elapsed+i*.12f));
            lanes.RemoveAt(index);
        }
        lanes.RemoveAll(lane => bodies.Exists(o => !o.Used && o.Lane == lane));
        if (bombLane < 0 && lanes.Count > 0 && elapsed >= nextBomb && elapsed < duration-1.8f &&
            (!firstBomb || UnityEngine.Random.value < .4f+difficulty*.28f || elapsed-nextBomb > 2))
        {
            launches.Add((null,lanes[UnityEngine.Random.Range(0,lanes.Count)],elapsed+.22f));
            firstBomb = true; nextBomb = elapsed+Range(2.5f,3.8f)-difficulty*.45f;
        }
        nextWave = elapsed+Mathf.Lerp(earlyInterval,lateInterval,difficulty)+Range(0,.08f);
    }

    private void Spawn(Fruit fruit,int lane)
    {
        float size = fruit?.size ?? 104, x = 104+lane*171+Range(-14,14), y = Height+size*.5f;
        float flightGravity = fruit == null ? gravity : gravity*Mathf.Lerp(1,lateFruitGravityMultiplier,elapsed/duration);
        float speed = Mathf.Sqrt(2*flightGravity*(y-Range(113,209)))*(fruit?.speed ?? 1.01f);
        float drift = Mathf.Clamp(x+Range(-39,39),80,Width-80)-x;
        bodies.Add(new Body { Fruit=fruit,Lane=lane,Size=size,Radius=fruit == null ? 36 : size*.33f,
            Point=new Vector2(x,y),Velocity=new Vector2(drift*flightGravity/speed,-speed),
            Gravity=flightGravity,Angle=Range(-21,21),Spin=Range(-132,132) });
        if (clock-lastToss > .17f)
        {
            lastToss = clock;
            Play(UnityEngine.Random.value < .5f ? "swish-2" : "swish-4",.27f,Range(.91f,1.13f));
        }
    }

    private void InputStroke()
    {
        if (mouseSamples.Count > 0)
        {
            while (phase == Phase.Playing && mouseSamples.Count > 0)
            {
                var sample = mouseSamples.Dequeue();
                StrokePoint(sample.position,sample.held);
            }
            mouseSamples.Clear();
            return;
        }
        var pointer = Pointer.current;
        if (pointer == null) return;
        var press = Mouse.current != null && pointer == Mouse.current ? Mouse.current.leftButton : pointer.press;
        if (press.isPressed || holding) StrokePoint(pointer.position.ReadValue(),press.isPressed);
    }

    private bool holding;
    private void StrokePoint(Vector2 screenPoint,bool held)
    {
        Layout(out float scale,out Vector2 offset);
        Vector2 point = (new Vector2(screenPoint.x,Screen.height-screenPoint.y)-offset)/scale-Arena.position;
        if (held && !holding)
        {
            dragging = new Rect(0,0,Width,Height).Contains(point);
            cursorStroke++;
            combo = 0; strokeDistance = lastCutDistance = 0; previous = point;
        }
        holding = held;
        if (dragging && (point-previous).sqrMagnitude >= 1)
        {
            Sweep(previous,point);
            previous = point;
        }
        if (!held) dragging = false;
    }

    private static float Contact(Vector2 start,Vector2 end,Vector2 center,float radius)
    {
        Vector2 direction = end-start, delta = start-center;
        float c = delta.sqrMagnitude-radius*radius;
        if (c <= 0) return 0;
        float a = direction.sqrMagnitude, b = Vector2.Dot(delta,direction);
        float discriminant = b*b-a*c;
        if (a <= 0 || discriminant < 0) return -1;
        float t = (-b-Mathf.Sqrt(discriminant))/a;
        return t >= 0 && t <= 1 ? t : -1;
    }

    private void Sweep(Vector2 start,Vector2 end)
    {
        Vector2 delta = end-start;
        float length = delta.magnitude;
        float near = 0, far = 1;
        if (!ClipAxis(start.x/Width,delta.x/Width,ref near,ref far) ||
            !ClipAxis(start.y/Height,delta.y/Height,ref near,ref far) || near >= far)
        {
            strokeDistance += length;
            return;
        }
        start += delta*near;
        end = start+delta*(far-near);
        trails.Add((start,end,clock+TrailLife,cursorStroke));
        if (clock-lastSwing > .18f && length > 6)
        {
            lastSwing = clock;
            Play("swish-"+UnityEngine.Random.Range(1,4),.42f,Range(.94f,1.15f));
        }
        contacts.Clear();
        foreach (Body body in bodies)
        {
            if (body.Used) continue;
            Vector2 position = body.HasShown ? body.ShownPoint : body.Point;
            float angle = body.HasShown ? body.ShownAngle : body.Angle;
            if (position.y-body.Size*.5f > Height || position.y+body.Size*.5f < 0) continue;
            float t = BodyContact(body,start,end,position,angle);
            if (t >= 0) contacts.Add((body,t));
        }
        contacts.Sort((a,b) => a.time != b.time ? a.time.CompareTo(b.time) : b.body.Bomb.CompareTo(a.body.Bomb));
        foreach (var hit in contacts)
        {
            if (phase != Phase.Playing) break;
            Body body = hit.body; body.Used = true;
            if (body.HasShown) { body.Point = body.ShownPoint; body.Angle = body.ShownAngle; }
            if (body.Bomb)
            {
                Burst(body.Point,Rose,47); Burst(body.Point,new Color(.56f,.55f,.51f),16,true);
                flash = .42f; shake = .54f;
                Play("explosion",1f); Finish(false,true);
                break;
            }
            Slice(body,delta.normalized,Vector2.Lerp(start,end,hit.time),strokeDistance+length*Mathf.Lerp(near,far,hit.time));
        }
        strokeDistance += length;
    }

    private float BodyContact(Body body,Vector2 start,Vector2 end,Vector2 position,float angle)
    {
        if (hitMasks.TryGetValue(body.Bomb ? "bomb" : body.Fruit.asset,out HitMask mask))
        {
            Vector2 center = new Vector2(.5f,.5f);
            Vector2 a = Rotate(start-position,-angle)/body.Size + center;
            Vector2 b = Rotate(end-position,-angle)/body.Size + center;
            return mask.Contact(a,b);
        }
        Vector2 offset = body.Bomb ? Rotate(new Vector2(0,body.Size*.13f),angle) : Vector2.zero;
        return Contact(start,end,position+offset,body.Bomb ? body.Radius : body.Size*.43f);
    }

    private void Slice(Body body,Vector2 direction,Vector2 contact,float at)
    {
        if (clock-lastCut > comboWindow || at-lastCutDistance > comboDistance) combo = 0;
        lastCut = clock; lastCutDistance = at; combo++;
        int bonus = Mathf.Min(16,(combo-1)*comboBonus), points = body.Fruit.points+bonus;
        score += points;
        Vector2 scorePoint = body.Point + Vector2.down * (body.Size*.35f);
        effects.Add(new Effect { Point=scorePoint,Velocity=new Vector2(0,-46),Color=bonus>0 ? Lime : body.Fruit.juice,
            Life=.8f,Total=.8f,Text="+"+points });
        if (bonus > 0)
        {
            comboText = $"COMBO ×{combo}  +{bonus}"; comboUntil = clock+.67f;
            Play("combo",.53f,Mathf.Min(1.4f,1+(combo-2)*.12f));
        }
        Vector2 normal = new Vector2(-direction.y,direction.x);
        float gap = body.Size*splitGap;
        Vector2 cutCenter = Vector2.Lerp(contact,body.Point,.67f);
        cuts.Add((cutCenter-direction*body.Size*.48f,cutCenter+direction*body.Size*.48f,clock+CutLife));
        for (int i=1; i<=2; i++)
        {
            int side = i==1 ? -1 : 1;
            effects.Add(new Effect { Art=body.Fruit.asset+"-"+i,Point=body.Point+normal*side*gap,
                Velocity=body.Velocity*.25f+normal*side*splitKick+new Vector2(0,-38),Size=body.Size*(body.Fruit.asset=="banana" ? .70f : .84f),
                Angle=body.Angle+side*13,Spin=side*195,Life=.92f,Total=.92f,Color=Color.white });
        }
        Splash(cutCenter,normal,body.Fruit.juice);
        float pitch = body.Fruit.asset switch { "watermelon" => .85f, "banana" => 1.16f, "strawberry" => 1.22f, _ => 1f };
        Play("slice-"+UnityEngine.Random.Range(1,5),.83f,pitch*Range(.96f,1.05f));
        if (score >= goal) Finish(true);
    }

    private void OnApplicationFocus(bool active)
    {
        if (active) return;
        dragging = holding = false;
        mouseSamples.Clear();
    }

    private void Update()
    {
        float dt = Mathf.Min(.10f,Time.unscaledDeltaTime);
        clock += dt;
        Animate(dt);
        if (phase == Phase.Countdown)
        {
            countdown -= dt;
            int beat = Mathf.CeilToInt(countdown);
            if (beat > 0 && beat != countBeat) Play("count",.55f,1.06f);
            countBeat = beat;
            if (countdown <= 0) { phase = Phase.Playing; Play("count",.65f,1.35f); }
        }
        else if (phase == Phase.Playing)
        {
            InputStroke();
            if (phase == Phase.Playing)
            {
                elapsed = Mathf.Min(duration,elapsed+dt);
                if (elapsed >= duration) Finish(false);
                else TickRound(dt);
            }
        }
        else if (phase == Phase.Ending && clock >= endAt)
        {
            phase = victory ? Phase.Won : Phase.Lost;
            if (bombHit) Play("lose",.60f);
            bossResult?.Invoke(victory);
        }
        bool lit = phase == Phase.Playing && soundOn && fuse.clip != null &&
            bodies.Exists(o => o.Bomb && !o.Used && o.Point.y < Height);
        if (lit && !fuse.isPlaying) fuse.Play();
        if (!lit && fuse.isPlaying) fuse.Stop();
    }

    private void TickRound(float dt)
    {
        if (elapsed >= nextWave) Wave();
        for (int i=launches.Count-1; i>=0; i--)
        {
            var item = launches[i];
            if (item.time > elapsed) continue;
            Spawn(item.fruit,item.lane);
            launches.RemoveAt(i);
        }
        foreach (Body body in bodies)
        {
            body.Point += body.Velocity*dt+Vector2.up*(.5f*body.Gravity*dt*dt);
            body.Velocity.y += body.Gravity*dt; body.Angle += body.Spin*dt;
        }
        bodies.RemoveAll(o => o.Used || (o.Velocity.y > 0 && o.Point.y > Height+o.Size));
        int second = Mathf.CeilToInt(duration-elapsed);
        if (phase == Phase.Playing && second <= warningSeconds && warningBeat != second)
        {
            warningBeat = second; Play("tick",.53f);
        }
    }
    #endregion

    #region Presentation
    private sealed class Effect
    {
        public Vector2 Point, Velocity;
        public Color Color;
        public float Size, Life, Total, Angle, Spin;
        public string Text, Art;
        public bool Smoke, Juice;
    }
    private readonly List<Effect> effects = new List<Effect>();
    private const float TrailLife = .145f, TrailLength = 248, TrailSpacing = 2.75f, CutLife = .11f;
    private int cursorStroke;
    private readonly List<(Vector2 start,Vector2 end,float until,int stroke)> trails = new();
    private readonly List<(Vector2 point,float distance,float life)> trailSamples = new();
    private readonly List<(Vector2 start,Vector2 end,float until)> cuts = new List<(Vector2,Vector2,float)>();
    private GUIStyle headline, heading, bodyText, small, left, scoreText, number, countdownStyle;
    private Texture2D glow, bladeCut, cursorBrush, juiceDrop;

    private void Burst(Vector2 point,Color color,int count,bool smoke=false)
    {
        for (int i=0; i<count; i++)
        {
            float angle=Range(0,Mathf.PI*2), life=smoke ? Range(.45f,1f) : Range(.2f,.65f);
            effects.Add(new Effect { Point=point,Color=color,Life=life,Total=life,Smoke=smoke,
                Size=smoke ? Range(14,32) : Range(3,8),
                Velocity=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*Range(45,smoke ? 125 : 252) });
        }
    }

    private void Splash(Vector2 point,Vector2 normal,Color color)
    {
        for (int i=0; i<18; i++)
        {
            Vector2 spray = Rotate(normal*(i%2==0 ? 1 : -1),Range(-58,58));
            float life = Range(.26f,.59f);
            effects.Add(new Effect { Point=point+spray*Range(4,16),Color=Color.Lerp(color,Color.white,.27f),
                Life=life,Total=life,Juice=true,Size=Range(6,11),Velocity=spray*Range(85,305)+new Vector2(0,-32) });
        }
    }

    private void Animate(float dt)
    {
        foreach (Effect p in effects)
        {
            p.Point += p.Velocity*dt;
            if (p.Text == null) p.Velocity.y += (p.Smoke ? -15 : p.Art == null ? 280 : 395)*dt;
            p.Angle += p.Spin*dt; p.Life -= dt;
        }
        effects.RemoveAll(p => p.Life <= 0);
        trails.RemoveAll(p => p.until <= clock);
        cuts.RemoveAll(p => p.until <= clock);
        flash = Mathf.Max(0,flash-dt*1.35f);
        shake = Mathf.Max(0,shake-dt);
    }

    private GUIStyle TextStyle(int px,bool bold=false,TextAnchor align=TextAnchor.MiddleCenter) =>
        new GUIStyle {font=vietnameseFont,fontSize=px,fontStyle=bold ? FontStyle.Bold : FontStyle.Normal,
            alignment=align,wordWrap=true};

    private void Styles()
    {
        headline=TextStyle(53,true,TextAnchor.MiddleLeft); heading=TextStyle(35,true);
        bodyText=TextStyle(17); small=TextStyle(14); left=TextStyle(17,true,TextAnchor.MiddleLeft);
        scoreText=TextStyle(22,true); number=TextStyle(24,true); countdownStyle=TextStyle(112,true);
        glow=new Texture2D(32,32,TextureFormat.RGBA32,false);
        var pixels=new Color[1024];
        for(int i=0;i<pixels.Length;i++)
        {
            float t=Mathf.Clamp01(1-Vector2.Distance(new Vector2(i%32,i/32),new Vector2(15.5f,15.5f))/15.5f);
            pixels[i]=new Color(1,1,1,t*t);
        }
        glow.SetPixels(pixels); glow.Apply();
        bladeCut = MakeBladeCutTexture();
        cursorBrush = MakeRadialTexture(false);
        juiceDrop = MakeRadialTexture(true);
    }

    private static Texture2D MakeBladeCutTexture()
    {
        const int width = 192, height = 128;
        var texture = new Texture2D(width,height,TextureFormat.RGBA32,false)
            { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        var pixels = new Color[width*height];
        var edge = new Color(.38f,.64f,.91f);
        for (int x=0; x<width; x++)
        {
            float along = (x+.5f)/width;
            float center = .27f+.43f*Mathf.Sqrt(along);
            float halfWidth = .35f*Mathf.Min(Mathf.Pow(along,1.15f),(1-along)*6f);
            for (int y=0; y<height; y++)
            {
                float across = Mathf.Abs((y+.5f)/height-center)/halfWidth;
                Color color = Color.Lerp(Color.white,edge,Mathf.SmoothStep(0,1,Mathf.InverseLerp(.24f,.73f,across)));
                color.a = 1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.29f,1f,across));
                pixels[y*width+x] = color;
            }
        }
        texture.SetPixels(pixels);
        texture.Apply(false,true);
        return texture;
    }

    private static Texture2D MakeRadialTexture(bool droplet)
    {
        const int size = 96;
        var texture = new Texture2D(size,size,TextureFormat.RGBA32,false)
            { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        var pixels = new Color[size*size];
        for (int y=0; y<size; y++)
        for (int x=0; x<size; x++)
        {
            Vector2 point = new Vector2((x+.5f)/size*2-1,(y+.5f)/size*2-1);
            float radius = point.magnitude;
            Color color = Color.Lerp(new Color(.91f,1,1),new Color(.20f,.60f,1),Mathf.SmoothStep(.0f,1f,radius));
            color.a = Mathf.Pow(Mathf.Clamp01(1-radius),2.2f);
            if (droplet)
            {
                float highlight = 1-Mathf.SmoothStep(0,1,Vector2.Distance(point,new Vector2(.22f,.25f))/.58f);
                float light = Mathf.Lerp(.67f,1,highlight);
                color = new Color(light,light,light,1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.64f,1,radius)));
            }
            pixels[y*size+x] = color;
        }
        texture.SetPixels(pixels);
        texture.Apply(false,true);
        return texture;
    }

    private static void Layout(out float scale,out Vector2 offset)
    {
        float fit=Mathf.Min(Screen.width/ReferenceResolution.x,Screen.height/ReferenceResolution.y);
        scale=Mathf.Max(.01f,fit*1.5f);
        offset=(new Vector2(Screen.width,Screen.height)-ReferenceResolution*fit)*.5f;
    }

    private void OnGUI()
    {
        if (headline == null) Styles();
        Layout(out float scale,out Vector2 offset);
        Matrix4x4 old=GUI.matrix;
        GUI.matrix=Matrix4x4.TRS(offset,Quaternion.identity,new Vector3(scale,scale,1));
        DrawArena();
        DrawArenaBorder(offset/scale);
        Label(new Rect(48,12,740,20),"BROTATO 2D",left,Lime);
        Label(new Rect(48,31,830,55),"Fruit Slice",headline,Cream);
        if (Button(new Rect(1087,34,145,33),soundOn ? "Âm thanh bật" : "Âm thanh tắt",false))
        {
            soundOn=!soundOn;
            if (soundOn && phase is Phase.Countdown or Phase.Playing)
            {
                music.UnPause();
                if (!music.isPlaying && music.clip != null) music.Play();
            }
            else { music.Pause(); fuse.Stop(); foreach (AudioSource voice in voices) voice.Stop(); }
        }
        Box(new Rect(48,91,900,51),Panel);
        Label(new Rect(65,96,192,36),$"{score} / {goal} điểm",left,Cream);
        Box(new Rect(267,114,354,8),new Color(.24f,.32f,.25f));
        Box(new Rect(267,114,354*Mathf.Clamp01((float)score/goal),8),Lime);
        float remaining=Mathf.Max(0,duration-elapsed);
        Label(new Rect(758,95,175,40),remaining.ToString("0.0",System.Globalization.CultureInfo.GetCultureInfo("vi-VN"))+" giây",
            scoreText,remaining<=warningSeconds ? Rose : Cream);
        DrawSidebar();
        Label(new Rect(50,676,860,32),"Giữ chuột trái và kéo để chém",left,Muted);
        GUI.matrix=old;
    }

    private static void DrawArenaBorder(Vector2 margin)
    {
        // Rotated IMGUI draws can escape the group clip. Cover the space outside the arena before drawing the HUD.
        Vector2 viewport = new Vector2(1280,720)+2*margin;
        Box(new Rect(-margin.x,-margin.y,viewport.x,Arena.yMin+margin.y),Dark);
        Box(new Rect(-margin.x,Arena.yMax,viewport.x,viewport.y-Arena.yMax-margin.y),Dark);
        Box(new Rect(-margin.x,Arena.yMin,Arena.xMin+margin.x,Arena.height),Dark);
        Box(new Rect(Arena.xMax,Arena.yMin,viewport.x-Arena.xMax-margin.x,Arena.height),Dark);
    }

    private void DrawSidebar()
    {
        Box(new Rect(967,91,265,333),Panel);
        Label(new Rect(983,101,210,29),"Bảng điểm",left,Cream);
        for(int i=0;i<fruits.Length;i++)
        {
            Fruit fruit=fruits[i]; float y=137+i*45;
            Image(fruit.asset,new Rect(981,y,36,36),Color.white);
            Label(new Rect(1023,y,137,36),fruit.label,left,Cream);
            Label(new Rect(1172,y,47,36),"+"+fruit.points,small,Lime);
        }
        if (bossResult == null)
        {
            Box(new Rect(967,437,265,80),Panel);
            Label(new Rect(981,445,163,30),"Ví thử nghiệm",left,Cream);
            Label(new Rect(1142,445,77,30),wallet.Balance+" xu",small,Lime);
            Label(new Rect(974,477,250,28),$"Chơi lại sau khi thua mất {retryCost} xu.",small,Muted);
        }
        Box(new Rect(967,530,265,85),Panel);
        Image("bomb",new Rect(976,546,48,48),Color.white);
        Label(new Rect(1030,533,177,35),"Tránh bom",left,Rose);
        Label(new Rect(1030,566,190,39),"Chém bom là thua. Bỏ lỡ quả không mất điểm.",small,Muted);
    }

    private void DrawArena()
    {
        GUI.BeginGroup(Arena);
        Box(new Rect(0,0,Width,Height),new Color(.19f,.12f,.08f));
        Image("wood-board",new Rect(0,0,Width,Height),Color.white,ScaleMode.ScaleAndCrop);
        Matrix4x4 stable=GUI.matrix;
        if(shake>0) GUI.matrix=stable*Matrix4x4.Translate(new Vector3(Mathf.Sin(clock*151)*shake*15,Mathf.Cos(clock*133)*shake*15,0));
        foreach(Body o in bodies)
        {
            if(o.Used) continue;
            if (Event.current.type == EventType.Repaint)
            {
                o.ShownPoint = o.Point;
                o.ShownAngle = o.Angle;
                o.HasShown = true;
            }
            SpinImage(o.Bomb ? "bomb" : o.Fruit.asset,o.Point,o.Size,o.Angle,Color.white);
            if(!o.Bomb) continue;
            Vector2 wick=o.Point+Rotate(new Vector2(.33f,-.31f)*o.Size,o.Angle);
            Draw(glow,Center(wick,27+Mathf.Abs(Mathf.Sin(clock*36))*20),new Color(1,.52f,.11f,.9f));
            if(o.Point.y<Height-18)
            {
                Rect tag=new Rect(o.Point.x-22,Mathf.Max(10,o.Point.y-o.Size*.49f-14),44,19);
                Box(tag,new Color(.17f,.08f,.04f,.96f)); Label(tag,"BOM",small,Rose);
            }
        }
        foreach(Effect p in effects)
        {
            Color tint=p.Color; tint.a=Mathf.Clamp01(p.Life/p.Total);
            if(p.Art!=null) SpinImage(p.Art,p.Point,p.Size,p.Angle,tint);
            else if(p.Text!=null)
            {
                Rect label=new Rect(p.Point.x-52,p.Point.y-40,104,34);
                Label(new Rect(label.x+2,label.y+2,label.width,label.height),p.Text,number,Dark);
                Label(label,p.Text,number,tint);
            }
            else if(p.Smoke) Draw(glow,Center(p.Point,p.Size*(1.8f-tint.a)),tint);
            else if(p.Juice)
            {
                float stretch = Mathf.Clamp(p.Velocity.magnitude*.045f,5,13);
                tint.a = Mathf.SmoothStep(0,1,tint.a);
                Vector2 tip = p.Velocity.normalized*stretch*.5f;
                DrawBlade(juiceDrop,p.Point-tip,p.Point+tip,p.Size,tint);
            }
            else Box(Center(p.Point,p.Size),tint);
        }
        if (Event.current.type == EventType.Repaint) DrawCursorTrail();
        foreach(var t in cuts)
        {
            float life = Mathf.Clamp01((t.until-clock)/CutLife);
            DrawBlade(bladeCut,t.start,t.end,Mathf.Lerp(17,39,life),new Color(1,1,1,life));
        }
        GUI.matrix=stable;
        if(flash>0) Box(new Rect(0,0,Width,Height),victory ? new Color(.84f,1,.47f,flash) : new Color(1,.63f,.26f,flash));
        if(clock<comboUntil) Label(new Rect(0,22,Width,45),comboText,heading,Lime);
        if(phase==Phase.Countdown)
        {
            Label(new Rect(0,149,Width,175),countBeat.ToString(),countdownStyle,Lime);
            Label(new Rect(0,329,Width,35),message,bodyText,Cream);
        }
        else if(phase is Phase.Ready or Phase.Won or Phase.Lost or Phase.Abandoned) Dialog();
        GUI.EndGroup();
    }

    private void Dialog()
    {
        Box(new Rect(0,0,Width,Height),new Color(.025f,.045f,.028f,.67f));
        Box(new Rect(240,145,420,240),Panel);
        if(phase is Phase.Won or Phase.Ready)
        {
            Image("orange",new Rect(368,152,58,58),Color.white);
            Image("watermelon",new Rect(413,145,73,73),Color.white);
            Image("strawberry",new Rect(476,156,52,52),Color.white);
        }
        string label=phase switch {Phase.Ready=>"Sẵn sàng chém?",Phase.Won=>"Chiến thắng!",
            Phase.Lost=>bombHit ? "Chém trúng bom" : "Hết giờ",_=>"Đã từ bỏ"};
        Label(new Rect(246,211,408,51),label,heading,phase==Phase.Won ? Lime : Cream);
        string detail=phase==Phase.Ready ? $"Giữ chuột trái và kéo qua hoa quả. Đạt {goal} điểm trong {duration:0} giây."
            : phase==Phase.Abandoned ? "Lượt chơi đã kết thúc." : $"Bạn đạt {score} / {goal} điểm.";
        Label(new Rect(259,265,382,42),detail,bodyText,Muted);
        if(phase==Phase.Ready && Button(new Rect(350,319,200,43),"Bắt đầu miễn phí",true))
        { Play("click",.52f); StartRound(); }
        else if(phase==Phase.Lost && bossResult == null)
        {
            bool canPay=!pendingPayment&&wallet.Balance>=retryCost;
            if(Button(new Rect(284,314,190,39),$"Chơi lại · {retryCost} xu",true,canPay)) Retry();
            if(Button(new Rect(490,314,121,39),"Từ bỏ",false)) { Play("click",.52f); phase=Phase.Abandoned; }
            if(message.Length>0 || !canPay)
                Label(new Rect(248,354,405,25),message.Length>0 ? message : "Ví thử nghiệm không đủ xu.",small,Rose);
        }
    }

    private bool Button(Rect r,string label,bool main,bool enabled=true)
    {
        Box(r,enabled ? main ? Lime : new Color(.20f,.30f,.22f) : new Color(.28f,.31f,.26f));
        Label(r,label,bodyText,main&&enabled ? Dark : Cream);
        return enabled && GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
    private static Vector2 Rotate(Vector2 v,float angle)
    {
        float t=angle*Mathf.Deg2Rad, s=Mathf.Sin(t), c=Mathf.Cos(t);
        return new Vector2(v.x*c-v.y*s,v.x*s+v.y*c);
    }
    private static Rect Center(Vector2 p,float size) => new Rect(p.x-size*.5f,p.y-size*.5f,size,size);
    private static void Label(Rect r,string s,GUIStyle style,Color color) { style.normal.textColor=color; GUI.Label(r,s,style); }
    private static void Box(Rect r,Color tint) => Draw(Texture2D.whiteTexture,r,tint);

    private void DrawCursorTrail()
    {
        int first = 0;
        while (first < trails.Count)
        {
            int last = first;
            while (last+1 < trails.Count && trails[last].stroke == trails[last+1].stroke &&
                (trails[last].end-trails[last+1].start).sqrMagnitude < .25f) last++;

            // Sample by distance so the brush stays smooth even when mouse events arrive unevenly.
            trailSamples.Clear();
            float walked = 0, next = 0;
            for (int i=last; i>=first && next<TrailLength; i--)
            {
                var segment = trails[i];
                float length = Vector2.Distance(segment.start,segment.end);
                if (length < .001f) continue;
                float life = Mathf.Clamp01((segment.until-clock)/TrailLife);
                while (next <= walked+length && next < TrailLength)
                {
                    Vector2 point = Vector2.Lerp(segment.end,segment.start,(next-walked)/length);
                    trailSamples.Add((point,next,life));
                    next += TrailSpacing;
                }
                walked += length;
            }

            float visibleLength = Mathf.Min(walked,TrailLength);
            for (int i=trailSamples.Count-1; i>=0; i--)
            {
                var sample = trailSamples[i];
                float taper = 1-Mathf.Clamp01(sample.distance/visibleLength);
                float tip = 1-Mathf.SmoothStep(0,1,sample.distance/20);
                float size = Mathf.Lerp(4,33,Mathf.Sqrt(taper))*Mathf.Lerp(1,.70f,tip);
                float opacity = Mathf.SmoothStep(0,1,sample.life)*taper;
                Draw(cursorBrush,Center(sample.point,size),new Color(1,1,1,opacity));
            }
            first = last+1;
        }
    }

    private static void Draw(Texture2D image,Rect r,Color tint,ScaleMode scale=ScaleMode.StretchToFill)
    {
        Color previous=GUI.color; GUI.color=tint; GUI.DrawTexture(r,image,scale,true); GUI.color=previous;
    }
    private void Image(string key,Rect r,Color tint,ScaleMode scale=ScaleMode.ScaleToFit)
    {
        if(art.TryGetValue(key,out Texture2D image)&&image!=null) Draw(image,r,tint,scale);
    }
    private void SpinImage(string key,Vector2 p,float size,float angle,Color tint)
    {
        Matrix4x4 old = GUI.matrix;
        GUI.matrix = RotateInArena(old,p,angle);
        Image(key,Center(p,size),tint);
        GUI.matrix = old;
    }
    private static void DrawBlade(Texture2D texture,Vector2 a,Vector2 b,float width,Color tint)
    {
        Matrix4x4 old = GUI.matrix;
        Vector2 v = b-a;
        GUI.matrix = RotateInArena(old,a,Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg);
        Draw(texture,new Rect(a.x,a.y-width*.5f,v.magnitude,width),tint);
        GUI.matrix = old;
    }

    private static Matrix4x4 RotateInArena(Matrix4x4 layout,Vector2 pivot,float angle)
    {
        // GUI.matrix uses layout coordinates, including the group's origin, before scaling to the screen.
        Vector3 layoutPivot = Arena.position+pivot;
        return layout * Matrix4x4.TRS(layoutPivot,Quaternion.Euler(0,0,angle),Vector3.one)
            * Matrix4x4.Translate(-layoutPivot);
    }
    #endregion
}
