// <copyright file="ItalianVatRegisterInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// A document to record in a register. Amounts are positive: the kind of the document gives the sign.
/// </summary>
/// <param name="EntryDate">The date of registration.</param>
/// <param name="TaxableAmount">The taxable amount.</param>
/// <param name="Document">The document; an empty kind takes the kind of the sectional.</param>
public sealed record ItalianVatRegisterInput(DateOnly EntryDate, decimal TaxableAmount, ItalianVatDocumentDetails Document)
{
    /// <summary>Gets the VAT rate; zero when not sent.</summary>
    public decimal? VatRate { get; init; }

    /// <summary>Gets the VAT; computed from the rate when not sent.</summary>
    public decimal? VatAmount { get; init; }

    /// <summary>Gets the nature of an operation without VAT.</summary>
    public string? VatNature { get; init; }

    /// <summary>Gets a value indicating whether the pro-rata of the year applies (purchases).</summary>
    public bool ApplyProRata { get; init; }

    /// <summary>Gets an explicit deductible percentage (purchases).</summary>
    public decimal? DeductionPercentage { get; init; }

    /// <summary>Gets the reason of the non-deductibility.</summary>
    public string? NonDeductibleReason { get; init; }
}
