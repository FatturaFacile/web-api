// <copyright file="ParsedReturn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Files;

/// <summary>One return read from a bank file or typed by hand.</summary>
/// <param name="EndToEndId">The reference of the receivable.</param>
/// <param name="ReasonCode">The ISO reason.</param>
public sealed record ParsedReturn(string EndToEndId, string ReasonCode)
{
    /// <summary>Gets the code list of the reason.</summary>
    public string ReasonSource { get; init; } = "ISO";

    /// <summary>Gets the kind of return.</summary>
    public string ReturnType { get; init; } = "SDD_R_TRANSACTION";

    /// <summary>Gets the SEPA R-transaction.</summary>
    public string? RTransaction { get; init; }

    /// <summary>Gets the mandate reference.</summary>
    public string? MandateReference { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the day of the return.</summary>
    public DateOnly? ReturnDate { get; init; }

    /// <summary>Gets the charges of the bank.</summary>
    public decimal BankCharges { get; init; }
}
