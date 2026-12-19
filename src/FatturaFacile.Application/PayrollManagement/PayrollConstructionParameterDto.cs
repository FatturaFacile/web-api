// <copyright file="PayrollConstructionParameterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The annual hours model of a construction agreement as returned to clients.</summary>
public sealed record PayrollConstructionParameterDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company, none for a shared row.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the code of the collective agreement.</summary>
    public string AgreementCode { get; init; } = string.Empty;

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly ValidFrom { get; init; }

    /// <summary>Gets the annual hours with two decimals.</summary>
    public string AnnualHours { get; init; } = "0.00";

    /// <summary>Gets the first month of the accounting year.</summary>
    public int AccountingYearStartMonth { get; init; }

    /// <summary>Gets the minimum wages by level and category, each with its monthly and hourly figure.</summary>
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, decimal>>> MinimumWages { get; init; } = new Dictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, decimal>>>(StringComparer.Ordinal);

    /// <summary>Gets the source of the figures.</summary>
    public string? Source { get; init; }

    /// <summary>Gets the moment the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the moment the row was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets a value indicating whether the row is shared by every company.</summary>
    public bool IsGeneric { get; init; }
}
