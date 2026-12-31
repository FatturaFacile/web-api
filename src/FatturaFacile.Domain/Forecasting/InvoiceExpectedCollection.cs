// <copyright file="InvoiceExpectedCollection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Forecasting;

/// <summary>
/// The expected collection window of an open receivable, from the payment behaviour of its customer. The invoice itself stays
/// untouched; the cash flow forecast reads this record.
/// </summary>
public sealed class InvoiceExpectedCollection : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (tenant) that owns the record.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the invoice.</summary>
    public Guid InvoiceId { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the contractual due date.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Gets or sets the expected collection date.</summary>
    public DateOnly ExpectedCollectionDate { get; set; }

    /// <summary>Gets or sets the earliest plausible collection date.</summary>
    public DateOnly EarliestCollectionDate { get; set; }

    /// <summary>Gets or sets the latest plausible collection date.</summary>
    public DateOnly LatestCollectionDate { get; set; }

    /// <summary>Gets or sets the open amount at the calculation.</summary>
    public decimal OpenAmount { get; set; }

    /// <summary>Gets or sets when the record was calculated.</summary>
    public DateTime CalculatedAt { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
