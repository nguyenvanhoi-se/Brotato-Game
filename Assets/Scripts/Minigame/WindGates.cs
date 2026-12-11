using UnityEngine;
using UnityEngine.InputSystem;

public sealed class WindGates : MonoBehaviour
{
    private const string SharedAssets = "Minigame/FruitSlice/";
    private const float Width = 900;
    private const float Height = 520;
    private const float Step = 1f / 120f;
    private const int RetryCost = 50;

    [SerializeField] private Font vietnameseFont;

    private enum Phase { Lobby, Countdown, Flying, Won, Lost, Abandoned }

    private readonly WindGateRound round = new WindGateRound();
    private Phase phase;
    internal System.Action<bool> BossResult { private get; set; }
    private WindGateDifficulty difficulty;
    private int coins = 150;
    private float countdown;
    private float accumulatedTime;
    private float sceneryTime;
    private bool tookFlight;
    private Texture2D board;
    private Texture2D bird;
    private AudioSource music;
    private AudioSource sounds;
    private AudioClip click, count, coin, flap, clear, win, lose;
    private GUIStyle title, body, small, buttonText;

    private static readonly Color Ink = new Color32(18, 31, 37, 255);
    private static readonly Color Cream = new Color32(255, 244, 211, 255);
    private static readonly Color Mint = new Color32(181, 245, 194, 255);
    private static readonly Color Mist = new Color32(211, 229, 222, 255);

    private void Awake()
    {
        var display = new GameObject("Wind Gates Camera");
        display.transform.SetParent(transform, false);
        var camera = display.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Ink;
        camera.cullingMask = 0;
        display.AddComponent<AudioListener>();

        board = Resources.Load<Texture2D>(SharedAssets + "Sprites/wood-board");
        bird = Resources.Load<Texture2D>("Minigame/WindGatesBird");
        music = gameObject.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.loop = true;
        music.volume = .18f;
        music.clip = LoadSound("orchard-loop");
        sounds = gameObject.AddComponent<AudioSource>();
        sounds.playOnAwake = false;

        click = LoadSound("click");
        count = LoadSound("count");
        coin = LoadSound("coins");
        flap = LoadSound("swish-1");
        clear = LoadSound("tick");
        win = LoadSound("win");
        lose = LoadSound("lose");
    }


    private static AudioClip LoadSound(string name) =>
        Resources.Load<AudioClip>(SharedAssets + "Audio/" + name);

    private void Play(AudioClip clip, float volume = .65f)
    {
        if (clip != null)
            sounds.PlayOneShot(clip, volume);
    }

    private void StartRound()
    {
        round.Reset(Random.Range(0, int.MaxValue), difficulty);
        phase = Phase.Countdown;
        countdown = 3f;
        accumulatedTime = sceneryTime = 0f;
        tookFlight = false;
        if (music.clip != null)
            music.Play();
        Play(count);
    }

    private void Retry()
    {
        if (phase != Phase.Lost || coins < RetryCost)
            return;

        coins -= RetryCost;
        StartRound();
        Play(coin);
    }

