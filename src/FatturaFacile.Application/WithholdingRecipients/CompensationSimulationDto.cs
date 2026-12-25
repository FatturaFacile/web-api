// <copyright file="CompensationSimulationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.WithholdingRecipients.Calculation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>The tax breakdown of an amount, nothing saved.</summary>
public sealed record CompensationSimulationDto
{
    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the gross amount.</summary>
    public decimal GrossAmount { get; init; }

    /// <summary>Gets the flat-rate deduction.</summary>
    public decimal FlatRateDeduction { get; init; }

    /// <summary>Gets the taxable base.</summary>
    public decimal TaxableBase { get; init; }

    /// <summary>Gets the withholding rate.</summary>
    public decimal WithholdingRate { get; init; }

    /// <summary>Gets the IRPEF withholding.</summary>
    public decimal IrpefWithholding { get; init; }

    /// <summary>Gets the INPS base.</summary>
    public decimal InpsBase { get; init; }

    /// <summary>Gets the INPS contributions.</summary>
    public decimal InpsTotal { get; init; }

    /// <summary>Gets the worker share of INPS.</summary>
    public decimal InpsWorker { get; init; }

    /// <summary>Gets the company share of INPS.</summary>
    public decimal InpsCompany { get; init; }

    /// <summary>Gets the revenue stamp.</summary>
    public decimal StampDuty { get; init; }

    /// <summary>Gets the Enasarco base.</summary>
    public decimal EnasarcoBase { get; init; }

    /// <summary>Gets the agent share of Enasarco.</summary>
    public decimal EnasarcoAgent { get; init; }

    /// <summary>Gets the company share of Enasarco.</summary>
    public decimal EnasarcoCompany { get; init; }

    /// <summary>Gets the FIRR accrual.</summary>
    public decimal FirrAccrual { get; init; }

    /// <summary>Gets the AVS base.</summary>
    public decimal AvsBase { get; init; }

    /// <summary>Gets the payee share of AVS.</summary>
    public decimal AvsEmployee { get; init; }

    /// <summary>Gets the company share of AVS.</summary>
    public decimal AvsEmployer { get; init; }

    /// <summary>Gets the acquisition expenses.</summary>
    public decimal AcquisitionExpenses { get; init; }

    /// <summary>Gets the source tax.</summary>
    public decimal SourceTax { get; init; }

    /// <summary>Gets the non-taxable amount.</summary>
    public decimal NonTaxableAmount { get; init; }

    /// <summary>Gets the net payable amount.</summary>
    public decimal NetPayable { get; init; }

    /// <summary>Gets the cost for the company.</summary>
    public decimal CompanyCost { get; init; }

    /// <summary>Gets the effective rate.</summary>
    public decimal EffectiveWithholdingRate { get; init; }

    /// <summary>Gets the code of the non-taxable amount.</summary>
    public string? NonTaxableCode { get; init; }

    /// <summary>Gets the CU causal.</summary>
    public string? CuCausal { get; init; }

    /// <summary>Gets the progress against limits.</summary>
    public IReadOnlyList<CompensationThreshold> Thresholds { get; init; } = [];

    /// <summary>Gets the warning codes.</summary>
    public IReadOnlyList<string> Warnings { get; init; } = [];

    /// <summary>Gets the informational codes.</summary>
    public IReadOnlyList<string> Notes { get; init; } = [];
}
