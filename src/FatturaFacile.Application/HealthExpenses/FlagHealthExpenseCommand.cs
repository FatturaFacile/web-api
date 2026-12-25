// <copyright file="FlagHealthExpenseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Flags an invoice or commercial document as a health expense.</summary>
public sealed record FlagHealthExpenseCommand : IRequest<HealthExpenseDto>
{
    /// <summary>Gets the kind of document.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets the document.</summary>
    public Guid? DocumentId { get; init; }

    /// <summary>Gets the expense type.</summary>
    public string? ExpenseType { get; init; }

    /// <summary>Gets the expense type flag.</summary>
    public string? ExpenseFlag { get; init; }

    /// <summary>Gets the payment date.</summary>
    public DateOnly? PaymentDate { get; init; }

    /// <summary>Gets whether the payment was made before the document was issued.</summary>
    public bool? IsAdvancePayment { get; init; }

    /// <summary>Gets the amount; the gross total of the document when not sent.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal? TaxRate { get; init; }

    /// <summary>Gets the VAT nature.</summary>
    public string? VatNature { get; init; }

    /// <summary>Gets the device number.</summary>
    public string? DeviceNumber { get; init; }

    /// <summary>Gets the fiscal code of the patient.</summary>
    public string? PatientFiscalCode { get; init; }

    /// <summary>Gets whether the patient opposes the transmission.</summary>
    public bool? PatientOpposition { get; init; }

    /// <summary>Gets whether the payment is traceable.</summary>
    public bool? PaymentTraceable { get; init; }
}
