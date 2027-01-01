// <copyright file="RtiDepositEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>A deposit movement, outside the VAT base (Italian DPR 633/1972 art. 15) until forfeited.</summary>
public sealed class RtiDepositEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the entry number.</summary>
    public string EntryNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the entry type.</summary>
    public string EntryType { get; set; } = RtiVocabulary.Charge;

    /// <summary>Gets or sets the container type id.</summary>
    public Guid ContainerTypeId { get; set; }

    /// <summary>Gets or sets the movement id.</summary>
    public Guid? MovementId { get; set; }

    /// <summary>Gets or sets the settles entry id.</summary>
    public Guid? SettlesEntryId { get; set; }

    /// <summary>Gets or sets the counterparty type.</summary>
    public string CounterpartyType { get; set; } = RtiVocabulary.Customer;

    /// <summary>Gets or sets the counterparty id.</summary>
    public Guid CounterpartyId { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the unit amount.</summary>
    public decimal UnitAmount { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the VAT nature.</summary>
    public string? VatNature { get; set; }

    /// <summary>Gets or sets the VAT rate.</summary>
    public decimal VatRate { get; set; }

    /// <summary>Gets or sets the VAT amount.</summary>
    public decimal VatAmount { get; set; }

    /// <summary>Gets or sets the entry date.</summary>
    public DateOnly EntryDate { get; set; }

    /// <summary>Gets or sets the billing id.</summary>
    public Guid? BillingId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
