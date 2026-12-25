// <copyright file="ExecutionTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The totals of a run.</summary>
public sealed record ExecutionTotalsDto
{
    /// <summary>Gets the unrealized profit.</summary>
    public string Upi { get; init; } = string.Empty;

    /// <summary>Gets the deferred tax assets.</summary>
    public string Dta { get; init; } = string.Empty;

    /// <summary>Gets the goodwill.</summary>
    public string Goodwill { get; init; } = string.Empty;

    /// <summary>Gets the non-controlling interests.</summary>
    public string Nci { get; init; } = string.Empty;

    /// <summary>Gets the translation difference.</summary>
    public string Cta { get; init; } = string.Empty;
}
