// <copyright file="BudgetAuditDetails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Common;

/// <summary>The details of an audit entry.</summary>
public sealed record BudgetAuditDetails
{
    /// <summary>Gets the status before.</summary>
    public string? FromStatus { get; init; }

    /// <summary>Gets the status after.</summary>
    public string? ToStatus { get; init; }

    /// <summary>Gets why.</summary>
    public string? Comment { get; init; }

    /// <summary>Gets the values kept with the entry, by their JSON name.</summary>
    public IReadOnlyDictionary<string, object?>? Payload { get; init; }
}
