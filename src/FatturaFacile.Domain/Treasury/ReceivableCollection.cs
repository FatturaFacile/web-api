// <copyright file="ReceivableCollection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>An amount expected from a customer ("receivable_collections").</summary>
public sealed class ReceivableCollection : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the invoice, when the collection settles one.</summary>
    public Guid? InvoiceId { get; set; }

    /// <summary>Gets or sets the expected amount.</summary>
    public decimal ExpectedAmount { get; set; }

    /// <summary>Gets or sets the amount received so far.</summary>
    public decimal CollectedAmount { get; set; }

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Gets or sets the day of the latest receipt.</summary>
    public DateOnly? CollectionDate { get; set; }

    /// <summary>Gets or sets the payment method.</summary>
    public string PaymentMethod { get; set; } = "bank_transfer";

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = ReceivableCollectionStatuses.Pending;

    /// <summary>Gets or sets the aging bucket.</summary>
    public string AgingBucket { get; set; } = "current";

    /// <summary>Gets or sets the dunning level, 0 to 3.</summary>
    public int DunningLevel { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
