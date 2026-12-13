// <copyright file="EligibleRemittanceInstallmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Eligible;

/// <summary>An open receivable a remittance can take.</summary>
public sealed record EligibleRemittanceInstallmentDto
{
    /// <summary>Gets the installment.</summary>
    public required Guid InstallmentId { get; init; }

    /// <summary>Gets the invoice.</summary>
    public required Guid InvoiceId { get; init; }

    /// <summary>Gets the invoice number.</summary>
    public required string InvoiceNumber { get; init; }

    /// <summary>Gets the invoice date.</summary>
    public required DateOnly InvoiceDate { get; init; }

    /// <summary>Gets the customer.</summary>
    public required Guid CustomerId { get; init; }

    /// <summary>Gets the due date.</summary>
    public required DateOnly DueDate { get; init; }

    /// <summary>Gets the position in the schedule.</summary>
    public required int Sequence { get; init; }

    /// <summary>Gets the amount of the installment.</summary>
    public required decimal Amount { get; init; }

    /// <summary>Gets what is still open.</summary>
    public required decimal OpenAmount { get; init; }

    /// <summary>Gets the currency.</summary>
    public required string Currency { get; init; }

    /// <summary>Gets the payment method of the invoice.</summary>
    public string? PaymentMethod { get; init; }

    /// <summary>Gets a value indicating whether the chosen remittance type can take it.</summary>
    public required bool Valid { get; init; }

    /// <summary>Gets the codes of what is missing.</summary>
    public required IReadOnlyList<string> Errors { get; init; }

    /// <summary>Gets the mandate of a direct debit.</summary>
    public Guid? MandateId { get; init; }

    /// <summary>Gets the reference of the mandate.</summary>
    public string? MandateReference { get; init; }

    /// <summary>Gets the name of the debtor.</summary>
    public string? CustomerName { get; init; }
}
