// <copyright file="HealthExpenseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>A flagged health expense. The fiscal code of the patient is never returned.</summary>
public sealed record HealthExpenseDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind of the document.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the document.</summary>
    public Guid DocumentId { get; init; }

    /// <summary>Gets the Sistema TS document kind.</summary>
    public string DocumentKind { get; init; } = string.Empty;

    /// <summary>Gets the document number.</summary>
    public string DocumentNumber { get; init; } = string.Empty;

    /// <summary>Gets the issue date.</summary>
    public DateOnly IssueDate { get; init; }

    /// <summary>Gets the payment date.</summary>
    public DateOnly PaymentDate { get; init; }

    /// <summary>Gets a value indicating whether the payment was made in advance.</summary>
    public bool IsAdvancePayment { get; init; }

    /// <summary>Gets the expense type.</summary>
    public string ExpenseType { get; init; } = string.Empty;

    /// <summary>Gets the expense type flag.</summary>
    public string? ExpenseFlag { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal? TaxRate { get; init; }

    /// <summary>Gets the VAT nature.</summary>
    public string? VatNature { get; init; }

    /// <summary>Gets the device number.</summary>
    public string DeviceNumber { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the patient opposes the transmission.</summary>
    public bool PatientOpposition { get; init; }

    /// <summary>Gets a value indicating whether the payment is traceable.</summary>
    public bool PaymentTraceable { get; init; }

    /// <summary>Gets the Sistema TS operation.</summary>
    public string Operation { get; init; } = string.Empty;

    /// <summary>Gets the transmission state: "opposed" or "pending".</summary>
    public string TransmissionStatus { get; init; } = string.Empty;

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change time.</summary>
    public DateTime? UpdatedAt { get; init; }
}
