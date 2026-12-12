// <copyright file="EffectAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The link between an effect and what it settles, table "portfolio_effect_allocations" (Laravel "EffectAllocation").
/// </summary>
/// <param name="portfolioEffectId">The effect.</param>
/// <param name="kind">What is settled (see <see cref="PortfolioAllocationKinds"/>).</param>
/// <param name="amount">The amount.</param>
public sealed class EffectAllocation(Guid portfolioEffectId, string kind, decimal amount) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the effect.</summary>
    public Guid PortfolioEffectId { get; } = portfolioEffectId;

    /// <summary>Gets what is settled.</summary>
    public string Kind { get; } = kind;

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; } = amount;

    /// <summary>Gets the covered installment.</summary>
    public Guid? InvoiceInstallmentId { get; private set; }

    /// <summary>Gets the invoice of the covered installment.</summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>Gets the settled supplier open item.</summary>
    public Guid? ApOpenItemId { get; private set; }

    /// <summary>Gets the supplier payment that records the offset.</summary>
    public Guid? SupplierPaymentId { get; private set; }

    /// <summary>Gets when the allocation was undone.</summary>
    public DateTime? ReversedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Points the allocation at a customer invoice installment.</summary>
    /// <param name="installmentId">The installment.</param>
    /// <param name="invoiceId">The invoice.</param>
    public void CoverInstallment(Guid installmentId, Guid invoiceId)
    {
        InvoiceInstallmentId = installmentId;
        InvoiceId = invoiceId;
    }

    /// <summary>Undoes the allocation; an allocation already undone keeps its moment.</summary>
    /// <param name="at">When.</param>
    public void Reverse(DateTime at) => ReversedAt ??= at;

    /// <summary>Points the allocation at a supplier open item.</summary>
    /// <param name="openItemId">The item.</param>
    /// <param name="paymentId">The supplier payment, for an item that mirrors an invoice.</param>
    public void SettleOpenItem(Guid openItemId, Guid? paymentId)
    {
        ApOpenItemId = openItemId;
        SupplierPaymentId = paymentId;
    }
}
