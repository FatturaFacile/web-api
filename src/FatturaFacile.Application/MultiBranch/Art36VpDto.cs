// <copyright file="Art36VpDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The consolidated LIPE Quadro VP.</summary>
public sealed record Art36VpDto
{
    /// <summary>Gets VP2.</summary>
    public decimal Vp2SalesTaxable { get; init; }

    /// <summary>Gets VP3.</summary>
    public decimal Vp3PurchasesTaxable { get; init; }

    /// <summary>Gets VP4.</summary>
    public decimal Vp4OutputVat { get; init; }

    /// <summary>Gets VP5.</summary>
    public decimal Vp5InputVatDeducted { get; init; }

    /// <summary>Gets VP6.</summary>
    public decimal Vp6PeriodBalance { get; init; }

    /// <summary>Gets VP7.</summary>
    public decimal Vp7DebitCarriedForward { get; init; }

    /// <summary>Gets VP8.</summary>
    public decimal Vp8CreditCarriedForward { get; init; }

    /// <summary>Gets the quarterly interest (VP11).</summary>
    public decimal Vp11Interest { get; init; }

    /// <summary>Gets the VAT due (VP14).</summary>
    public decimal Vp14VatDue { get; init; }

    /// <summary>Gets the VAT credit (VP14).</summary>
    public decimal Vp14VatCredit { get; init; }
}
