// <copyright file="PagoPaInstallment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>One payment of the installment plan of a debt position, with its own payment notice ("pagopa_installments").</summary>
public sealed class PagoPaInstallment : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the debt position.</summary>
    public Guid DebtPositionId { get; set; }

    /// <summary>Gets or sets the position in the plan, from 1.</summary>
    public int InstallmentNumber { get; set; }

    /// <summary>Gets or sets the unique payment identifier (IUV).</summary>
    public string Iuv { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of the payment notice.</summary>
    public string NoticeNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount, in cents.</summary>
    public long AmountCents { get; set; }

    /// <summary>Gets or sets what was paid, in cents.</summary>
    public long PaidAmountCents { get; set; }

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Gets or sets the status, see <see cref="PagoPaInstallmentStatuses"/>.</summary>
    public string Status { get; set; } = PagoPaInstallmentStatuses.Unpaid;

    /// <summary>Gets or sets how the amount goes to the beneficiaries, as JSON.</summary>
    public string? TransferBreakdown { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
