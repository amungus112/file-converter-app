using BatchConversion.App.Models;

namespace BatchConversion.App.Services;

public record ConversionProgressReport(ConversionItem Item, double Progress, ConversionStatus Status, Exception? Error = null);
