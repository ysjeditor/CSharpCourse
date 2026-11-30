namespace ConsoleEngine;

/// <summary>프레임 경과 시간, 누적 시간, 배속을 관리한다.</summary>
public static class Time
{
    /// <summary>시간 배속 (기본값 1.0f, 0이면 일시정지, 2면 2배속)</summary>
    public static float TimeScale { get; set; } = 1f;

    /// <summary>배속이 적용되지 않은 실제 프레임 경과 시간(초)</summary>
    public static float UnscaledDeltaTime { get; internal set; }

    /// <summary>배속(TimeScale)이 적용된 프레임 경과 시간(초)</summary>
    public static float DeltaTime => UnscaledDeltaTime * TimeScale;

    /// <summary>배속이 적용된 누적 총 시간(초)</summary>
    public static float TotalTime { get; internal set; }

    internal static void Reset(float initialDeltaTime)
    {
        TimeScale = 1f;
        UnscaledDeltaTime = initialDeltaTime;
        TotalTime = 0f;
    }

    internal static void Update(float rawDeltaTime)
    {
        UnscaledDeltaTime = rawDeltaTime;
        TotalTime += DeltaTime;
    }
}
