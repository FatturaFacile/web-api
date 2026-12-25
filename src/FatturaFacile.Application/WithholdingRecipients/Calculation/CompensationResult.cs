// <copyright file="CompensationResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients.Calculation;

/// <summary>Outcome of the calculation of one compensation; the calculators fill the figures they own.</summary>
public sealed class CompensationResult
{
    /// <summary>Gets the currency.</summary>
    public required string Currency { get; init; }

    /// <summary>Gets the gross amount.</summary>
    public required decimal Gross { get; init; }

    /// <summary>Gets or sets the flat-rate deduction.</summary>
    public decimal FlatRateDeduction { get; set; }

    /// <summary>Gets or sets the taxable base.</summary>
    public decimal TaxableBase { get; set; }

    /// <summary>Gets or sets the withholding rate.</summary>
    public decimal WithholdingRate { get; set; }

    /// <summary>Gets or sets the IRPEF withholding.</summary>
    public decimal Withholding { get; set; }

    /// <summary>Gets or sets the INPS base.</summary>
    public decimal InpsBase { get; set; }

    /// <summary>Gets or sets the INPS contributions.</summary>
    public decimal InpsTotal { get; set; }

    /// <summary>Gets or sets the worker share of INPS.</summary>
    public decimal InpsWorker { get; set; }

    /// <summary>Gets or sets the company share of INPS.</summary>
    public decimal InpsCompany { get; set; }

    /// <summary>Gets or sets the revenue stamp.</summary>
    public decimal StampDuty { get; set; }

    /// <summary>Gets or sets the Enasarco base.</summary>
    public decimal EnasarcoBase { get; set; }

    /// <summary>Gets or sets the agent share of Enasarco.</summary>
    public decimal EnasarcoAgent { get; set; }

    /// <summary>Gets or sets the company share of Enasarco.</summary>
    public decimal EnasarcoCompany { get; set; }

    /// <summary>Gets or sets the FIRR accrual.</summary>
    public decimal FirrAccrual { get; set; }

    /// <summary>Gets or sets the AVS base.</summary>
    public decimal AvsBase { get; set; }

    /// <summary>Gets or sets the payee share of AVS.</summary>
    public decimal AvsEmployee { get; set; }

    /// <summary>Gets or sets the company share of AVS.</summary>
    public decimal AvsEmployer { get; set; }

    /// <summary>Gets or sets the acquisition expenses.</summary>
    public decimal AcquisitionExpenses { get; set; }

    /// <summary>Gets or sets the Swiss source tax.</summary>
    public decimal SourceTax { get; set; }

    /// <summary>Gets or sets the non-taxable amount.</summary>
    public decimal NonTaxable { get; set; }

    /// <summary>Gets or sets the CU code of the non-taxable amount.</summary>
    public string? NonTaxableCode { get; set; }

    /// <summary>Gets or sets the CU causal.</summary>
    public string? CuCausal { get; set; }

    /// <summary>Gets the progress against statutory limits.</summary>
    public IList<CompensationThreshold> Thresholds { get; } = [];

    /// <summary>Gets the warning codes.</summary>
    public IList<string> Warnings { get; } = [];

    /// <summary>Gets the informational codes.</summary>
    public IList<string> Notes { get; } = [];

    /// <summary>Gets the amount paid to the payee.</summary>
    public decimal NetPayable => Gross - Withholding - InpsWorker - StampDuty - EnasarcoAgent - AvsEmployee - SourceTax;

    /// <summary>Gets the cost for the company.</summary>
    public decimal CompanyCost => Gross + InpsCompany + EnasarcoCompany + FirrAccrual + AvsEmployer;

    /// <summary>Gets the withholding or source tax as a percentage of the gross amount, two decimals.</summary>
    public decimal EffectiveRate => Gross == 0m ? 0m : CompensationMath.Round((Withholding + SourceTax) * 100m / Gross);
}
