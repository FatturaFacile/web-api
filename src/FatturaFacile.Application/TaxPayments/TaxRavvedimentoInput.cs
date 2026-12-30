// <copyright file="TaxRavvedimentoInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>The request of a ravvedimento operoso (Laravel "RavvedimentoRequest").</summary>
public sealed record TaxRavvedimentoInput
{
    /// <summary>Gets the codice tributo paid late.</summary>
    public string? OriginalTaxCode { get; init; }

    /// <summary>Gets the tax amount.</summary>
    public decimal? OriginalTaxAmount { get; init; }

    /// <summary>Gets the original due date.</summary>
    public DateOnly? OriginalDueDate { get; init; }

    /// <summary>Gets the late payment date.</summary>
    public DateOnly? PlannedLatePaymentDate { get; init; }

    /// <summary>Gets the delegation of a stored calculation.</summary>
    public Guid? F24Id { get; init; }

    /// <summary>Gets the office or municipality code of the rows.</summary>
    public string? EntityCode { get; init; }

    /// <summary>Gets the instalment of the rows.</summary>
    public string? Installment { get; init; }

    /// <summary>Gets the reference number of the rows.</summary>
    public string? ReferenceNumber { get; init; }

    /// <summary>Gets the reference year of the rows.</summary>
    public string? ReferenceYear { get; init; }
}
