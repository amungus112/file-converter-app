using ConversionPipeline.Core.Abstractions;
using ConversionPipeline.Core.Validation;
using ConversionPipeline.Tests.Fakes;
using Xunit;

namespace ConversionPipeline.Tests;

public class ConversionRequestValidatorTests
{
    [Fact]
    public void Validate_ReturnsErrorsWhenInputOrOutputInvalid()
    {
        var fileSystem = new FakeFileSystem();
        var validator = new ConversionRequestValidator(fileSystem);
        var request = new ConversionRequest(string.Empty, string.Empty, string.Empty, string.Empty);

        var result = validator.Validate(request, duplicateExists: false);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("Input path"));
        Assert.Contains(result.Errors, error => error.Contains("Output path"));
        Assert.Contains(result.Errors, error => error.Contains("format"));
    }

    [Fact]
    public void Validate_ReturnsErrorWhenUnsupportedCombination()
    {
        var fileSystem = new FakeFileSystem().WithDirectory("/out", writable: true).WithFile("/input/sample.mov");
        var validator = new ConversionRequestValidator(fileSystem, new[] { ("mov", "mp3") });
        var request = new ConversionRequest("/input/sample.mov", "/out/sample.mp3", "mov", "mp3");

        var result = validator.Validate(request, duplicateExists: false);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("not supported"));
    }

    [Fact]
    public void Validate_ReturnsErrorWhenDuplicateDetected()
    {
        var fileSystem = new FakeFileSystem()
            .WithDirectory("/out", writable: true)
            .WithFile("/input/sample.docx");
        var validator = new ConversionRequestValidator(fileSystem);
        var request = new ConversionRequest("/input/sample.docx", "/out/sample.pdf", "docx", "pdf");

        var result = validator.Validate(request, duplicateExists: true);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("already queued"));
    }

    [Fact]
    public void Validate_SucceedsForValidRequest()
    {
        var fileSystem = new FakeFileSystem()
            .WithDirectory("/out", writable: true)
            .WithFile("/input/sample.docx");
        var validator = new ConversionRequestValidator(fileSystem);
        var request = new ConversionRequest("/input/sample.docx", "/out/sample.pdf", "docx", "pdf");

        var result = validator.Validate(request, duplicateExists: false);

        Assert.True(result.IsValid);
    }
}
