using System;
using System.Threading.Tasks;
using ConversionPipeline.Core.Abstractions;

namespace ConversionPipeline.Core.Services;

/// <summary>
/// Handle returned to callers when scheduling a conversion job, allowing them
/// to monitor completion and trigger cancellation.
/// </summary>
public sealed class ConversionJobHandle
{
    private readonly Action _cancel;

    internal ConversionJobHandle(Guid jobId, Task<ConversionJobResult> completion, Action cancel)
    {
        JobId = jobId;
        Completion = completion;
        _cancel = cancel;
    }

    public Guid JobId { get; }

    public Task<ConversionJobResult> Completion { get; }

    public void Cancel() => _cancel();
}
