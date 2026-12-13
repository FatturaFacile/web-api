// <copyright file="ScanVerdict.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// What a step of a scanning flow decided, before its text is translated.
/// </summary>
/// <param name="Signal">The feedback signal.</param>
/// <param name="Code">The feedback code.</param>
/// <param name="Next">What to scan next.</param>
/// <param name="Parameters">The placeholders of the text.</param>
/// <param name="Details">Details of the feedback.</param>
/// <param name="Data">The data of the step.</param>
public sealed record ScanVerdict(
    string Signal,
    string Code,
    string? Next = null,
    IReadOnlyDictionary<string, object?>? Parameters = null,
    IReadOnlyDictionary<string, object?>? Details = null,
    IReadOnlyDictionary<string, object?>? Data = null)
{
    /// <summary>An accepted step.</summary>
    /// <param name="code">The code.</param>
    /// <param name="next">What to scan next.</param>
    /// <param name="parameters">The placeholders.</param>
    /// <param name="data">The data.</param>
    /// <returns>The verdict.</returns>
    public static ScanVerdict Success(string code, string? next = null, IReadOnlyDictionary<string, object?>? parameters = null, IReadOnlyDictionary<string, object?>? data = null) =>
        new(WmsScanSignals.Success, code, next, parameters, Details: null, data);

    /// <summary>An accepted step with a remark.</summary>
    /// <param name="code">The code.</param>
    /// <param name="next">What to scan next.</param>
    /// <param name="parameters">The placeholders.</param>
    /// <param name="details">The details.</param>
    /// <param name="data">The data.</param>
    /// <returns>The verdict.</returns>
    public static ScanVerdict Warning(
        string code,
        string? next = null,
        IReadOnlyDictionary<string, object?>? parameters = null,
        IReadOnlyDictionary<string, object?>? details = null,
        IReadOnlyDictionary<string, object?>? data = null) =>
        new(WmsScanSignals.Warning, code, next, parameters, details, data);
}
