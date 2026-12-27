// <copyright file="TraceContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Siem;

/// <summary>Reads the W3C "traceparent" header.</summary>
public static class TraceContext
{
    /// <summary>The trace identifier of a header.</summary>
    /// <param name="traceparent">"00-{trace}-{span}-{flags}".</param>
    /// <returns>The 32 digits, or <see langword="null"/>.</returns>
    public static string? TraceId(string? traceparent) => Part(traceparent, 1, 32);

    /// <summary>The span identifier of a header.</summary>
    /// <param name="traceparent">The header.</param>
    /// <returns>The 16 digits, or <see langword="null"/>.</returns>
    public static string? SpanId(string? traceparent) => Part(traceparent, 2, 16);

    private static string? Part(string? header, int index, int length)
    {
        var parts = header?.Trim().Split('-');
        return parts is { Length: >= 4 } && IsIdentifier(parts[index], length) ? parts[index].ToLowerInvariant() : null;
    }

    private static bool IsIdentifier(string value, int length) =>
        value.Length == length && value.All(char.IsAsciiHexDigit) && value.Any(c => c != '0');
}
