// <copyright file="VatSettlementFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The result of the calculation of a VAT settlement: every amount and the structured notes that go with it.
/// </summary>
public sealed record VatSettlementFigures
{
    /// <summary>
    /// Gets the output VAT of the period.
    /// </summary>
    public decimal OutputVat { get; init; }

    /// <summary>
    /// Gets the deductible input VAT of the period.
    /// </summary>
    public decimal InputVat { get; init; }

    /// <summary>
    /// Gets the credit of the previous settlement that was used.
    /// </summary>
    public decimal PriorCreditUsed { get; init; }

    /// <summary>
    /// Gets the VAT payable of the period, before the debit carried, the interest and the minimum.
    /// </summary>
    public decimal NetVatPayable { get; init; }

    /// <summary>
    /// Gets the credit that is carried to the next settlement.
    /// </summary>
    public decimal NetVatCredit { get; init; }

    /// <summary>
    /// Gets the turnover (taxable and exempt).
    /// </summary>
    public decimal Turnover { get; init; }

    /// <summary>
    /// Gets the taxable turnover.
    /// </summary>
    public decimal TaxableTurnover { get; init; }

    /// <summary>
    /// Gets the turnover including the output VAT.
    /// </summary>
    public decimal GrossTurnover { get; init; }

    /// <summary>
    /// Gets the exempt turnover.
    /// </summary>
    public decimal ExemptTurnover { get; init; }

    /// <summary>
    /// Gets the taxable purchases.
    /// </summary>
    public decimal PassiveOperations { get; init; }

    /// <summary>
    /// Gets the debit of a previous settlement under the minimum that is paid now.
    /// </summary>
    public decimal PreviousDebit { get; init; }

    /// <summary>
    /// Gets the interest of the quarterly periodicity.
    /// </summary>
    public decimal InterestAmount { get; init; }

    /// <summary>
    /// Gets the amount to pay.
    /// </summary>
    public decimal PayableAmount { get; init; }

    /// <summary>
    /// Gets a value indicating whether the amount is under the minimum payment.
    /// </summary>
    public bool BelowMinimumPayment { get; init; }

    /// <summary>
    /// Gets the base of the intra-EU acquisitions.
    /// </summary>
    public decimal AcquisitionTaxBase { get; init; }

    /// <summary>
    /// Gets the tax of the intra-EU acquisitions.
    /// </summary>
    public decimal AcquisitionTaxAmount { get; init; }

    /// <summary>
    /// Gets the input VAT that is not deductible under a flat regime.
    /// </summary>
    public decimal GrossInputVatForfeited { get; init; }

    /// <summary>
    /// Gets the flat-rate adjustment.
    /// </summary>
    public decimal FlatRateAdjustmentAmount { get; init; }

    /// <summary>
    /// Gets the regime the settlement was calculated with.
    /// </summary>
    public string Regime { get; init; } = VatPeriodicities.RegimeEffective;

    /// <summary>
    /// Gets the output VAT by rate as a JSON array.
    /// </summary>
    public string RateBreakdownJson { get; init; } = "[]";

    /// <summary>
    /// Gets the warnings as a JSON array of texts.
    /// </summary>
    public string WarningsJson { get; init; } = "[]";

    /// <summary>
    /// Gets the Swiss ESTV boxes as a JSON array, or an empty array for another country.
    /// </summary>
    public string EstvBoxesJson { get; init; } = "[]";

    /// <summary>
    /// Gets the note about how the settlement was calculated.
    /// </summary>
    public string? Details { get; init; }

    /// <summary>
    /// Gets the previous settlement the credit and the debit come from.
    /// </summary>
    public Guid? PreviousSettlementId { get; init; }
}