    private void Abandon()
    {
        phase = Phase.Abandoned;
        Play(click);
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        bool confirm = keyboard?.enterKey.wasPressedThisFrame == true;
        if (phase == Phase.Lobby || phase == Phase.Lost)
        {
            if (keyboard?.digit1Key.wasPressedThisFrame == true)
                SelectDifficulty(WindGateDifficulty.Easy);
            if (keyboard?.digit2Key.wasPressedThisFrame == true)
                SelectDifficulty(WindGateDifficulty.Medium);
            if (keyboard?.digit3Key.wasPressedThisFrame == true)
                SelectDifficulty(WindGateDifficulty.Hard);
        }
        if (phase == Phase.Lobby)
        {
            if (confirm)
                StartRound();
            return;
        }

        if (phase == Phase.Lost && BossResult == null)
        {
            if (keyboard?.escapeKey.wasPressedThisFrame == true)
                Abandon();
            else if (confirm)
                Retry();
            return;
        }

        float deltaTime = Mathf.Min(Time.unscaledDeltaTime, .1f);
        if (phase == Phase.Countdown)
        {
            int previousBeat = Mathf.CeilToInt(countdown);
            countdown -= deltaTime;
            if (countdown <= 0)
                phase = Phase.Flying;
            else if (Mathf.CeilToInt(countdown) != previousBeat)
                Play(count);
            return;
        }

        if (phase != Phase.Flying)
            return;

        var mouse = Mouse.current;
        bool clickInArena = mouse?.leftButton.wasPressedThisFrame == true &&
            ArenaContains(mouse.position.ReadValue());
        if (keyboard?.spaceKey.wasPressedThisFrame == true || clickInArena)
        {
            // Lần nhấn đầu tiên thả tàu, các lần tiếp theo tạo lực nâng.
            if (tookFlight)
                round.Flap();
            tookFlight = true;
            Play(flap, .22f);
        }

        if (!tookFlight)
            return;

        sceneryTime += deltaTime;
        accumulatedTime += deltaTime;
        int clearedBefore = round.Passed;
        while (accumulatedTime >= Step && !round.Won && !round.Lost)
        {
            accumulatedTime -= Step;
            round.Tick(Step);
        }

        if (round.Won || round.Lost)
        {
            phase = round.Won ? Phase.Won : Phase.Lost;
            music.Stop();
            Play(round.Won ? win : lose);
            BossResult?.Invoke(round.Won);
        }
        else if (round.Passed > clearedBefore)
        {
            Play(clear, .6f);
        }
    }

    private static float ScreenScale => Mathf.Min(Screen.width / Width, Screen.height / Height);
    private static Vector2 ScreenOffset(float scale) =>
        new Vector2((Screen.width - Width * scale) / 2, (Screen.height - Height * scale) / 2);

    private static bool ArenaContains(Vector2 screenPoint)
    {
        float scale = ScreenScale;
        var point = new Vector2(screenPoint.x, Screen.height - screenPoint.y);
        var local = (point - ScreenOffset(scale)) / scale;
        return new Rect(20, 64, WindGateRound.Width, WindGateRound.Height).Contains(local);
    }

    private void OnGUI()
    {
        if (title == null)
        {
            title = TextStyle(40, FontStyle.Bold);
            body = TextStyle(20, FontStyle.Normal);
            small = TextStyle(16, FontStyle.Bold);
            buttonText = TextStyle(19, FontStyle.Bold);
        }

        Matrix4x4 previous = GUI.matrix;
        float scale = ScreenScale;
        GUI.matrix = Matrix4x4.TRS(ScreenOffset(scale), Quaternion.identity, new Vector3(scale, scale, 1));
        Fill(new Rect(0, 0, Width, Height), Ink);
        if (board != null)
            GUI.DrawTexture(new Rect(0, 0, Width, Height), board, ScaleMode.ScaleAndCrop);

        if (phase == Phase.Flying || phase == Phase.Countdown)
            DrawFlight();
        else
            DrawMenu();

        GUI.matrix = previous;
    }

