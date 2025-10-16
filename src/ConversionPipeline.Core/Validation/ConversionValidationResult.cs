using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace ConversionPipeline.Core.Validation;

/// <summary>
/// Outcome of validating a conversion request prior to queuing.
/// </summary>
public sealed class ConversionValidationResult
{
    private readonly IReadOnlyList<string> _errors;

    public ConversionValidationResult(IEnumerable<string> errors)
    {
        _errors = new ReadOnlyCollection<string>(errors.ToArray());
    }

    public bool IsValid => _errors.Count == 0;

    public IReadOnlyList<string> Errors => _errors;
}
