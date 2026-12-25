// <copyright file="Art36ActivityFiguresDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The VAT figures of one separate activity in a period.</summary>
public sealed record Art36ActivityFiguresDto
{
    /// <summary>Gets the taxable sales (VP2).</summary>
    public decimal Vp2SalesTaxable { get; init; }

    /// <summary>Gets the taxable purchases (VP3).</summary>
    public decimal Vp3PurchasesTaxable { get; init; }

    /// <summary>Gets the output VAT (VP4).</summary>
    public decimal Vp4OutputVat { get; init; }

    /// <summary>Gets the input VAT registered.</summary>
    public decimal Vp5InputVatRegistered { get; init; }

    /// <summary>Gets the pro-rata of the activity.</summary>
    public decimal ProRataPct { get; init; }

    /// <summary>Gets the input VAT deducted (VP5).</summary>
    public decimal Vp5InputVatDeducted { get; init; }

    /// <summary>Gets the input VAT that cannot be deducted.</summary>
    public decimal InputVatNotDeductible { get; init; }

    /// <summary>Gets the balance of the period (VP6).</summary>
    public decimal Vp6PeriodBalance { get; init; }

    /// <summary>Gets the debit carried forward (VP7).</summary>
    public decimal Vp7DebitCarriedForward { get; init; }

    /// <summary>Gets the credit carried forward (VP8).</summary>
    public decimal Vp8CreditCarriedForward { get; init; }

    /// <summary>Gets the balance with the carried amounts.</summary>
    public decimal Balance { get; init; }
}
