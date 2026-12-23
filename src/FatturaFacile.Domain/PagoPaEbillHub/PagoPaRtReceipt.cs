// <copyright file="PagoPaRtReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>A telematic receipt (RT): the proof that a notice was paid ("pagopa_rt_receipts").</summary>
public sealed class PagoPaRtReceipt : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the configuration of the creditor.</summary>
    public Guid ConfigId { get; set; }

    /// <summary>Gets or sets the debt position that was paid.</summary>
    public Guid? DebtPositionId { get; set; }

    /// <summary>Gets or sets the installment that was paid.</summary>
    public Guid? InstallmentId { get; set; }

    /// <summary>Gets or sets the unique payment identifier (IUV).</summary>
    public string Iuv { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of the payment notice.</summary>
    public string? NoticeNumber { get; set; }

    /// <summary>Gets or sets the payment context code (CCP).</summary>
    public string Ccp { get; set; } = string.Empty;

    /// <summary>Gets or sets the payment service provider.</summary>
    public string? PspId { get; set; }

    /// <summary>Gets or sets the name of the payment service provider.</summary>
    public string? PspName { get; set; }

    /// <summary>Gets or sets the channel the debtor paid through.</summary>
    public string? PaymentChannel { get; set; }

    /// <summary>Gets or sets what was paid, in cents.</summary>
    public long PaidAmountCents { get; set; }

    /// <summary>Gets or sets the fee of the payment service provider, in cents.</summary>
    public long FeeCents { get; set; }

    /// <summary>Gets or sets when the debtor paid.</summary>
    public DateTime PaymentTimestamp { get; set; }

    /// <summary>Gets or sets the payload as it was received.</summary>
    public string? RawPayload { get; set; }

    /// <summary>Gets or sets the identifier the payment has in the books.</summary>
    public string? PaymentId { get; set; }

    /// <summary>Gets or sets the entry of the books the payment was recorded in.</summary>
    public Guid? LedgerEntryId { get; set; }

    /// <summary>Gets or sets where the receipt stands, see <see cref="ReceiptStatuses"/>.</summary>
    public string ReconciliationStatus { get; set; } = ReceiptStatuses.Pending;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
