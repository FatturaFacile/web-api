// <copyright file="PagoPaDebtPosition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>A sum a debtor owes to the creditor of a PagoPA configuration and can pay with a payment notice ("pagopa_debt_positions").</summary>
public sealed class PagoPaDebtPosition : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the configuration of the creditor.</summary>
    public Guid ConfigId { get; set; }

    /// <summary>Gets or sets the company of the creditor.</summary>
    public Guid? CompanyId { get; set; }

    /// <summary>Gets or sets the customer who owes it.</summary>
    public Guid? CustomerId { get; set; }

    /// <summary>Gets or sets the invoice it pays.</summary>
    public Guid? InvoiceId { get; set; }

    /// <summary>Gets or sets the unique payment identifier (IUV).</summary>
    public string Iuv { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of the payment notice.</summary>
    public string NoticeNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the CBILL code of the creditor.</summary>
    public string? CbillCode { get; set; }

    /// <summary>Gets or sets the reason of the payment.</summary>
    public string? Causale { get; set; }

    /// <summary>Gets or sets the fiscal code of the debtor.</summary>
    public string? DebtorFiscalCode { get; set; }

    /// <summary>Gets or sets the name of the debtor.</summary>
    public string DebtorFullName { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount, in cents.</summary>
    public long AmountCents { get; set; }

    /// <summary>Gets or sets what was paid, in cents.</summary>
    public long PaidAmountCents { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Gets or sets the last day the notice can be paid.</summary>
    public DateOnly? ValidityDate { get; set; }

    /// <summary>Gets or sets a value indicating whether the debt is paid in installments.</summary>
    public bool IsInstallmentPlan { get; set; }

    /// <summary>Gets or sets the split between beneficiaries, as JSON.</summary>
    public string? MultiBeneficiarySplits { get; set; }

    /// <summary>Gets or sets where it stands with GPD, see <see cref="GpdSyncStatuses"/>.</summary>
    public string GpdSyncStatus { get; set; } = GpdSyncStatuses.Draft;

    /// <summary>Gets or sets whether it was paid, see <see cref="PagoPaPaymentStatuses"/>.</summary>
    public string PaymentStatus { get; set; } = PagoPaPaymentStatuses.Unpaid;

    /// <summary>Gets or sets the identifier the services acknowledged it with.</summary>
    public string? AcaExternalId { get; set; }

    /// <summary>Gets or sets when it was published.</summary>
    public DateTime? GpdPublishedAt { get; set; }

    /// <summary>Gets or sets the message that told the debtor on the App IO.</summary>
    public string? AppIoMessageId { get; set; }

    /// <summary>Gets or sets when the debtor was told on the App IO.</summary>
    public DateTime? AppIoNotifiedAt { get; set; }

    /// <summary>Gets or sets where the payment notice is stored as a PDF.</summary>
    public string? NoticePdfPath { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
