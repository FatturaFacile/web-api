// <copyright file="EightDFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>The filters of the 8D list.</summary>
public sealed record EightDFilters
{
    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the kind.</summary>
    public string? Kind { get; init; }

    /// <summary>Gets the origin.</summary>
    public string? Origin { get; init; }

    /// <summary>Gets the leader.</summary>
    public Guid? LeaderId { get; init; }

    /// <summary>Gets the covered non-conformity.</summary>
    public Guid? NcrId { get; init; }

    /// <summary>Gets a value indicating whether only the overdue ones are wanted.</summary>
    public bool Overdue { get; init; }

    /// <summary>Gets a part of the number or title.</summary>
    public string? Search { get; init; }
}
