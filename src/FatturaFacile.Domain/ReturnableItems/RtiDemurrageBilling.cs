// <copyright file="RtiDemurrageBilling.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>A demurrage or buyout billing, invoiced after approval.</summary>
public sealed class RtiDemurrageBilling : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the billing number.</summary>
    public string BillingNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the billing type.</summary>
    public string BillingType { get; set; } = RtiVocabulary.MonthlyDemurrageRental;

    /// <summary>Gets or sets the counterparty type.</summary>
    public string CounterpartyType { get; set; } = RtiVocabulary.Customer;

    /// <summary>Gets or sets the counterparty id.</summary>
    public Guid CounterpartyId { get; set; }

    /// <summary>Gets or sets the period start.</summary>
    public DateOnly PeriodStart { get; set; }

    /// <summary>Gets or sets the period end.</summary>
    public DateOnly PeriodEnd { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = RtiVocabulary.Draft;

    /// <summary>Gets or sets the tax rate.</summary>
    public decimal TaxRate { get; set; }

    /// <summary>Gets or sets the total amount.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the generated invoice id.</summary>
    public Guid? GeneratedInvoiceId { get; set; }

    /// <summary>Gets or sets the generated invoice number.</summary>
    public string? GeneratedInvoiceNumber { get; set; }

    /// <summary>Gets or sets the approved by user id.</summary>
    public Guid? ApprovedByUserId { get; set; }

    /// <summary>Gets or sets the approved at.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
