using LadybugDB.Interop;

namespace LadybugDB;

/// <summary>
/// Runtime configuration used when opening a <see cref="Database"/>. Any property left
/// <see langword="null"/> keeps the native default returned by <c>lbug_default_system_config</c>.
/// </summary>
public sealed class SystemConfig
{
    /// <summary>Buffer pool size in bytes.</summary>
    public ulong? BufferPoolSize { get; set; }

    /// <summary>Maximum number of threads used to execute queries.</summary>
    public ulong? MaxNumThreads { get; set; }

    /// <summary>Whether on-disk compression is enabled.</summary>
    public bool? EnableCompression { get; set; }

    /// <summary>Open the database in read-only mode.</summary>
    public bool? ReadOnly { get; set; }

    /// <summary>Maximum database size in bytes.</summary>
    public ulong? MaxDbSize { get; set; }

    /// <summary>Whether automatic checkpointing is enabled.</summary>
    public bool? AutoCheckpoint { get; set; }

    /// <summary>WAL size (bytes) that triggers an automatic checkpoint.</summary>
    public ulong? CheckpointThreshold { get; set; }

    /// <summary>
    /// Refuse to open the database on any failure to replay the write-ahead log. When
    /// <see langword="false"/>, the engine drops a torn tail left by a crash and still refuses other damage.
    /// </summary>
    public bool? ThrowOnWalReplayFailure { get; set; }

    /// <summary>Whether page checksums are enabled.</summary>
    public bool? EnableChecksums { get; set; }

    /// <summary>Whether concurrent writers are allowed.</summary>
    public bool? EnableMultiWrites { get; set; }

    /// <summary>Whether the default hash index is enabled.</summary>
    public bool? EnableDefaultHashIndex { get; set; }

    /// <summary>
    /// How many reusable cloned physical plans each thread retains per cached prepared statement.
    /// <c>0</c> disables pooled-plan reuse.
    /// </summary>
    public ulong? PhysicalPlanPoolPerThread { get; set; }

    internal LbugSystemConfig ToNative()
    {
        LbugSystemConfig config = Native.DefaultSystemConfig();

        if (BufferPoolSize is { } bufferPoolSize)
        {
            config.BufferPoolSize = bufferPoolSize;
        }

        if (MaxNumThreads is { } maxNumThreads)
        {
            config.MaxNumThreads = maxNumThreads;
        }

        if (EnableCompression is { } enableCompression)
        {
            config.EnableCompression = ToByte(enableCompression);
        }

        if (ReadOnly is { } readOnly)
        {
            config.ReadOnly = ToByte(readOnly);
        }

        if (MaxDbSize is { } maxDbSize)
        {
            config.MaxDbSize = maxDbSize;
        }

        if (AutoCheckpoint is { } autoCheckpoint)
        {
            config.AutoCheckpoint = ToByte(autoCheckpoint);
        }

        if (CheckpointThreshold is { } checkpointThreshold)
        {
            config.CheckpointThreshold = checkpointThreshold;
        }

        if (ThrowOnWalReplayFailure is { } throwOnWalReplayFailure)
        {
            config.ThrowOnWalReplayFailure = ToByte(throwOnWalReplayFailure);
        }

        if (EnableChecksums is { } enableChecksums)
        {
            config.EnableChecksums = ToByte(enableChecksums);
        }

        if (EnableMultiWrites is { } enableMultiWrites)
        {
            config.EnableMultiWrites = ToByte(enableMultiWrites);
        }

        if (EnableDefaultHashIndex is { } enableDefaultHashIndex)
        {
            config.EnableDefaultHashIndex = ToByte(enableDefaultHashIndex);
        }

        if (PhysicalPlanPoolPerThread is { } physicalPlanPoolPerThread)
        {
            config.PhysicalPlanPoolPerThread = physicalPlanPoolPerThread;
        }

        return config;
    }

    private static byte ToByte(bool value) => value ? (byte)1 : (byte)0;
}
