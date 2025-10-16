using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ConversionEngines;

public interface IConversionEngine
{
    string Name { get; }

    IReadOnlyCollection<string> SupportedInputFormats { get; }

    IReadOnlyCollection<string> SupportedOutputFormats { get; }

    bool CanConvert(string inputExtension, string outputExtension);

    Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken cancellationToken = default);
}
