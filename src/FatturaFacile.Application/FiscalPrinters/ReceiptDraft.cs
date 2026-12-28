// <copyright file="ReceiptDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>What the till asks to print, before the country rules.</summary>
/// <param name="DocumentType">The kind.</param>
/// <param name="Lines">The lines.</param>
public sealed record ReceiptDraft(string DocumentType, IReadOnlyList<ReceiptLine> Lines)
{
    /// <summary>Gets the cash share.</summary>
    public decimal? CashAmount { get; init; }

    /// <summary>Gets the electronic share.</summary>
    public decimal? ElectronicAmount { get; init; }

    /// <summary>Gets the lottery code.</summary>
    public string? LotteryCode { get; init; }

    /// <summary>Gets the customer tax code.</summary>
    public string? CustomerTaxId { get; init; }

    /// <summary>Gets the reversed document.</summary>
    public OriginalReceiptReference? Original { get; init; }

    /// <summary>Gets the till order.</summary>
    public Guid? PosOrderId { get; init; }
}
