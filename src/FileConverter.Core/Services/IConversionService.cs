using System.Threading;
using System.Threading.Tasks;
using FileConverter.Core.Models;

namespace FileConverter.Core.Services;

public interface IConversionService
{
    Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken cancellationToken = default);
}
