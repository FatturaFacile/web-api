// <copyright file="RedactionModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// How personal data are redacted before a call (Laravel "RedactionMode").
/// </summary>
public static class RedactionModes
{
    /// <summary>Every detector redacts.</summary>
    public const string Strict = "strict";

    /// <summary>Organisation, address, date of birth and IP stay readable.</summary>
    public const string Balanced = "balanced";

    /// <summary>Nothing is redacted, the findings are only counted.</summary>
    public const string AuditOnly = "audit_only";

    /// <summary>The longest value.</summary>
    public const int MaxLength = 16;

    /// <summary>Gets every mode.</summary>
    public static IReadOnlyList<string> All { get; } = [Strict, Balanced, AuditOnly];
}