    private void DrawMenu()
    {
        Fill(new Rect(0, 0, Width, Height), new Color(0, 0, 0, .22f));
        if (BossResult == null)
        {
            Frame(new Rect(762, 24, 114, 42));
            Label(new Rect(762, 24, 114, 42), $"{coins} xu", small, Cream);
        }

        Frame(new Rect(180, 76, 540, 368));
        Fill(new Rect(180, 76, 540, 3), Mint);
        bool lobby = phase == Phase.Lobby;
        if (lobby)
            DrawBird(new Rect(416, 92, 68, 64));

        string heading = phase switch
        {
            Phase.Lobby => "Vượt Cổng Gió",
            Phase.Won => "Hoàn thành!",
            Phase.Lost => "Va chạm!",
            _ => "Đã từ bỏ"
        };
        Label(new Rect(200, 155, 500, 55), heading, title, phase == Phase.Won ? Mint : Cream);
        string description = lobby
            ? $"Bay qua {WindGateRound.Goal} cổng để hoàn thành."
            : $"Đã vượt {round.Passed}/{WindGateRound.Goal} cổng.";
        Label(new Rect(200, 207, 500, 32), description, body, Mist);

        if (lobby || (phase == Phase.Lost && BossResult == null))
            DrawDifficultySelector();

        if (lobby)
        {
            if (Button(new Rect(319, 346, 262, 48), BossResult == null ? "Bắt đầu miễn phí" : "Bắt đầu", true))
            {
                Play(click);
                StartRound();
            }
        }
        else if (phase == Phase.Lost && BossResult == null)
        {
            bool canPay = coins >= RetryCost;
            if (Button(new Rect(270, 346, 224, 48), $"Chơi lại · {RetryCost} xu", true, canPay))
                Retry();
            if (Button(new Rect(506, 346, 124, 48), "Từ bỏ", false))
                Abandon();

            Label(new Rect(200, 403, 500, 24), canPay
                ? "Enter để chơi lại · Esc để từ bỏ"
                : "Không đủ xu để chơi lại", small, Mist);
        }
    }

    private void SelectDifficulty(WindGateDifficulty value)
    {
        if (difficulty == value)
            return;

        difficulty = value;
        Play(click, .42f);
    }

    private static string DifficultyName(WindGateDifficulty value) => value switch
    {
        WindGateDifficulty.Medium => "Vừa",
        WindGateDifficulty.Hard => "Khó",
        _ => "Dễ"
    };

    private void DrawDifficultySelector()
    {
        Label(new Rect(200, 239, 500, 24), "Độ khó", small, Cream);
        for (int i = 0; i < 3; i++)
        {
            var option = (WindGateDifficulty)i;
            if (Button(new Rect(243 + i * 140, 268, 134, 44), $"{i + 1} · {DifficultyName(option)}",
                    option == difficulty))
                SelectDifficulty(option);
        }

        string detail = difficulty switch
        {
            WindGateDifficulty.Medium => "Các khe bay lệch cao thấp rõ hơn.",
            WindGateDifficulty.Hard => "Một số cột sẽ co giãn lúc chim tới gần.",
            _ => "Độ cao các khe thay đổi nhẹ."
        };
        Label(new Rect(200, 316, 500, 23), detail, small, Mist);
    }

    private void DrawFlight()
    {
        Frame(new Rect(20, 12, Width - 40, 44));
        Label(new Rect(30, 12, 215, 44), "Vượt Cổng Gió", body, Cream);
        Label(new Rect(320, 12, 260, 44), $"Cổng  {round.Passed} / {WindGateRound.Goal}", body, Mint);
        Label(new Rect(645, 12, 110, 44), DifficultyName(difficulty), small, Cream);
        if (BossResult == null) Label(new Rect(755, 12, 110, 44), $"{coins} xu", small, Cream);

        GUI.BeginGroup(new Rect(20, 64, WindGateRound.Width, WindGateRound.Height));
        DrawSky();
        foreach (var gate in round.Gates)
            DrawGate(gate);
        const float birdWidth = 34f * WindGateRound.BirdScale;
        const float birdHeight = 32f * WindGateRound.BirdScale;
        DrawBird(new Rect(WindGateRound.PlayerX - birdWidth / 2, round.Y - birdHeight / 2,
            birdWidth, birdHeight));
        if (phase == Phase.Countdown || !tookFlight)
        {
            Frame(new Rect(264, 128, 332, 128));
            Label(new Rect(270, 138, 320, 60), phase == Phase.Countdown
                ? Mathf.CeilToInt(countdown).ToString() : "Cất cánh", title, Cream);
            Label(new Rect(270, 205, 320, 34), "Space hoặc chuột trái", body, Mint);
        }
        GUI.EndGroup();

        Frame(new Rect(20, 482, Width - 40, 30));
        Label(new Rect(20, 482, Width - 40, 30),
            "Space / chuột trái để lấy độ cao", small, Cream);
    }

