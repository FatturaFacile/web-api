// <copyright file="UsTaxApplicableRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// A jurisdiction that levies a tax on a sale with the rate in force on the day of the sale.
/// </summary>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="Rate">The rate in force.</param>
public sealed record UsTaxApplicableRate(UsTaxJurisdiction Jurisdiction, UsTaxRate Rate);
