// <copyright file="ItalianVatLipeModuleData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// The identity of the taxpayer and the amounts of one VP module (a month or a quarter) of the LIPE communication.
/// </summary>
public sealed record ItalianVatLipeModuleData
{
    /// <summary>Gets the tax code of the company.</summary>
    public required string TaxCode { get; init; }

    /// <summary>Gets the Partita IVA of the company.</summary>
    public required string VatNumber { get; init; }

    /// <summary>Gets the tax year.</summary>
    public required int Year { get; init; }

    /// <summary>Gets the month of a monthly module.</summary>
    public int? Month { get; init; }

    /// <summary>Gets the quarter of a quarterly module.</summary>
    public int? Quarter { get; init; }

    /// <summary>Gets the tax code of the declarant, when it differs from the company.</summary>
    public string? DeclarantTaxCode { get; init; }

    /// <summary>Gets the role code of the declarant.</summary>
    public string DeclarantRoleCode { get; init; } = "1";

    /// <summary>Gets VP2, the active operations.</summary>
    public decimal ActiveOperations { get; init; }

    /// <summary>Gets VP3, the passive operations.</summary>
    public decimal PassiveOperations { get; init; }

    /// <summary>Gets VP4, the VAT due.</summary>
    public decimal OutputVat { get; init; }

    /// <summary>Gets VP5, the VAT deducted.</summary>
    public decimal InputVat { get; init; }

    /// <summary>Gets VP7, the previous debit.</summary>
    public decimal PreviousDebit { get; init; }

    /// <summary>Gets VP8, the credit of the previous period.</summary>
    public decimal PreviousCredit { get; init; }

    /// <summary>Gets VP9, the credit of the previous year.</summary>
    public decimal PreviousYearCredit { get; init; }

    /// <summary>Gets VP10, the payments for vehicles bought in the EU.</summary>
    public decimal EuAutoPayments { get; init; }

    /// <summary>Gets VP11, the tax credits.</summary>
    public decimal TaxCredits { get; init; }

    /// <summary>Gets VP12, the interest.</summary>
    public decimal Interest { get; init; }

    /// <summary>Gets VP13, the advance.</summary>
    public decimal Advance { get; init; }

    /// <summary>Gets VP14, the amount to pay (negative: credit).</summary>
    public decimal Payable { get; init; }

    /// <summary>Gets a value indicating whether the VP1 subcontracting flag is set.</summary>
    public bool Subcontracting { get; init; }

    /// <summary>Gets the VP1 exceptional events code (1 or 9).</summary>
    public int? ExceptionalEvents { get; init; }

    /// <summary>Gets the VP13 advance calculation method (1 to 4).</summary>
    public int? AdvanceMethod { get; init; }
}