    private void DrawSky()
    {
        var top = new Color32(19, 46, 79, 255);
        var bottom = new Color32(74, 140, 142, 255);
        const int bands = 20;
        for (int i = 0; i < bands; i++)
            Fill(new Rect(0, i * 20, WindGateRound.Width, 20), Color.Lerp(top, bottom, i / (bands - 1f)));

        Color cloud = new Color(.68f, .88f, .86f, .18f);
        for (int i = 0; i < 6; i++)
        {
            float x = Mathf.Repeat(i * 181 - sceneryTime * (22 + i * 2), WindGateRound.Width + 130) - 100;
            float y = 49 + (i * 83 % 267);
            Fill(new Rect(x + 22, y, 64, 8), cloud);
            Fill(new Rect(x, y + 8, 116, 9), cloud);
            Fill(new Rect(x + 14, y + 17, 76, 5), cloud);
        }

        Fill(new Rect(0, 0, WindGateRound.Width, 4), Ink);
        Fill(new Rect(0, WindGateRound.Height - 4, WindGateRound.Width, 4), Ink);
    }

    private void DrawGate(WindGateRound.Gate gate)
    {
        if (gate.X + WindGateRound.GateWidth < 0 || gate.X > WindGateRound.Width)
            return;

        var stone = new Color32(34, 62, 70, 255);
        Color edge = gate.Cleared ? Mint : (Color)new Color32(251, 193, 115, 255);
        float x = gate.X;
        float w = WindGateRound.GateWidth;
        Fill(new Rect(x, 0, w, gate.Top), Ink);
        Fill(new Rect(x + 5, 0, w - 10, gate.Top - 9), stone);
        Fill(new Rect(x, gate.Top - 5, w, 5), edge);
        Fill(new Rect(x, gate.Bottom, w, WindGateRound.Height - gate.Bottom), Ink);
        Fill(new Rect(x + 5, gate.Bottom + 9, w - 10, WindGateRound.Height - gate.Bottom - 9), stone);
        Fill(new Rect(x, gate.Bottom, w, 5), edge);
        Fill(new Rect(x + 10, gate.Top - 22, w - 20, 3), edge);
        Fill(new Rect(x + 10, gate.Bottom + 19, w - 20, 3), edge);
    }

    private GUIStyle TextStyle(int size, FontStyle weight) => new GUIStyle
    {
        font = vietnameseFont,
        fontSize = size,
        fontStyle = weight,
        alignment = TextAnchor.MiddleCenter,
        clipping = TextClipping.Clip
    };

    private static void Frame(Rect rect) => Fill(rect, new Color(.065f, .12f, .14f, .97f));

    private static void Fill(Rect rect, Color shade)
    {
        Color previous = GUI.color;
        GUI.color = shade;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = previous;
    }

    private static void Label(Rect rect, string value, GUIStyle style, Color color)
    {
        style.normal.textColor = color;
        GUI.Label(rect, value, style);
    }

    private bool Button(Rect rect, string value, bool primary, bool enabled = true)
    {
        bool hover = enabled && rect.Contains(Event.current.mousePosition);
        Color fill = primary && enabled ? Mint : (Color)new Color32(45, 72, 73, 255);
        Fill(rect, hover ? Color.Lerp(fill, Color.white, .2f) : fill);
        Label(rect, value, buttonText, primary && enabled ? Ink : Cream);
        return enabled && GUI.Button(rect, GUIContent.none, GUIStyle.none);
    }

    private void DrawBird(Rect destination)
    {
        if (bird == null)
            return;

        // Hàng đầu của sprite sheet có 8 khung. Cắt khoảng trong suốt quanh mỗi khung.
        const int columns = 8;
        int frame = Mathf.FloorToInt(Time.unscaledTime * 14f) % columns;
        float cellWidth = bird.width / (float)columns;
        var uv = new Rect((frame * cellWidth + 38f) / bird.width,
            (bird.height - 50f) / bird.height, 34f / bird.width, 32f / bird.height);
        GUI.DrawTextureWithTexCoords(destination, bird, uv);
    }
}

internal enum WindGateDifficulty { Easy, Medium, Hard }

