// <copyright file="FindingFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Compliance;

/// <summary>The filters of the audit trail.</summary>
public sealed record FindingFilters
{
    /// <summary>Gets the type of the subject.</summary>
    public string? SubjectType { get; init; }

    /// <summary>Gets the subject.</summary>
    public string? SubjectId { get; init; }

    /// <summary>Gets the verdict.</summary>
    public string? Status { get; init; }
}
