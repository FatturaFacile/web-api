// <copyright file="EnasarcoYearLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.Fiscal;

/// <summary>
/// The ENASARCO figures that apply to a year.
/// </summary>
/// <param name="Rate">The rate withheld from the agent, in percent.</param>
/// <param name="AnnualMinimum">The annual minimum contribution.</param>
/// <param name="AnnualMaximumCommission">The annual commission ceiling.</param>
public sealed record EnasarcoYearLimits(decimal Rate, decimal AnnualMinimum, decimal AnnualMaximumCommission);
