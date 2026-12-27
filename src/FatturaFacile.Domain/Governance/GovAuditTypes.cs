// <copyright file="GovAuditTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The kinds of internal audit.</summary>
public static class GovAuditTypes
{
    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = ["process", "compliance", "it", "financial", "follow_up"];
}
