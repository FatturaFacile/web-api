// <copyright file="TaxSwissInstallmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>An installment.</summary>
public sealed record TaxSwissInstallmentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public int InstallmentNumber { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the billed amount.</summary>
    public decimal BilledAmount { get; init; }

    /// <summary>Gets the paid amount.</summary>
    public decimal PaidAmount { get; init; }

    /// <summary>Gets the payment date.</summary>
    public DateOnly? PaymentDate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the QR-bill reference.</summary>
    public string? QrBillReference { get; init; }

    /// <summary>Gets a value indicating whether a QR-bill is stored.</summary>
    public bool HasQrBill { get; init; }

    /// <summary>Gets the creditor of the QR-bill.</summary>
    public string? QrBillCreditor { get; init; }

    /// <summary>Gets the IBAN of the QR-bill.</summary>
    public string? QrBillIban { get; init; }
}
