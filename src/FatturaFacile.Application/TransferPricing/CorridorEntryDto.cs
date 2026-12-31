// <copyright file="CorridorEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The monitor of one active agreement.</summary>
public sealed record CorridorEntryDto
{
    /// <summary>Gets the agreement.</summary>
    public Guid AgreementId { get; init; }

    /// <summary>Gets the contract code.</summary>
    public string ContractCode { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the recipient entity.</summary>
    public Guid RecipientTenantId { get; init; }

    /// <summary>Gets the name of the recipient.</summary>
    public string? RecipientName { get; init; }

    /// <summary>Gets the service category.</summary>
    public string ServiceCategory { get; init; } = string.Empty;

    /// <summary>Gets the method.</summary>
    public string TpMethod { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the indicator of the method.</summary>
    public string PrimaryIndicator { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the primary indicator is outside the range year to date.</summary>
    public bool Alert { get; init; }

    /// <summary>Gets the indicators.</summary>
    public IReadOnlyList<CorridorIndicatorDto> Indicators { get; init; } = [];
}
