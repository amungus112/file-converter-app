using System;
using System.Threading;
using System.Threading.Tasks;

namespace ConversionPipeline.Core.Abstractions;

/// <summary>
/// Abstraction over an engine capable of converting a single request.
/// Implementations must honour cancellation tokens and report progress using
/// the supplied <see cref="IProgress{T}"/> instance.
/// </summary>
public interface IConversionEngine
{
    Task<ConversionResponse> ExecuteAsync(
        ConversionRequest request,
        IProgress<ConversionProgress> progress,
        CancellationToken cancellationToken);
}
