// <copyright file="BezugsteuerFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissVat.Bezugsteuer;

/// <summary>
/// The tax of a reverse-charge service.
/// </summary>
/// <param name="RatePercent">The rate in percent.</param>
/// <param name="TaxAmountChf">The tax in Swiss francs.</param>
/// <param name="DeductibleInputTaxChf">The part of the tax that can be deducted as input tax.</param>
/// <param name="AfcBox">The box of the form the tax is reported in.</param>
public sealed record BezugsteuerFigures(decimal RatePercent, decimal TaxAmountChf, decimal DeductibleInputTaxChf, string AfcBox);
