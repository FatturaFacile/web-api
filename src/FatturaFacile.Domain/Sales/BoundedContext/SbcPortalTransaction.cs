// <copyright file="SbcPortalTransaction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// A portal transaction of the sales bounded context (table "sbc_portal_transactions").
/// </summary>
public sealed class SbcPortalTransaction : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Guid? DossierId { get; init; }

    /// <summary>
    /// Gets the DDT invoice identifier.
    /// </summary>
    public Guid? DdtInvoiceId { get; init; }

    /// <summary>
    /// Gets the transaction code.
    /// </summary>
    public string TransactionCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the transaction type.
    /// </summary>
    public string TransactionType { get; init; } = string.Empty;

    /// <summary>
    /// Gets the payment provider.
    /// </summary>
    public string PaymentProvider { get; init; } = string.Empty;

    /// <summary>
    /// Gets the amount.
    /// </summary>
    public decimal Amount { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the open balance after.
    /// </summary>
    public decimal OpenBalanceAfter { get; init; }

    /// <summary>
    /// Gets the QR bill reference.
    /// </summary>
    public string? QrBillReference { get; init; }

    /// <summary>
    /// Gets the payment reference.
    /// </summary>
    public string? PaymentReference { get; init; }

    /// <summary>
    /// Gets the support subject.
    /// </summary>
    public string? SupportSubject { get; init; }

    /// <summary>
    /// Gets the support status.
    /// </summary>
    public string? SupportStatus { get; init; }

    /// <summary>
    /// Gets the settled at.
    /// </summary>
    public DateTime? SettledAt { get; init; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
