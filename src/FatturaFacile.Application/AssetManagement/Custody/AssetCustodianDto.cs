// <copyright file="AssetCustodianDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Custody;

/// <summary>One period of custody of an asset (Laravel "AssetCustodianResource").</summary>
public sealed record AssetCustodianDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the custodian.</summary>
    public Guid CustodianUserId { get; init; }

    /// <summary>Gets the user who recorded the custody.</summary>
    public Guid? AssignedByUserId { get; init; }

    /// <summary>Gets the department.</summary>
    public string? Department { get; init; }

    /// <summary>Gets when the custody started.</summary>
    public DateTime AssignedAt { get; init; }

    /// <summary>Gets when the asset was returned.</summary>
    public DateTime? ReturnedAt { get; init; }

    /// <summary>Gets the condition of the asset when the custody started.</summary>
    public string? ConditionOnCheckout { get; init; }

    /// <summary>Gets the status: active or returned.</summary>
    public string Status { get; init; } = string.Empty;
}
