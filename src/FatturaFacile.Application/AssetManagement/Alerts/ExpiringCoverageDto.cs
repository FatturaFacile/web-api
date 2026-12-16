// <copyright file="ExpiringCoverageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Alerts;

/// <summary>An asset whose warranty or insurance expires.</summary>
public sealed record ExpiringCoverageDto
{
    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the asset number.</summary>
    public string AssetNumber { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the custodian.</summary>
    public Guid? CustodianUserId { get; init; }

    /// <summary>Gets when the warranty expires.</summary>
    public DateOnly? WarrantyExpiryDate { get; init; }

    /// <summary>Gets the warranty provider.</summary>
    public string? WarrantyProvider { get; init; }

    /// <summary>Gets when the insurance expires.</summary>
    public DateOnly? InsuranceExpiryDate { get; init; }

    /// <summary>Gets the insurer.</summary>
    public string? InsuranceProvider { get; init; }

    /// <summary>Gets the policy number.</summary>
    public string? InsurancePolicyNumber { get; init; }
}
