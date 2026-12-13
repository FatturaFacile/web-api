// <copyright file="ScanRefusedException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// A scanning flow refused a step. It never reaches the HTTP layer: the engine turns it into feedback or into a conflict.
/// </summary>
public sealed class ScanRefusedException : DomainException
{
    /// <summary>Initializes a new instance of the <see cref="ScanRefusedException"/> class.</summary>
    public ScanRefusedException()
        : this("rule_violation")
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ScanRefusedException"/> class.</summary>
    /// <param name="code">The feedback code.</param>
    public ScanRefusedException(string code)
        : this(new ScanVerdict(WmsScanSignals.Error, code))
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ScanRefusedException"/> class.</summary>
    /// <param name="code">The feedback code.</param>
    /// <param name="innerException">The cause.</param>
    public ScanRefusedException(string code, Exception? innerException)
        : base(code, innerException)
    {
        Verdict = new ScanVerdict(WmsScanSignals.Error, code);
    }

    /// <summary>Initializes a new instance of the <see cref="ScanRefusedException"/> class.</summary>
    /// <param name="verdict">The refusal.</param>
    public ScanRefusedException(ScanVerdict verdict)
        : base(verdict?.Code ?? "rule_violation", verdict?.Code ?? "rule_violation", verdict?.Parameters)
    {
        Verdict = verdict ?? new ScanVerdict(WmsScanSignals.Error, "rule_violation");
    }

    /// <summary>Initializes a new instance of the <see cref="ScanRefusedException"/> class.</summary>
    /// <param name="code">The feedback code.</param>
    /// <param name="message">The message.</param>
    /// <param name="parameters">The placeholders.</param>
    public ScanRefusedException(string code, string message, IReadOnlyDictionary<string, object?>? parameters)
        : base(code, message, parameters)
    {
        Verdict = new ScanVerdict(WmsScanSignals.Error, code, Next: null, parameters);
    }

    /// <summary>Gets the refusal.</summary>
    public ScanVerdict Verdict { get; }

    /// <summary>Builds a refusal.</summary>
    /// <param name="code">The code.</param>
    /// <param name="parameters">The placeholders.</param>
    /// <param name="details">The details.</param>
    /// <param name="next">What to scan next.</param>
    /// <returns>The exception.</returns>
    public static ScanRefusedException Because(
        string code,
        IReadOnlyDictionary<string, object?>? parameters = null,
        IReadOnlyDictionary<string, object?>? details = null,
        string? next = null) =>
        new(new ScanVerdict(WmsScanSignals.Error, code, next, parameters, details));
}
