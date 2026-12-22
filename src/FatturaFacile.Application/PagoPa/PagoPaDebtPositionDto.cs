// <copyright file="PagoPaDebtPositionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>A debt position.</summary>
public sealed record PagoPaDebtPositionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the configuration of the creditor.</summary>
    public Guid ConfigId { get; init; }

    /// <summary>Gets the company of the creditor.</summary>
    public Guid? CompanyId { get; init; }

    /// <summary>Gets the customer who owes it.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the invoice it pays.</summary>
    public Guid? InvoiceId { get; init; }

    /// <summary>Gets the number of that invoice.</summary>
    public string? InvoiceNumber { get; init; }

    /// <summary>Gets the unique payment identifier.</summary>
    public string Iuv { get; init; } = string.Empty;

    /// <summary>Gets the number of the payment notice.</summary>
    public string NoticeNumber { get; init; } = string.Empty;

    /// <summary>Gets the CBILL code.</summary>
    public string? CbillCode { get; init; }

    /// <summary>Gets the reason of the payment.</summary>
    public string? Causale { get; init; }

    /// <summary>Gets the fiscal code of the debtor.</summary>
    public string? DebtorFiscalCode { get; init; }

    /// <summary>Gets the name of the debtor.</summary>
    public string DebtorFullName { get; init; } = string.Empty;

    /// <summary>Gets the amount, in cents.</summary>
    public long AmountCents { get; init; }

    /// <summary>Gets what was paid, in cents.</summary>
    public long PaidAmountCents { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the due date.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the last day the notice can be paid.</summary>
    public DateOnly? ValidityDate { get; init; }

    /// <summary>Gets a value indicating whether the debt is paid in installments.</summary>
    public bool IsInstallmentPlan { get; init; }

    /// <summary>Gets the split between beneficiaries.</summary>
    public IReadOnlyList<PagoPaSplitRule> MultiBeneficiarySplits { get; init; } = [];

    /// <summary>Gets where it stands with GPD.</summary>
    public string GpdSyncStatus { get; init; } = string.Empty;

    /// <summary>Gets whether it was paid.</summary>
    public string PaymentStatus { get; init; } = string.Empty;

    /// <summary>Gets the identifier the services acknowledged it with.</summary>
    public string? AcaExternalId { get; init; }

    /// <summary>Gets the message that told the debtor on the App IO.</summary>
    public string? AppIoMessageId { get; init; }

    /// <summary>Gets a value indicating whether the payment notice is stored as a PDF.</summary>
    public bool HasNoticePdf { get; init; }

    /// <summary>Gets the content of the QR code of the notice; empty in a list.</summary>
    public string? QrPayload { get; init; }

    /// <summary>Gets the installments of the plan; empty in a list.</summary>
    public IReadOnlyList<PagoPaInstallmentDto>? Installments { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
