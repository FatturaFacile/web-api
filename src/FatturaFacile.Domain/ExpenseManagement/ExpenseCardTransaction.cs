// <copyright file="ExpenseCardTransaction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>A line of the statement of a corporate card.</summary>
public sealed class ExpenseCardTransaction : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the card.</summary>
    public Guid CardAccountId { get; set; }

    /// <summary>Gets or sets the identifier of the line at the issuer, used to import a statement twice without duplicates.</summary>
    public string? ExternalId { get; set; }

    /// <summary>Gets or sets the merchant.</summary>
    public string MerchantName { get; set; } = string.Empty;

    /// <summary>Gets or sets the day of the purchase.</summary>
    public DateOnly TransactionDate { get; set; }

    /// <summary>Gets or sets the day the issuer posted the purchase.</summary>
    public DateOnly? PostingDate { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the reconciliation status (see <see cref="ExpenseReconciliationStatuses"/>).</summary>
    public string Status { get; set; } = ExpenseReconciliationStatuses.Unmatched;

    /// <summary>Gets or sets the part of the amount covered by expense lines.</summary>
    public decimal MatchedAmount { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
