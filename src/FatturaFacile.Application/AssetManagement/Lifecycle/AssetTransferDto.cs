// <copyright file="AssetTransferDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>The move of an asset (Laravel "AssetTransferResource").</summary>
public sealed record AssetTransferDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the transfer number.</summary>
    public string TransferNumber { get; init; } = string.Empty;

    /// <summary>Gets the location the asset left.</summary>
    public Guid? FromLocationId { get; init; }

    /// <summary>Gets the location the asset went to.</summary>
    public Guid? ToLocationId { get; init; }

    /// <summary>Gets the custodian the asset left.</summary>
    public Guid? FromCustodianId { get; init; }

    /// <summary>Gets the custodian the asset went to.</summary>
    public Guid? ToCustodianId { get; init; }

    /// <summary>Gets the project the asset left.</summary>
    public Guid? FromProjectId { get; init; }

    /// <summary>Gets the project the asset went to.</summary>
    public Guid? ToProjectId { get; init; }

    /// <summary>Gets the cost center the asset left.</summary>
    public Guid? FromCostCenterId { get; init; }

    /// <summary>Gets the cost center the asset went to.</summary>
    public Guid? ToCostCenterId { get; init; }

    /// <summary>Gets the date of the transfer.</summary>
    public DateOnly TransferDate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets a value indicating whether an approval workflow locks the transfer.</summary>
    public bool IsLocked { get; init; }

    /// <summary>Gets when the transfer was completed.</summary>
    public DateTime? CompletedAt { get; init; }
}
