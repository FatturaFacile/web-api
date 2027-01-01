// <copyright file="RtiSerializedUnit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>One serial-numbered container.</summary>
public sealed class RtiSerializedUnit : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the container type id.</summary>
    public Guid ContainerTypeId { get; set; }

    /// <summary>Gets or sets the serial number.</summary>
    public string SerialNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the QR code.</summary>
    public string? QrCode { get; set; }

    /// <summary>Gets or sets the RFID EPC.</summary>
    public string? RfidEpc { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = RtiVocabulary.AvailableClean;

    /// <summary>Gets or sets the holder type.</summary>
    public string HolderType { get; set; } = RtiVocabulary.Warehouse;

    /// <summary>Gets or sets the holder id.</summary>
    public Guid? HolderId { get; set; }

    /// <summary>Gets or sets the warehouse id.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the last product id.</summary>
    public Guid? LastProductId { get; set; }

    /// <summary>Gets or sets the last hazard class.</summary>
    public string? LastHazardClass { get; set; }

    /// <summary>Gets or sets the allergen flags.</summary>
    public string? AllergenFlags { get; set; }

    /// <summary>Gets or sets the total cycles count.</summary>
    public int TotalCyclesCount { get; set; }

    /// <summary>Gets or sets the cycles since last sanitation.</summary>
    public int CyclesSinceLastSanitation { get; set; }

    /// <summary>Gets or sets the last sanitized on.</summary>
    public DateOnly? LastSanitizedOn { get; set; }

    /// <summary>Gets or sets the next sanitation due on.</summary>
    public DateOnly? NextSanitationDueOn { get; set; }

    /// <summary>Gets or sets the last inspection on.</summary>
    public DateOnly? LastInspectionOn { get; set; }

    /// <summary>Gets or sets the next inspection due on.</summary>
    public DateOnly? NextInspectionDueOn { get; set; }

    /// <summary>Gets or sets the last movement on.</summary>
    public DateOnly? LastMovementOn { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>The allergens of the residue.</summary>
    /// <returns>The allergen codes, empty when none are recorded.</returns>
    public IReadOnlyList<string> Allergens() => AllergenFlags?.Split(',', StringSplitOptions.RemoveEmptyEntries) ?? [];

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
