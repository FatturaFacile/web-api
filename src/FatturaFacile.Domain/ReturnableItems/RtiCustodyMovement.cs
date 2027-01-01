// <copyright file="RtiCustodyMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>One movement of returnable containers.</summary>
public sealed class RtiCustodyMovement : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the movement number.</summary>
    public string MovementNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the movement type.</summary>
    public string MovementType { get; set; } = RtiVocabulary.InternalTransfer;

    /// <summary>Gets or sets the container type id.</summary>
    public Guid ContainerTypeId { get; set; }

    /// <summary>Gets or sets the unit id.</summary>
    public Guid? UnitId { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; } = 1m;

    /// <summary>Gets or sets the counterparty type.</summary>
    public string? CounterpartyType { get; set; }

    /// <summary>Gets or sets the counterparty id.</summary>
    public Guid? CounterpartyId { get; set; }

    /// <summary>Gets or sets the warehouse id.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the linked document type.</summary>
    public string? LinkedDocumentType { get; set; }

    /// <summary>Gets or sets the linked document id.</summary>
    public Guid? LinkedDocumentId { get; set; }

    /// <summary>Gets or sets the movement date.</summary>
    public DateOnly MovementDate { get; set; }

    /// <summary>Gets or sets the free days applied.</summary>
    public int FreeDaysApplied { get; set; }

    /// <summary>Gets or sets the grace days applied.</summary>
    public int GraceDaysApplied { get; set; }

    /// <summary>Gets or sets the free until date.</summary>
    public DateOnly? FreeUntilDate { get; set; }

    /// <summary>Gets or sets the daily rate applied.</summary>
    public decimal DailyRateApplied { get; set; }

    /// <summary>Gets or sets the buyout threshold days applied.</summary>
    public int? BuyoutThresholdDaysApplied { get; set; }

    /// <summary>Gets or sets the replacement price applied.</summary>
    public decimal? ReplacementPriceApplied { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the remaining open quantity.</summary>
    public decimal RemainingOpenQuantity { get; set; }

    /// <summary>Gets or sets the demurrage billed days.</summary>
    public int DemurrageBilledDays { get; set; }

    /// <summary>Gets or sets a value indicating whether the record is fully closed.</summary>
    public bool IsFullyClosed { get; set; }

    /// <summary>Gets or sets the contained product id.</summary>
    public Guid? ContainedProductId { get; set; }

    /// <summary>Gets or sets the hazard class.</summary>
    public string? HazardClass { get; set; }

    /// <summary>Gets or sets the allergen flags.</summary>
    public string? AllergenFlags { get; set; }

    /// <summary>Gets or sets the hazard or allergen notes.</summary>
    public string? HazardOrAllergenNotes { get; set; }

    /// <summary>Gets or sets the performed by user id.</summary>
    public Guid? PerformedByUserId { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
