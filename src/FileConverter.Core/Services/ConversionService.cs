using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FileConverter.Core.Converters;
using FileConverter.Core.Models;
using Microsoft.Extensions.Logging;

namespace FileConverter.Core.Services;

public class ConversionService : IConversionService
{
    private readonly IReadOnlyCollection<IFileConverter> _converters;
    private readonly ILogger<ConversionService> _logger;

    public ConversionService(IEnumerable<IFileConverter> converters, ILogger<ConversionService> logger)
    {
        _converters = converters?.ToArray() ?? Array.Empty<IFileConverter>();
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        var converter = _converters.FirstOrDefault(candidate => candidate.CanConvert(request));

        if (converter is null)
        {
            _logger.LogWarning("No converter registered that can handle request {Category} to {TargetFormat}", request.Category, request.TargetFormat);
            return ConversionResult.Failed("No converter is currently registered for the requested conversion.");
        }

        return await converter.ConvertAsync(request, cancellationToken).ConfigureAwait(false);
    }
}
