using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class AudioPreviewCharacterDriver : MonoBehaviour
{
    [SerializeField] private Camera cameraView;
    [SerializeField] private MeleeController melee;
    [SerializeField] private AnimationClip idle, run, death, enemySlash, enemyBow;
    [SerializeField] private Texture2D[] gunSheets, gunPixelSheets;
    [SerializeField] private Material gunMaterial;
    [SerializeField] private Sprite pistol, bullet, arrow, dummySprite, playerSprite, staff, bowActor, redActor;
    [SerializeField] private Texture2D mageSheet, meteorAtlas;
    [SerializeField] private Material stageMaterial;
    [SerializeField] private Sprite[] bossEffects, bossActors;
    [SerializeField] private MageEffectLibrary mageEffects;
    private GunNewSkillArt gunEffects;
    private RenderTexture viewport;
    private AudioPreviewSourceTake sourceTake;
    private SpriteRenderer actor, target, prop, arena;
    private readonly List<SpriteRenderer> effects = new();
    private readonly Texture2D[] biome = new Texture2D[4];
    private readonly Sprite[] floors = new Sprite[4];
    private readonly Vector3 demoCenter = new(65, 0, -10);
    private Vector3 meleeCenter;
    private AudioPreviewEntry entry;
    private AudioPreviewVariant variant;
    private float previous, cueLength, visualLength;
    private bool meleeMode, isCast, isMusic, showDummy, showVfx, missed, usePlayerClip, passiveFired;
    private (float audio,float visual)[] anchors = Array.Empty<(float,float)>();
    private static readonly string[] Maps = {"Forest","Moon","Inferno","Tundra"};
    private static readonly int[] SourceSkills = {0,-2,-3,3,4,15,5,16,17,6,7,18,8,19,20,9,10,21,11,22,23,12,13,14};

    public RenderTexture Image => viewport;
    public Texture SourceImage { get; private set; }
    public bool WaitingForSource => sourceTake.Preparing;
    public void SkipSourceWait() => sourceTake.Disable();
    public void SetPlaySpeed(float speed) => previewSpeed=speed;
    private float previewSpeed=1;
    public Texture2D Background { get; private set; }
    public bool IsMelee => meleeMode;
    public string Phase => meleeMode ? melee.Phase : visualPhase;
    private string visualPhase;
    private bool revisedTimeStop;
    private Sprite mageSprite;
    private Sprite standingSprite;
    private readonly Sprite[] meteorFrames = new Sprite[40];
    public string VisualNote { get; private set; }
    public bool Ready => melee != null && melee.StudioReady;
    public bool EffectVisible => meleeMode ? melee.HasEffect : effects.Exists(fx => fx.enabled);

    private void Awake()
    {
        sourceTake=new AudioPreviewSourceTake(gameObject);
        melee.AudioStudio = true;
        var authoredCamera = cameraView.transform.position;
        meleeCenter = new Vector3(authoredCamera.x, authoredCamera.y, -10);
        viewport = new RenderTexture(960,540,24, RenderTextureFormat.ARGB32) {name = "Audio Studio View", filterMode = FilterMode.Point};
        viewport.Create();
        cameraView.targetTexture = viewport;
        cameraView.rect = new Rect(0,0,1,1);
        if (mageSheet != null && mageSheet.width == 1664 && mageSheet.height == 640)
        {
            // MageVisual uses row 2 and column 0 for idle facing right.
            mageSprite = Sprite.Create(mageSheet, new Rect(0, mageSheet.height - 3 * 160, 128, 160),
                new Vector2(.5f,.1f), 128f, 0, SpriteMeshType.FullRect);
        }
        arena = MakeSprite("Nền sân minh họa", -100);
        actor = MakeSprite("Diễn viên minh họa", 4);
        target = MakeSprite("Quái mục tiêu", 3);
        prop = MakeSprite("Vũ khí minh họa", 5);
        for (int i = 0; i < 12; i++) effects.Add(MakeSprite("VFX Studio " + i, 8+i));
        gunEffects = gameObject.AddComponent<GunNewSkillArt>();
        gunEffects.Setup(gunSheets, gunPixelSheets, gunMaterial);
        for (int i=0; i < Maps.Length; i++)
        {
            Texture2D art = biome[i] = Resources.Load<Texture2D>("BrotatoMenu/Maps/"+Maps[i].ToLowerInvariant());
            if (art != null)
                floors[i] = Sprite.Create(art, new Rect(0,0,art.width,art.height), new Vector2(.5f,.5f), art.height / 5.4f);
        }
    }

    private SpriteRenderer MakeSprite(string label, int order)
    {
        var child = new GameObject(label);
        child.transform.SetParent(transform, false);
        var renderer = child.AddComponent<SpriteRenderer>();
        if (stageMaterial != null) renderer.sharedMaterial = stageMaterial;
        renderer.sortingOrder = order;
        renderer.enabled = false;
        return renderer;
    }

    public void Prepare(AudioPreviewEntry selected, AudioPreviewVariant version, float duration, bool vfx, bool dummy, bool miss,
        bool audition = false)
    {
        entry = selected;
        variant = version;
        cueLength = Mathf.Max(.12f,duration);
        previous = 0;
        passiveFired = false;
        missed = miss;
        showDummy = dummy;
        showVfx = vfx;
        Background = null;
        arena.enabled = false;
        target.enabled = false;
        foreach (var effect in effects) effect.enabled = false;
        visualPhase = null;
        int id = entry.id;
        revisedTimeStop = id == 105 && variant.Approved;
        bool matchingTake = !revisedTimeStop && !miss && (id!=107 || version==selected.variants[0]) &&
                            AudioPreviewSourceTake.Exists(id);
        sourceTake.Set(id,audition && matchingTake);
        SourceImage=null;
        meleeMode = id is >=49 and <= 76 && Ready;
        isMusic = id != 141 && (entry.category == "Nhạc nền" || entry.category == "Môi trường");
        isCast = IsGun(id) || id is >=77 and <=107 or 109 or 112 or >=117 and <=125;
        anchors = Array.Empty<(float,float)>();
        if (meleeMode)
        {
            int form = id<=52 ? id-49 : id is >=56 and <=61 or 76 ? 1 :
                id is >=62 and <=67 or 74 ? 2 : id is >=68 and <=73 or 75 ? 3 : 0;
            int skill = id<=52 ? -1 : SourceSkills[id-53];
            if (skill is -2 or -3) melee.StudioPassive(skill == -2 ? 1 : 2,dummy && !miss,vfx);
            else melee.StudioPrepare(form, skill, dummy && !miss, vfx);
            visualLength = skill is -2 or -3 ? cueLength : melee.StudioDuration;
            anchors = Anchors(id);
            VisualNote = id switch
            {
                53 => "Pose Kiếm Lướt gốc · cue mới là Phong Ảnh Trảm. Dùng để so nhịp, hình thức proc khác bản lướt.",
                54 or 55 => "VFX proc Rev2 thật · kích hoạt bằng fixture Studio. Pose đánh thường dùng để minh họa.",
                56 or 62 or 68 or >=74 => "Pose, VFX và vùng trúng từ sân Cận chiến · có neo chính theo mốc WAV.",
                66 or 69 or 71 or 73 when variant.Approved => "Pose và VFX của chiêu thật. Các pha chính bám mốc bản phối đã duyệt.",
                _ => "Pose/VFX của sân Cận chiến. Scale theo thời lượng WAV khi chưa có neo riêng."
            };
            actor.enabled = target.enabled = prop.enabled = false;
            return;
        }

        int map = Array.IndexOf(Maps, variant.biome);
        if (id is >=134 and <=137) map = id-134;
        if (map>=0 && (isMusic || id==10)) Background = biome[map];
        else if (id==145) Background = biome[Mathf.Max(0, Array.FindIndex(entry.variants, item=>item==variant))%4];
        else if (id==138) Background = Resources.Load<Texture2D>("BrotatoMenu/Home/Battlefield");
        else if (id==139) Background = biome[Mathf.Max(0, Array.FindIndex(entry.variants, item=>item==variant))%4];
        else if (id==140) Background = biome[Mathf.Clamp(Array.FindIndex(entry.variants, item=>item==variant)+1,1,3)];
        if (!isMusic && entry.category!="Menu và UI")
        {
            int floor = map>=0 ? map : id switch { >=112 and <=113 or >=123 and <=125 => 3, >=120 and <=122 => 2, >=117 and <=119 => 1, _ => 0 };
            arena.sprite = floors[floor];
            arena.enabled = arena.sprite!=null;
            arena.transform.position = demoCenter + Vector3.forward*12;
        }
        actor.sprite = id switch
        {
            >=77 and <=107 => mageSprite,
            112 or 113 => bowActor,
            >=114 and <=116 => redActor,
            >=117 and <=125 when bossActors?.Length==3 => bossActors[(id-117)/3],
            >=108 and <=111 => dummySprite,
            _ => playerSprite
        };
        if (actor.sprite==null) actor.sprite = playerSprite;
        standingSprite = actor.sprite;
        FitHeight(actor, id is >=117 and <=125 ? 1.85f : 1.45f);
        usePlayerClip = id<77 || id>125;
        actor.enabled = !isMusic && entry.category!="Menu và UI" && actor.sprite!=null;
        prop.sprite = IsGun(id) ? pistol : id is >=77 and <=107 ? staff : null;
        prop.enabled = actor.enabled && prop.sprite!=null;
        target.sprite = id is 109 or 112 or >=117 and <=125 ? playerSprite : dummySprite;
        FitHeight(target, 1.15f);
        VisualNote = id switch
        {
            1 or 7 or 142 => "Animation Run/Death/Idle thật của nhân vật.",
            >=117 and <=125 => "Sprite và hình hiệu ứng Boss từ dự án. Chuyển động dựng theo cue, chờ AI/animation tích hợp.",
            >=77 and <=107 => "Form Pháp sư và atlas VFX thật. Động tác, đường bay và va chạm dựng theo mốc WAV.",
            _ when IsGun(id) => "Sprite Súng và atlas sẵn có. Loạt bắn và điểm trúng dựng theo mốc WAV.",
            _ when isMusic => "Ảnh nền theo tài nguyên của dự án, dùng trong lúc nghe loop.",
            _ when entry.category=="Menu và UI" => "Điều khiển UI mẫu để thử di chuột, nhấn và xác nhận.",
            _ => "Sprite thật. Dùng clip gần nhất hoặc sprite đứng yên khi hành động chưa có animation."
        };
        if(revisedTimeStop)
            VisualNote="VFX Pháp sư của dự án. Sân dựng mốc khóa và mở khóa theo hai phần của bản thu.";
        else if(matchingTake)
            VisualNote="Take từ scene nguồn · hình/timing của fixture đã ghi. Tắt một lớp hình để xem riêng sân minh họa.";
        else if(id is >=45 and <=48 or >=105 and <=107)
            VisualNote="Sân dùng sprite và VFX của dự án khi không có take nguồn cho biến thể hoặc trạng thái này.";
    }

    private static void FitHeight(SpriteRenderer renderer, float height)
    {
        if (renderer.sprite != null)
            renderer.transform.localScale = Vector3.one * (height / Mathf.Max(.05f, renderer.sprite.bounds.size.y));
    }

    private (float,float)[] Anchors(int id)
    {
        // Skill catalog inserts Prepare before the authored action list.
        float B(int action, float u = 0) => melee.StudioTimeOf(action+1,u);
        if (variant.Approved)
        {
            switch (id)
            {
                case 66: return new[] {(.669f,B(3)),(.821f,B(4))};
                case 69: return new[] {(.29f,B(3)),(.55f,B(4))};
                case 71: return new[] {(.15f,B(1)),(.30f,B(2)),(1.70f,B(3)),(2.50f,visualLength)};
                case 73: return new[] {(.04f,B(1)),(.31f,B(1,.65f)),(.56f,B(2)),(.70f,B(2,.65f))};
            }
        }
        return id switch
        {
            49 or 50 or 51 or 52 => Array.Empty<(float,float)>(),
            53 => new[] {(.225f,.225f),(.30f,.30f),(.45f,.45f),(.525f,.525f),(.675f,.675f)},
            55 => new[] {(.14f,.08f),(.36f,.22f),(.48f,.275f)},
            56 => new[] {(.17f,B(1)),(.28f,B(2)),(.36f,B(3)),(.50f,B(4)),(.59f,B(5))},
            62 => new[] {(.24f,B(1)),(.41f,B(2))},
            68 => new[] {(.13f,B(1)),(.32f,B(2))},
            74 => new[] {(.40f,B(1)),(.53f,B(2)),(.77f,B(3))},
            75 => new[] {(.38f,B(2)),(.97f,B(4)),(1.81f,B(7))},
            76 => new[] {(.29f,B(1)),(.50f,B(1,.43f)),(.76f,B(2)),(.97f,B(2,.43f)),(1.14f,B(3)),(1.30f,B(4)),(1.42f,B(5))},
            _ => Array.Empty<(float,float)>()
        };
    }

    private float MapTime(float time)
    {
        float a=0, b=0;
        foreach(var (audio, visual) in anchors)
        {
            if(time <= audio) return Mathf.Lerp(b,visual,Mathf.InverseLerp(a,audio,time));
            a=audio; b=visual;
        }
        return Mathf.Lerp(b,visualLength,Mathf.InverseLerp(a,Mathf.Max(a+.05f,cueLength),time));
    }

    public void Sample(float time, bool animate, bool vfx, bool dummy, float zoom, bool playing)
    {
        if (entry == null) return;
        sourceTake.Sample(time,previewSpeed,playing);
        SourceImage=animate && vfx && dummy ? sourceTake.Texture : null;
        showDummy = dummy;
        showVfx = vfx;
        foreach (var fx in effects) fx.enabled = false;
        if (meleeMode)
        {
            float visual = MapTime(time);
            if (playing && !passiveFired && (entry.id==54 || entry.id==55 && time>=.14f))
            {
                passiveFired=true;
                melee.StudioFirePassive();
            }
            melee.StudioSample(visual, Mathf.Max(0,visual-previous), showVfx, showDummy && !missed,
                !animate || entry.id is 54 or 55);
            previous = visual;
            cameraView.transform.position = meleeCenter + new Vector3(
                entry.id is 75 ? 2.4f : entry.id is 74 or 76 ? 1.6f : 1.05f,
                entry.id==74 ? -.68f : entry.id==71 ? .68f : 0,0);
            float framing = entry.id switch
            {
                74 => 4.55f,
                >=75 => 4f,
                56 or 60 or 61 or 69 or 70 or 71 or 72 or 73 => 2.8f,
                _ => 2.25f
            };
            cameraView.orthographicSize = framing / zoom;
            return;
        }
        cameraView.transform.position = demoCenter;
        cameraView.orthographicSize = 2.25f / zoom;
        if (arena.enabled)
            arena.transform.localScale = Vector3.one * Mathf.Max(1, (5.4f * 960 / 540) / arena.sprite.bounds.size.x) / zoom;
        if (isMusic || entry.category=="Menu và UI") return;
        target.enabled = showDummy && isCast && !missed;
        target.color = Color.white;
        Vector3 origin = demoCenter + new Vector3(-1.38f,-.35f,10);
        Vector3 hit = demoCenter + new Vector3(1.62f,-.32f,10);
        float sample = animate ? time : 0;
        if (usePlayerClip)
        {
            bool defeat = entry.id is 7 or 12 || entry.id==141 && variant.name.Contains("Thất bại");
            AnimationClip clip = defeat && (playing || time>0) && animate ? death :
                entry.id is 1 or 142 && playing && animate ? run : idle;
            if(clip!=null) clip.SampleAnimation(actor.gameObject, clip==death ? Mathf.Min(sample,clip.length) : Mathf.Repeat(sample,Mathf.Max(.01f,clip.length)));
        }
        float castAge = playing && animate ? TimeSinceCast(time) : float.PositiveInfinity;
        float recoil = 1-Mathf.Clamp01(castAge/.18f);
        AnimationClip enemyAttack = entry.id==109 ? enemySlash : entry.id==112 ? enemyBow : null;
        if (enemyAttack!=null)
        {
            actor.sprite = standingSprite;
            if (castAge<enemyAttack.length) enemyAttack.SampleAnimation(actor.gameObject, castAge);
            FitHeight(actor, 1.45f);
        }
        float travel = entry.id is 1 or 2 or 142 ? Mathf.PingPong(sample*1.15f,1.0f) : 0;
        float jump = entry.id==3 ? Mathf.Sin(Mathf.PI*Mathf.Clamp01((sample-.1f)/.37f))*.76f : 0;
        actor.transform.position = origin+new Vector3(travel-recoil*.29f,jump,0);
        bool mage = entry.id is >=77 and <=107;
        prop.transform.position = actor.transform.position+(mage ? new Vector3(.49f,.47f,0) : new Vector3(.44f,.02f,0));
        prop.transform.localRotation = Quaternion.Euler(0,0,mage ? -18f*recoil : 9f*recoil);
        prop.transform.localScale = Vector3.one*.8f;
        target.transform.position = hit;
        if (revisedTimeStop)
        {
            float release = variant.layers[1].marks[0];
            visualPhase = !playing && time==0 ? "Sẵn sàng" : time<release ? "Khóa thời gian" : "Thời gian chạy lại";
            if (playing && time<release && target.enabled)
                target.color = new Color(.72f,.69f,1);
            if (playing && animate && time>=release)
                target.transform.position = hit + Vector3.left * (.42f * Mathf.Clamp01((time-release)/.45f));
            if (playing && showVfx)
                ShowEffect(time<release ? MageEffectId.TimeStop : MageEffectId.Implosion,
                    time<release ? Mathf.Min(time,.8f) : time-release, (origin+hit)*.5f, 3.1f);
            return;
        }
        if (!playing || SourceImage!=null) return;
        bool ongoing = showVfx && ShowOngoingGunEffect(time, hit);
        bool hasActionMarks = RenderEvents(time,origin,hit, ongoing ? 1 : 0);
        if (!hasActionMarks && !ongoing && showVfx)
        {
            if (IsGun(entry.id) && time<(entry.id==38 ? cueLength : .6f))
                ShowEffect(GunFrame(entry.id,false,time),
                    entry.id is 38 or 45 or 46 or 47 or 48 ? hit : origin+Vector3.right*.6f, 2f);
            else if (mage)
                ShowEffect(MageClip(entry.id,entry.id is 91 or 96,false),
                    time, entry.id is 78 or 105 or 107 ? origin : hit, 1.65f);
            else if (entry.id is >=117 and <=125 && bossEffects?.Length==9 && time<.65f)
                ShowEffect(bossEffects[entry.id-117], hit, 2f);
        }
    }

    private void ShowEffect(MageEffectId effect, float time, Vector3 position, float width)
    {
        if (mageEffects != null && time<.85f)
            ShowEffect(mageEffects.GetFrame(effect, Mathf.FloorToInt(time*30)), position, width);
    }

    private void ShowEffect(Sprite sprite, Vector3 position, float width)
    {
        if (sprite==null) return;
        var effect = effects[0];
        effect.sprite = sprite;
        effect.color = Color.white;
        effect.transform.position = position;
        effect.transform.localScale = Vector3.one * (width/Mathf.Max(.1f,sprite.bounds.size.x));
        effect.enabled = true;
    }

    private float TimeSinceCast(float time)
    {
        float latest = -1;
        foreach (var layer in variant.layers ?? Array.Empty<AudioPreviewLayer>())
            if (layer.label.StartsWith("Thi triển"))
                foreach (var mark in layer.marks ?? Array.Empty<float>())
                    if (mark<=time) latest=Mathf.Max(mark,latest);
        return latest<0 ? float.PositiveInfinity : time-latest;
    }

    private bool ShowOngoingGunEffect(float time, Vector3 position)
    {
        var (clip, frames) = entry.id switch
        {
            45 => (GunNewSkillArt.Clip.BlizzardVortex, 60),
            47 => (GunNewSkillArt.Clip.EnergyCore, 72),
            48 => (GunNewSkillArt.Clip.CageField, 48),
            _ => (default, 0)
        };
        if (frames==0) return false;
        float start = .1f, end = cueLength;
        foreach (var layer in variant.layers ?? Array.Empty<AudioPreviewLayer>())
        {
            if (layer.marks==null || layer.marks.Length==0) continue;
            if (layer.label.StartsWith("Di chuyển")) start = layer.marks[0];
            if (layer.label.StartsWith("Dư âm")) end = layer.marks[0];
        }
        if (time<start || time>=end) return false;
        ShowEffect(gunEffects.Loop(clip,time-start,30f,0,frames), position, 2.6f);
        return true;
    }

    private bool RenderEvents(float time, Vector3 origin, Vector3 hit, int slot)
    {
        int id=entry.id;
        bool hasActionMarks=false;
        foreach(var layer in variant.layers ?? Array.Empty<AudioPreviewLayer>())
        {
            bool contact = layer.label.StartsWith("Va chạm");
            bool travel = layer.label.StartsWith("Di chuyển");
            bool cast = layer.label.StartsWith("Thi triển");
            if (!contact && !travel && !cast || missed && contact) continue;
            foreach(float mark in layer.marks ?? Array.Empty<float>())
            {
                hasActionMarks=true;
                float age=time-mark;
                if(age < 0 || age > (travel ? .52f : .40f)) continue;
                if (travel && id is 45 or 47 or 48) continue; // Maintained for its full duration by the field renderer.
                if(contact && target.enabled && age<.085f) target.color = new Color(1,.49f,.34f);
                if(!showVfx || slot>=effects.Count) continue;
                Sprite sprite;
                if(IsGun(id))
                    sprite = travel && id<30 ? bullet : GunFrame(id,contact,age);
                else if(id==112)
                    sprite = travel ? arrow : null;
                else if(id is >=77 and <=107 && mageEffects != null)
                    sprite = mageEffects.GetFrame(MageClip(id,contact,travel),Mathf.FloorToInt(age*40));
                else if(id is >=117 and <=125 && bossEffects?.Length==9)
                    sprite = bossEffects[id-117];
                else continue;
                if(sprite==null) continue;
                var effect=effects[slot++];
                effect.enabled = true;
                effect.sprite = sprite;
                effect.color = new Color(1,1,1,1-Mathf.Clamp01((age-.19f)/.34f));
                bool atTarget = contact || id is 45 or 46 or 47 or 48 or 106;
                effect.transform.position = atTarget ? hit : travel ? Vector3.Lerp(origin+Vector3.right*.55f,hit,age/.46f) : origin+Vector3.right*.57f;
                float width = id switch
                {
                    112 => .65f,
                    >=45 and <=48 or >=105 and <=107 or >=117 and <=125 => 2.4f,
                    _ => 1.5f
                };
                effect.transform.localScale = Vector3.one*(width/Mathf.Max(.1f,sprite.bounds.size.x));
            }
        }
        return hasActionMarks;
    }

    private static bool IsGun(int id) => id is >=20 and <=48 || id==115 || id==144;

    private Sprite GunFrame(int id, bool hit, float age)
    {
        if (id!=46 || meteorAtlas==null)
            return gunEffects.Frame(GunClip(id,hit), Mathf.FloorToInt(age*36));
        int start = hit ? 19 : 0;
        int last = hit ? meteorFrames.Length-1 : 18;
        int frame = Mathf.Min(last, start + Mathf.FloorToInt(age*40));
        if (meteorFrames[frame]==null)
        {
            var rect = new Rect(frame%12*272, meteorAtlas.height-(frame/12+1)*232, 272, 232);
            meteorFrames[frame] = Sprite.Create(meteorAtlas, rect,
                new Vector2(150f/272f, 1f-208f/232f), 60f, 0, SpriteMeshType.FullRect);
        }
        return meteorFrames[frame];
    }

    private static GunNewSkillArt.Clip GunClip(int id, bool hit) => id switch
    {
        23 or 29 or 33 or 46 => hit ? GunNewSkillArt.Clip.PlasmaExplosion : GunNewSkillArt.Clip.Rocket,
        30 => GunNewSkillArt.Clip.Sweep,
        31 => GunNewSkillArt.Clip.Fireball,
        32 => GunNewSkillArt.Clip.Breath,
        34 => GunNewSkillArt.Clip.ChainLightning,
        35 => GunNewSkillArt.Clip.HealRing,
        36 => GunNewSkillArt.Clip.Quake,
        37 => GunNewSkillArt.Clip.BallLightning,
        38 => GunNewSkillArt.Clip.SkyCircle,
        39 => GunNewSkillArt.Clip.Shield,
        40 => GunNewSkillArt.Clip.Saw,
        41 => GunNewSkillArt.Clip.HotMuzzle,
        42 => GunNewSkillArt.Clip.DecayHit,
        43 => GunNewSkillArt.Clip.Portal,
        44 => GunNewSkillArt.Clip.AnchorSnap,
        45 => GunNewSkillArt.Clip.BlizzardVortex,
        47 => GunNewSkillArt.Clip.EnergyCore,
        48 => hit ? GunNewSkillArt.Clip.CageCollapse : GunNewSkillArt.Clip.CageField,
        _ => hit ? GunNewSkillArt.Clip.Impact : GunNewSkillArt.Clip.HotMuzzle
    };

    private static MageEffectId MageClip(int id, bool hit, bool travel) => id switch
    {
        78 => MageEffectId.Heal,
        79 => MageEffectId.Shockwave,
        80 => MageEffectId.Gravity,
        >=81 and <=86 => hit ? MageEffectId.Explosion : MageEffectId.Fireball,
        >=87 and <=92 => hit ? MageEffectId.Freeze : MageEffectId.IceBreath,
        >=93 and <=98 => hit ? MageEffectId.Smite : MageEffectId.LightPillar,
        >=99 and <=104 => hit ? MageEffectId.Curse : MageEffectId.DarkMissile,
        105 => hit ? MageEffectId.Implosion : MageEffectId.TimeStop,
        106 => MageEffectId.StarFall,
        107 => travel ? MageEffectId.ArcaneMissiles : MageEffectId.ArcaneOrb,
        _ => hit ? MageEffectId.Smite : MageEffectId.ArcaneMissiles
    };

    private void OnDestroy()
    {
        sourceTake?.Disable();
        if (mageSprite!=null) Destroy(mageSprite);
        foreach (var frame in meteorFrames)
            if (frame!=null) Destroy(frame);
        foreach (var floor in floors)
            if (floor != null) Destroy(floor);
        if (viewport!=null) {viewport.Release(); Destroy(viewport);}
    }
}