internal sealed class WindGateRound
{
    public const int Goal = 10;
    public const float Width = 860f;
    public const float Height = 400f;
    public const float PlayerX = 216f;
    public const float GateWidth = 54f;
    public const float BirdScale = 2f;
    private const float Radius = 12f * BirdScale;
    private const float Gravity = 900f;
    private const float FlapSpeed = 325f;
    private const float ScrollSpeed = 226f;
    private const float MotionStart = 136f;
    private const float MotionDistance = 94f;

    public sealed class Gate
    {
        public float X;
        public float Top;
        public float Bottom;
        public bool Cleared;
        public float RestTop;
        public float RestBottom;
        public float TravelTop;
        public float TravelBottom;

        public void UpdateOpening()
        {
            float distance = X - (PlayerX + Radius);
            float progress = Mathf.Clamp01((MotionStart - distance) / MotionDistance);
            // Khe và hitbox dùng chung hai mép cột trong suốt chuyển động.
            float eased = progress * progress * (3f - 2f * progress);
            Top = RestTop + TravelTop * eased;
            Bottom = RestBottom + TravelBottom * eased;
        }
    }

    public Gate[] Gates { get; } = new Gate[Goal];
    public float Y { get; private set; }
    public int Passed { get; private set; }
    public bool Won => Passed == Goal;
    public bool Lost { get; private set; }
    private float velocity;

    public void Reset(int seed, WindGateDifficulty difficulty)
    {
        Y = Height / 2;
        Passed = 0;
        Lost = false;
        velocity = 0;
        var random = new System.Random(seed);
        float center = Height / 2;
        int direction = difficulty != WindGateDifficulty.Easy && random.Next(2) == 0 ? -1 : 1;
        for (int i = 0; i < Gates.Length; i++)
        {
            float halfGap = 83f - i;
            if (i > 0)
            {
                if (difficulty == WindGateDifficulty.Easy)
                    center = Mathf.Clamp(center + random.Next(-68, 69), 119f, 281f);
                else
                {
                    int offset = difficulty == WindGateDifficulty.Hard
                        ? random.Next(43, 61) : random.Next(38, 54);
                    center = Height / 2 + direction * offset;
                    direction = -direction;
                }
            }

            var gate = new Gate
            {
                X = 653f + 235f * i,
                RestTop = center - halfGap,
                RestBottom = center + halfGap
            };
            if (difficulty == WindGateDifficulty.Hard && i > 0 && (i == 2 || random.Next(3) != 0))
            {
                float shift = random.Next(34, 51) * (random.Next(2) == 0 ? -1 : 1);
                float targetHalfGap = halfGap + (random.Next(2) == 0 ? -8f : 6f);
                float targetCenter = Mathf.Clamp(center + shift, targetHalfGap + 16f,
                    Height - targetHalfGap - 16f);
                gate.TravelTop = targetCenter - targetHalfGap - gate.RestTop;
                gate.TravelBottom = targetCenter + targetHalfGap - gate.RestBottom;
            }

            gate.UpdateOpening();
            Gates[i] = gate;
        }
    }

    public void Flap() => velocity = -FlapSpeed;

    public void Tick(float deltaTime)
    {
        if (Won || Lost)
            return;

        velocity = Mathf.Min(velocity + Gravity * deltaTime, 490f);
        Y += velocity * deltaTime;
        if (Y - Radius <= 0 || Y + Radius >= Height)
        {
            Lost = true;
            return;
        }

        foreach (Gate gate in Gates)
        {
            gate.X -= ScrollSpeed * deltaTime;
            if (gate.Cleared)
                continue;

            gate.UpdateOpening();
            if (gate.X < PlayerX + Radius && gate.X + GateWidth > PlayerX - Radius &&
                (Y - Radius < gate.Top || Y + Radius > gate.Bottom))
            {
                Lost = true;
                return;
            }

            if (gate.X + GateWidth <= PlayerX - Radius)
            {
                gate.Cleared = true;
                Passed++;
            }
        }
    }
}
