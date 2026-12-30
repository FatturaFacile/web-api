// <copyright file="NetSalaryItalyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>The estimate of the Italian tax of a year on the income of a new cross-border worker, in euro.</summary>
/// <param name="TaxableIncome">The income after contributions and the exempt amount.</param>
/// <param name="GrossIrpef">The tax of the brackets.</param>
/// <param name="Deductions">The employment deductions used.</param>
/// <param name="SwissTaxCredit">The credit for the Swiss withholding tax (art. 165 TUIR).</param>
/// <param name="ResidualIrpef">The national tax still due.</param>
/// <param name="Surcharges">The regional and municipal surcharges.</param>
/// <param name="Due">The total still due in Italy.</param>
/// <param name="NetYear">The net of the year after the Italian tax.</param>
/// <param name="NetPerInstalment">The same per salary.</param>
public sealed record NetSalaryItalyDto(
    decimal TaxableIncome,
    decimal GrossIrpef,
    decimal Deductions,
    decimal SwissTaxCredit,
    decimal ResidualIrpef,
    decimal Surcharges,
    decimal Due,
    decimal NetYear,
    decimal NetPerInstalment);
