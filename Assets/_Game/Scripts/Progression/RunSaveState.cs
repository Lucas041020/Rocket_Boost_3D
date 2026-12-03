using System;

[Serializable]
internal sealed class RunSaveState
{
    internal const int Version = 1;

    public int version;
    public int level;
    public long levelStartScore;
    public long score;
    public string checkpointId;
    public float health;
    public float fuel;
    public int magazine;
    public int reserve;
    public string[] activatedCheckpointIds;
    public string[] collectedPickupIds;
    public WaveProgress[] waves;

    public static RunSaveState AtLevelStart(int level, long score) => new()
    {
        version = Version,
        level = level,
        levelStartScore = score,
        score = score
    };

    [Serializable]
    public struct WaveProgress
    {
        public string id;
        public bool started;
        public int destroyed;
    }
}
