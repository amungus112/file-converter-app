using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace ConversionPipeline.Core.Validation;

/// <summary>
/// Exception thrown when a conversion request fails validation.
/// Contains actionable messages suitable for surfacing to end users.
/// </summary>
public sealed class ConversionValidationException : Exception
{
    private static string ComposeMessage(IEnumerable<string> errors) =>
        $"Conversion request failed validation:{Environment.NewLine}{string.Join(Environment.NewLine, errors.Select(error => $" - {error}"))}";

    public ConversionValidationException(IEnumerable<string> errors)
        : base(ComposeMessage(errors))
    {
        Errors = new ReadOnlyCollection<string>(errors.ToArray());
    }

    public IReadOnlyList<string> Errors { get; }
}
