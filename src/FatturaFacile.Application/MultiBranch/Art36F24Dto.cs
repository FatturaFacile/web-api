// <copyright file="Art36F24Dto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The F24 payment of a periodic settlement.</summary>
public sealed record Art36F24Dto
{
    /// <summary>Gets the tax code.</summary>
    public string TaxCode { get; init; } = string.Empty;

    /// <summary>Gets the periodicity.</summary>
    public string PeriodType { get; init; } = string.Empty;

    /// <summary>Gets the month or quarter.</summary>
    public int Period { get; init; }

    /// <summary>Gets the amount to pay.</summary>
    public decimal AmountDue { get; init; }

    /// <summary>Gets the credit.</summary>
    public decimal AmountCredit { get; init; }

    /// <summary>Gets the debit under the minimum, carried to the next period.</summary>
    public decimal CarriedForwardDebit { get; init; }

    /// <summary>Gets a value indicating whether there is something to pay.</summary>
    public bool Payable { get; init; }
}
