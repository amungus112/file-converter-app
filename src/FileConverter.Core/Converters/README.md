# Converter Implementations

Concrete implementations of `IFileConverter` will live in this folder. Each converter should advertise the `ConversionCategory` it supports and determine whether it can handle an incoming `ConversionRequest` before performing any expensive work.
