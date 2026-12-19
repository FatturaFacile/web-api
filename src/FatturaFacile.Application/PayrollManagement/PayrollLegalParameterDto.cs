// <copyright file="PayrollLegalParameterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The legal figures of a topic in a calendar year.</summary>
public sealed record PayrollLegalParameterDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company, none for a shared row.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the topic.</summary>
    public string Topic { get; init; } = string.Empty;

    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the figures by name.</summary>
    public IReadOnlyDictionary<string, decimal> Parameters { get; init; } = new Dictionary<string, decimal>(StringComparer.Ordinal);

    /// <summary>Gets the law, the circular or the notice the figures come from.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the moment the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the moment the row was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets a value indicating whether the row is shared by every company.</summary>
    public bool IsGeneric { get; init; }
}
