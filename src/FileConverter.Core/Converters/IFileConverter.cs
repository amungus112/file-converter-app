using System.Threading;
using System.Threading.Tasks;
using FileConverter.Core.Models;

namespace FileConverter.Core.Converters;

public interface IFileConverter
{
    ConversionCategory Category { get; }

    bool CanConvert(ConversionRequest request);

    Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken cancellationToken = default);
}
