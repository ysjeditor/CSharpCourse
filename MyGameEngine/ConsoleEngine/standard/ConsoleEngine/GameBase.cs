using System.Diagnostics;

namespace ConsoleEngine;

/// <summary>콘솔 게임의 뼈대. 상속해서 Input·Update·Render를 채운다.</summary>
public abstract class GameBase
{
    public const float MaxDeltaTime = 0.1f;

    private readonly Screen _screen;
    private readonly int _frameMs;
    private readonly FrameStats _frameStats = new FrameStats();   // 프레임 전체 (대기 포함)
    private readonly FrameStats _workStats = new FrameStats();    // 일한 시간 (대기 빼고)
    private bool _quitRequested;

    protected GameBase(int width, int height, int framesPerSecond = 20)
    {
        _screen = new Screen(width, height);
        _frameMs = 1000 / framesPerSecond;
    }

    /// <summary>true면 오른쪽 위에 FPS와 작업 시간을 그린다. (v0.3.0)</summary>
    public bool ShowStats { get; set; }

    public void Run()
    {
        Console.CursorVisible = false;
        Console.Clear();
        var watch = Stopwatch.StartNew();
        float deltaTime = _frameMs / 1000f;          // 첫 프레임은 목표 시간으로
        Time.Reset(deltaTime);                       // Time 초기화

        while (true)
        {
            while (Console.KeyAvailable)               // ① 입력
                Input(Console.ReadKey(true).Key);
            if (_quitRequested) break;

            Update(Time.DeltaTime);                    // ② 갱신 (배속 적용된 시간 전달)

            _screen.Clear();                           // ③ 렌더링
            Render(_screen);
            if (ShowStats) DrawStats(_screen);
            _screen.Present();

            float work = (float)watch.Elapsed.TotalSeconds;
            _workStats.Add(work);
            int wait = _frameMs - (int)(work * 1000f);
            if (wait > 0) Thread.Sleep(wait);          // ④ 대기

            float frame = (float)watch.Elapsed.TotalSeconds;
            watch.Restart();                           // 다음 프레임 재기 시작
            _frameStats.Add(frame);
            deltaTime = ClampDeltaTime(frame);         // 잰 시간을 다음 dt로
            Time.Update(deltaTime);                    // Time 클래스에 최신 dt 반영
        }
        Console.CursorVisible = true;
    }

    /// <summary>잰 프레임 시간을 0 ~ MaxDeltaTime으로 자른다. (v0.3.0)</summary>
    public static float ClampDeltaTime(float seconds)
    {
        if (seconds < 0f) return 0f;
        if (seconds > MaxDeltaTime) return MaxDeltaTime;
        return seconds;
    }

    private void DrawStats(Screen screen)
    {
        float average = _frameStats.Average;
        float fps = average > 0f ? 1f / average : 0f;
        string text = $"FPS {fps:0} W {_workStats.Average * 1000f:0.0}ms";
        screen.DrawText(screen.Width - text.Length, 0, text);
    }

    protected void Quit() { _quitRequested = true; }

    protected abstract void Input(ConsoleKey key);
    protected abstract void Update(float deltaTime);
    protected abstract void Render(Screen screen);
}
