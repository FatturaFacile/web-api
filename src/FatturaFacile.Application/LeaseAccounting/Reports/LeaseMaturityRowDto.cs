// <copyright file="LeaseMaturityRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaseAccounting.Reports;

/// <summary>The maturity of one lease.</summary>
public sealed record LeaseMaturityRowDto : LeaseMaturityTotalsDto
{
    /// <summary>Gets the lease.</summary>
    public Guid ContractId { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the lessor.</summary>
    public string LessorName { get; init; } = string.Empty;

    /// <summary>Gets the asset class.</summary>
    public string AssetClass { get; init; } = string.Empty;

    /// <summary>Gets the accounting standard.</summary>
    public string AccountingStandard { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;
}
