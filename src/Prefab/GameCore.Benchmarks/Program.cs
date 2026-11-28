using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using GameCore;
using System;
using System.Numerics;
BenchmarkRunner.Run<CollisionBenchmarks>();
[MemoryDiagnoser]
public class CollisionBenchmarks
{
    [Params(100, 1000, 4000)]
    public int N;
    Vector2[] _pos = [];
    [GlobalSetup]
    public void Setup()
    {
        var rng = new Random(42); // 매번 같은 배치
        _pos = new Vector2[N];
        for (int i = 0; i < N; i++)
            _pos[i] = new Vector2(rng.NextSingle() * 1000,
                                  rng.NextSingle() * 1000);
    }
    [Benchmark(Baseline = true)]
    public int BruteForce() => Collision.BruteForce(_pos, 8f).Overlaps;
    [Benchmark]
    public int Grid() => Collision.Grid(_pos, 8f).Overlaps;
}